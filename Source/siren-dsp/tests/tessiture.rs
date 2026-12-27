//! Tessiture réelle: variants other than the bit-exact port play notes the
//! data files do not hold, by pitch-shifting the closest note that does.

use siren_dsp::Library;
use siren_dsp::settings::{DspSettings, variant};
use siren_dsp::siren::SirenId;

fn lib() -> Library {
    Library::new(siren_dsp::default_resources())
}

fn render(lib: &Library, id: SirenId, s: &DspSettings, midi: i32, samples: usize) -> Vec<f32> {
    let mut v = lib.voice(id, 44100.0).unwrap();
    s.apply(&mut v);
    v.glide = false;
    v.note_on(midi, 127);
    (0..samples).map(|_| v.process()).collect()
}

fn peak(x: &[f32]) -> f32 {
    x.iter().fold(0.0f32, |m, v| m.max(v.abs()))
}

fn rms(x: &[f32]) -> f32 {
    (x.iter().map(|v| v * v).sum::<f32>() / x.len() as f32).sqrt()
}

#[test]
fn rust_exact_stays_silent_below_the_software_floor() {
    let lib = lib();
    let s = variant("rust-exact").unwrap().dsp_settings().unwrap();
    assert!(!s.extend_tessiture);
    // Bass F-1 is data note 5, plugin MIDI 17: under dsp_note_min 24.
    let out = render(&lib, SirenId::S3, &s, 17, 44100);
    assert!(
        peak(&out) < 1e-4,
        "rust-exact played a grayed note: peak {}",
        peak(&out)
    );
}

#[test]
fn frames_plays_the_grayed_bass_low_note() {
    let lib = lib();
    let s = variant("frames").unwrap().dsp_settings().unwrap();
    assert!(s.extend_tessiture);
    let gray = render(&lib, SirenId::S3, &s, 17, 44100);
    let edge = render(&lib, SirenId::S3, &s, 36, 44100); // data note 24, software floor
    assert!(
        peak(&gray) > 1e-3,
        "frames silent on bass F-1: peak {}",
        peak(&gray)
    );
    assert!(rms(&gray) > 1e-4);
    // Pitch-shifted down from C1: the grayed note is quieter or comparable, not silent.
    assert!(peak(&edge) > 1e-3);
}

#[test]
fn trio_plays_the_grayed_piccolo_high_note() {
    let lib = lib();
    let s = variant("trio-nearest").unwrap().dsp_settings().unwrap();
    // Piccolo B5 is data note 83, plugin MIDI 95; software top is 79 / MIDI 91.
    let out = render(&lib, SirenId::S7, &s, 95, 44100);
    assert!(
        peak(&out) > 1e-3,
        "trio silent on piccolo B5: peak {}",
        peak(&out)
    );
}

#[test]
fn rust_time_accepts_a_real_range_midi_note_above_the_software_top() {
    let lib = lib();
    let s = variant("rust-time").unwrap().dsp_settings().unwrap();
    // Bass F4 is data note 65, plugin MIDI 77; software max MIDI is 76.
    let out = render(&lib, SirenId::S3, &s, 77, 44100);
    assert!(
        peak(&out) > 1e-3,
        "rust-time silent on bass F4: peak {}",
        peak(&out)
    );
}

#[test]
fn trio_f32_matches_trio_on_a_held_grayed_note() {
    let lib = lib();
    let slow = variant("trio").unwrap().dsp_settings().unwrap();
    let quick = variant("trio-f32").unwrap().dsp_settings().unwrap();
    // Two seconds: long enough for the edge note's loop to reach silent frames.
    let a = render(&lib, SirenId::S3, &slow, 17, 88200);
    let b = render(&lib, SirenId::S3, &quick, 17, 88200);
    let peak = peak(&a) as f64;
    let diff = a
        .iter()
        .zip(&b)
        .fold(0.0f32, |m, (x, y)| m.max((x - y).abs())) as f64;
    assert!(peak > 1e-3, "trio silent on bass F-1: peak {peak}");
    assert!(
        diff <= 3e-5 * peak,
        "trio-f32 grayed bass: {:e} of the peak",
        diff / peak
    );
}
