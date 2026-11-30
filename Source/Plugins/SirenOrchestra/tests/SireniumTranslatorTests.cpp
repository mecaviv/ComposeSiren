// SireniumTranslator: the Sirenium (channel 11) on the selected siren, read
// like the pedalier. The input streams are shaped on a capture of the real
// Sirenium over RTP-MIDI ("9A note velocity" resent continuously, "EA" raw
// bend, "9A 00 00" on release).
// Usage: SirenOrchestraSireniumTranslatorTests

#include "../SireniumTranslator.h"

#include <iostream>
#include <stdexcept>
#include <vector>

namespace {

void check(bool ok, const char* what)
{
    std::cout << (ok ? "ok   " : "FAIL ") << what << "\n";
    if (!ok)
        throw std::runtime_error(what);
}

struct Event {
    juce::MidiMessage msg;
    int pos;
};

/// One block through the translator; what comes out, in order.
std::vector<Event> run(SireniumTranslator& t, const std::vector<Event>& in, int sirenChannel)
{
    juce::MidiBuffer midi, scratch;
    for (const auto& e : in)
        midi.addEvent(e.msg, e.pos);
    t.process(midi, scratch, sirenChannel);
    std::vector<Event> out;
    for (const auto metadata : midi)
        out.push_back({ metadata.getMessage(), metadata.samplePosition });
    return out;
}

juce::MidiMessage sir(int note, int velocity)
{
    // the Sirenium's own encoding: always a Note On, velocity 0 included
    return juce::MidiMessage(0x9A, note, velocity);
}

juce::MidiMessage sirBend(int value)
{
    return juce::MidiMessage::pitchWheel(SireniumTranslator::kChannel, value);
}

bool isNoteOn(const juce::MidiMessage& m, int ch, int note, int velocity)
{
    return m.isNoteOn() && m.getChannel() == ch && m.getNoteNumber() == note
        && m.getVelocity() == velocity;
}

bool isNoteOff(const juce::MidiMessage& m, int ch, int note)
{
    return m.isNoteOff() && m.getChannel() == ch && m.getNoteNumber() == note;
}

bool isAllSoundOff(const juce::MidiMessage& m, int ch)
{
    return m.isControllerOfType(120) && m.getChannel() == ch && m.getControllerValue() == 0;
}

} // namespace

int main()
{
    try {
        {
            SireniumTranslator t;
            const auto out = run(t, { { sir(60, 100), 3 } }, 6);
            check(out.size() == 1 && isNoteOn(out[0].msg, 6, 60, 100) && out[0].pos == 3,
                  "a Sirenium note plays on the selected siren's channel, at its sample position");
        }
        {
            SireniumTranslator t;
            run(t, { { sir(60, 100), 0 } }, 6);
            const auto out = run(t, { { sir(60, 0), 0 } }, 6);
            check(out.size() == 1 && isNoteOn(out[0].msg, 6, 60, 1),
                  "velocity 0 counts for 1: the siren keeps sounding");
        }
        {
            SireniumTranslator t;
            const auto out = run(t, { { sir(60, 100), 0 }, { sir(60, 100), 1 }, { sir(60, 100), 2 } }, 6);
            check(out.size() == 1, "the same note and velocity resent: forwarded once");
            const auto dup = run(t, { { sir(60, 100), 0 } }, 6);
            check(dup.empty(), "still the same in the next block: nothing");
        }
        {
            SireniumTranslator t;
            const auto out = run(t, { { sir(60, 100), 0 }, { sir(60, 90), 1 }, { sir(61, 90), 2 } }, 6);
            check(out.size() == 3 && isNoteOn(out[1].msg, 6, 60, 90) && isNoteOn(out[2].msg, 6, 61, 90),
                  "a new velocity or a new note is forwarded, without a note off in between");
        }
        {
            SireniumTranslator t;
            const auto out = run(t, { { sirBend(4096), 0 }, { sirBend(12160), 5 } }, 6);
            check(out.size() == 2 && out[0].msg.isPitchWheel() && out[0].msg.getChannel() == 6
                      && out[0].msg.getPitchWheelValue() == 4096 && out[1].msg.getPitchWheelValue() == 12160
                      && out[1].pos == 5,
                  "the raw bend goes through unchanged, on the siren's channel");
        }
        {
            SireniumTranslator t;
            run(t, { { sir(55, 80), 0 } }, 6);
            const auto out = run(t, { { sir(0, 0), 4 } }, 6);
            check(out.size() == 2 && isNoteOff(out[0].msg, 6, 55) && isAllSoundOff(out[1].msg, 6)
                      && out[0].pos == 4 && out[1].pos == 4,
                  "release (note 0): note off of the playing note, then All Sound Off (CC 120)");
            const auto again = run(t, { { sir(0, 0), 0 } }, 6);
            check(again.empty(), "a second release while silent: nothing");
            const auto next = run(t, { { sir(55, 80), 0 } }, 6);
            check(next.size() == 1 && isNoteOn(next[0].msg, 6, 55, 80),
                  "after a release the same note plays again");
        }
        {
            SireniumTranslator t;
            const auto out = run(t, { { sir(47, 100), 0 } }, 6);
            check(out.empty(), "a note below the first C (48) with nothing playing: nothing");
        }
        {
            SireniumTranslator t;
            run(t, { { sir(60, 100), 0 } }, 6);
            const auto out = run(t, { { sir(60, 100), 0 } }, 4);
            check(out.size() == 2 && isNoteOff(out[0].msg, 6, 60) && isNoteOn(out[1].msg, 4, 60, 100),
                  "another siren selected: the previous one is silenced, the new one plays");
        }
        {
            SireniumTranslator t;
            const auto host = juce::MidiMessage::noteOn(2, 64, static_cast<juce::uint8>(70));
            const auto cc = juce::MidiMessage::controllerEvent(3, 7, 100);
            const auto out = run(t, { { host, 0 }, { sir(60, 100), 1 }, { cc, 2 } }, 6);
            check(out.size() == 3 && out[0].msg.getChannel() == 2 && out[0].msg.getNoteNumber() == 64
                      && isNoteOn(out[1].msg, 6, 60, 100) && out[2].msg.isControllerOfType(7)
                      && out[2].msg.getChannel() == 3,
                  "messages on other channels are kept, in order");
        }
        {
            SireniumTranslator t;
            const auto pc = juce::MidiMessage::programChange(SireniumTranslator::kChannel, 5);
            const auto out = run(t, { { pc, 0 } }, 6);
            check(out.empty(), "other Sirenium messages are dropped (the pedalier reads only notes and bend)");
        }
    } catch (const std::exception&) {
        return 1;
    }
    std::cout << "all SireniumTranslator tests passed\n";
    return 0;
}
