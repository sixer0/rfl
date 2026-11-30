# Handoff 02 untuk Rafif: 30 November – 4 Desember 2026

Dokumen ini disiapkan C-BUD atas arahan Budi dan menjawab pesanmu tanggal 30 November. Daftar
temuan tetap di `rafif_review_handoff.md`. Untuk urutan kerja minggu ini, dokumen ini yang berlaku.

## 1. Jawaban atas pesanmu

| Pertanyaan | Jawaban |
|---|---|
| APP-016 dan APP-006 saling menunggu | Usulan 1 dipakai. Box input frame pindah ke APP-016 (DN-004). |
| Tuning di C# sampai APP-005 | Boleh untuk kode dari `8beff27`, setiap nilai dicatat di backlog. Perlu persetujuan tertulismu di PR keputusan (DN-003). |
| Card langkah 1 | C-0001, dengan Check yang disalin dari tiket. Cek Windows pindah ke APP-002 (DN-002). |
| Frame rate 60 atau 120 | Simulasi 60 tick/detik, render mengikuti VSync (DN-002). Tidak perlu masuk open-questions. |
| `backlog.md` dan `open-questions.md` | Backlog dibuat di PR 14. Open-questions disiapkan Budi (DOC-010). |
| Card APP-017 sampai APP-022 | Belum terbit. Menunggu dependensi dan replan (DOC-011). |
| Temuanmu atas PR 2 | Dikerjakan di DOC-009: cakupan agent, night queue, sampel PR, istilah seat, RSK-03, README. Wewenang akun diputuskan Budi dan tidak diubah di sana. Nomor baris night queue di GLOSSARY adalah 30. |

## 2. Target minggu ini

| Urutan | Card | Tiket | Hasil | Target |
|---|---|---|---|---|
| 1 | C-0001 | APP-001 | Boot scene dan setting proyek | Selasa 1 Des |
| 2 | C-0002 | APP-031 | `tools/run-tests.sh` | Rabu 2 Des |
| 3 | C-0004 | DOC-008 | Koreksi intake note 3.2–3.6 | Kamis 3 Des |
| 4 | C-0003 | APP-016 | Port simulasi, 7.1 dan 7.3 beres | Jumat 4 Des |

Kalau waktu kurang, DOC-008 yang digeser dulu. APP-016 tidak dipotong: kalau regression test belum
hijau, seluruh card pindah ke minggu berikutnya. Teks card ada di
`docs/decisions/decision_drafts.md`.

## 3. Sebelum mulai

1. Tunggu Budi me-merge PR 14, PR 13, PR keputusan (termasuk handoff ini) dan PR DOC-009.
2. Tulis persetujuan atau keberatanmu atas DN-003 sebagai komentar di PR keputusan.
3. Buat branch baru dari `main`. Jangan push lagi ke branch PR 7 dan PR 8.
4. Pastikan author commit memakai noreply. Cek sebelum push:
   ```bash
   git log origin/main..HEAD --format='%h %an %ae %ce'
   ```
   Commit yang diambil dari PR 7 dan 8 masih membawa alamat lama. Salin isinya, lalu commit ulang.

## 4. Petunjuk per card

### C-0001
- `Assets/RFL/Scenes/Boot.unity`: Main Camera dan Directional Light, build scene 0. Commit juga `.meta`.
- `vSyncCount: 1` hanya di level PC (5.4). Dengan VSync menyala, `targetFrameRate` tidak perlu diisi.
- `.gitattributes`: `* text=auto` di baris pertama, `*.sh text eol=lf`. Letakkan catatan
  `unityyamlmerge` di GIT-WORKFLOW.md.
- Box yang sudah dipenuhi `main` tetap dicek ulang dan dikutip buktinya.
- Bukti: screenshot boot scene, console 0 error, 34 test EditMode lulus, watchdog.

### C-0002
- `tools/watchdog.sh` langsung menjalankan `run-tests.sh` begitu file itu ada dan executable. CI
  dokumen tidak punya Unity, jadi jalur skip wajib diuji sebelum push.
- Jangan anggap exit code Unity cukup. Baca hasil XML: file hilang atau 0 test berarti gagal.
- Bukti: satu run hijau, satu test gagal yang disengaja, satu compile error. Kembalikan perubahan ujinya.

### C-0004
- Lihat 3.2–3.6. Pakai URL lengkap untuk PR.
- Usulan merge PR 7 dan 8 "as built" (3.1) diganti rujukan ke C-0003.
- PR menunggu jawaban Budi atas keputusan 1–5.

### C-0003
- Tulis test yang gagal dulu untuk 7.1 dan 7.3, kutip kegagalannya, baru perbaiki.
- 7.1: kumpulkan hit kedua pemain sebelum menerapkan damage. Dua jab bersamaan harus sama-sama
  mengurangi 33 HP, dan hasilnya sama kalau posisi pemain ditukar.
- 7.3: input dash di tick time-out tidak berulang di RoundOver.
- 7.4: dokumentasikan konvensi stun, dan uji advantage setiap starter move dengan angka hitungan tangan.
- 7.7: golden hash ditulis sebagai konstanta, dari satu ronde penuh dengan seluruh set input.
- Scope: hanya sim dan starter data. Kode Game dari PR 8 tidak ikut. Mekanik yang belum ada dicatat,
  bukan ditambahkan.

## 5. Isi wajib setiap PR

- Nomor card dan seluruh box, tercentang dengan bukti.
- Output test beserta jumlah lulus/gagal, versi Unity, dan output watchdog serta csharpier.
- Agent dan model yang dipakai.
- Apa yang belum diverifikasi. CI sekarang hanya mengecek dokumen, jadi CI hijau bukan bukti test lulus.
- Verdict code review dan security review disiapkan C-BUD setelah PR dibuka (DN-005).

## 6. Berhenti dan tanya kalau

- Manual tidak menjawab atau saling bertentangan.
- Perlu menyentuh file di luar card.
- Test baru bisa lulus hanya dengan mengubah nilai tuning atau test lama.
- `InputFrame` perlu berubah dari bentuk di `8beff27`.

## 7. Yang dikerjakan Budi dan C-BUD

| Tiket | Hasil | Target |
|---|---|---|
| DOC-010 | DN-001 sampai DN-005 dan card C-0001 sampai C-0004 | Senin 30 Nov |
| DOC-009 | Aturan agent dan temuan PR 2 | Selasa 1 Des |
| DOC-011 | Replan dua orang | Jumat 4 Des |
| DOC-012 | Review hasil minggu ini | Jumat 4 Des |

Sesudah minggu ini, calon berikutnya adalah APP-017 (strings) dan APP-006 (devices). Budi memilih
di DOC-012, bukan ditentukan di sini.
