//
// The Sirenium (RTP-MIDI, channel 11) played on one siren: the selected one.
//
// The same reading as the pedalier (mecaviv-pedalier-jeu, pedalier.rs / voix.rs):
// - the Sirenium resends Note On continuously, the velocity following its
//   volume; a velocity of 0 (its note off) counts for 1, it does not silence;
// - its release is a note below the first C (48): a note off of the playing
//   note, then All Sound Off (CC 120), which stops the siren's motor (CC 121
//   only resets its controllers);
// - its pitch bend is raw, the note itself at the centre (8192), ± one
//   semitone: the siren hears note + (bend − 8192) / 8192 with its default
//   Pitch Bend Range of 1, so the bend goes through unchanged.
// A Note On reaches the siren only when its note or velocity changes. When the
// selected siren changes, the previous one is silenced.
//

#ifndef COMPOSESIREN_SIRENIUMTRANSLATOR_H
#define COMPOSESIREN_SIRENIUMTRANSLATOR_H

#include <juce_audio_basics/juce_audio_basics.h>

class SireniumTranslator
{
public:
    static constexpr int kChannel = 11;
    static constexpr int kFirstC = 48;

    /// Translates the Sirenium's messages in `midi` for the siren on `sirenChannel`
    /// (1-16); other messages are kept as they are. `scratch` is reused between blocks.
    void process(juce::MidiBuffer& midi, juce::MidiBuffer& scratch, int sirenChannel)
    {
        scratch.clear();
        bool touched = false;
        for (const auto metadata : midi) {
            const auto& msg = metadata.getMessage();
            const int pos = metadata.samplePosition;
            if (msg.getChannel() != kChannel) {
                scratch.addEvent(msg, pos);
                continue;
            }
            touched = true;
            follow(scratch, sirenChannel, pos);
            if (msg.isNoteOnOrOff())
                note(scratch, msg.getNoteNumber(), msg.isNoteOn() ? msg.getVelocity() : 0, pos);
            else if (msg.isPitchWheel())
                scratch.addEvent(juce::MidiMessage::pitchWheel(target, msg.getPitchWheelValue()), pos);
            // the pedalier reads nothing else from the Sirenium
        }
        if (touched)
            midi.swapWith(scratch);
    }

private:
    int target = 0;      // the siren channel the Sirenium plays, 0 before its first message
    int lastNote = -1;   // the last Note On sent to it, -1 when silent
    int lastVelocity = 0;

    void follow(juce::MidiBuffer& out, int sirenChannel, int pos)
    {
        if (sirenChannel == target)
            return;
        if (target != 0 && lastNote >= 0)
            out.addEvent(juce::MidiMessage::noteOff(target, lastNote), pos);
        target = sirenChannel;
        lastNote = -1;
        lastVelocity = 0;
    }

    void note(juce::MidiBuffer& out, int noteNumber, int velocity, int pos)
    {
        if (noteNumber < kFirstC) {
            if (lastNote >= 0) {
                // the note off silences the DSP siren (it ignores CC 120 without
                // COMPOSESIREN_RESETALLCONTROLLERS), CC 120 the physical one's motor
                out.addEvent(juce::MidiMessage::noteOff(target, lastNote), pos);
                out.addEvent(juce::MidiMessage::allSoundOff(target), pos);
            }
            lastNote = -1;
            lastVelocity = 0;
            return;
        }
        const int v = juce::jmax(1, velocity);
        if (noteNumber == lastNote && v == lastVelocity)
            return;
        lastNote = noteNumber;
        lastVelocity = v;
        out.addEvent(juce::MidiMessage::noteOn(target, noteNumber, static_cast<juce::uint8>(v)), pos);
    }
};

#endif // COMPOSESIREN_SIRENIUMTRANSLATOR_H
