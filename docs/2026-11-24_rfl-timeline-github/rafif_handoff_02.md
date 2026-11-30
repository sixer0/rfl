# Handoff 02 untuk Rafif: 30 November – 5 Desember 2026

Disiapkan C-BUD atas permintaan Budi, menjawab pesanmu tanggal 30 November. Jawaban yang menyebut
DN masih usulan sampai DN itu disetujui di PR 15. Temuan rinci tetap di `rafif_review_handoff.md`.

## 1. Target minggu ini

Yang ditunjukkan hari Sabtu: **Boot → menu utama → pilih Training → kontrol karakter utama dengan
pad atau keyboard → pukul dummy → kembali ke menu.**

| Target | Card | Tiket | Hasil | Menunggu |
|---|---|---|---|---|
| Sel 1 Des | C-0001 | APP-001 | Boot scene dan setting proyek | PR 13–16 |
| Sel 1 Des | C-0002 | APP-003 | Tiket fixed-point ditutup dengan bukti | C-0001 |
| Rab 2 Des | C-0003 | APP-031 | Skrip test lokal | C-0001 |
| Rab 2 Des | C-0015 | ART-013 | **Wajib:** semua desain dan asset di-upload, dengan manifest | DN-010, tanda publish dari Budi |
| Rab 2 Des | C-0004 | APP-017 | String table ID dan EN | C-0001 |
| Kam 3 Des | C-0006 | ART-012 | Model karakter utama (remodel Blender) | Jawaban C-0015 dan open-questions 1–6 |
| Kam 3 Des | C-0005 | APP-016 | Port simulasi, 7.1 dan 7.3 beres | C-0002, C-0003 |
| Jum 4 Des | C-0007 | APP-032 | Input pad dan keyboard | C-0005 |
| Jum 4 Des | C-0008 | APP-034 | Menu utama dan pilih Training | C-0001, C-0004, C-0007 |
| Sab 5 Des | C-0009 | APP-033 | Karakter bisa dikontrol di training | C-0005 sampai C-0008 |

Pekerjaan asset sudah berjalan paralel, jadi C-0006 menunggu upload (C-0015), bukan kode. Tanggal ini usulan;
jalur penentunya C-0005, C-0007, C-0008, lalu C-0009. Jam kerja dan hari istirahat mengikuti
WORKING-RULES. Kalau waktu kurang: sederhanakan detail permukaan model dulu, lalu kurangi pose, lalu geser
C-0009 utuh. Regression test, provenance dan review tidak dipotong. Beri tahu Budi begitu satu card
terlihat meleset. DOC-008 (C-0014) pindah ke minggu depan.

## 2. Jawaban atas pesanmu

| Pertanyaan | Jawaban |
|---|---|
| APP-016 dan APP-006 | Usulan 1 dipakai; polling perangkat pindah ke APP-032 (DN-004). |
| Tuning di C# | Diusulkan boleh sampai APP-005, hanya untuk nilai dari `8beff27` (DN-003). |
| Card langkah 1 | C-0001. Check disalin dari tiket; cek Windows pindah ke APP-002 (DN-002). |
| Frame rate | Simulasi 60 tick/detik, render mengikuti VSync (DN-002). |
| POWER, SPEED, CpuLevel di port sim | Dibawa sebagai data pasif, tanpa layar atau perilaku (DN-006). |
| Backlog dan open-questions | Backlog di PR 14, open-questions di PR 15. |
| Temuanmu atas PR 2 | CR-01 dan DOC-009, PR 16. Aturan akun tidak diubah di sana. |

## 3. Sebelum mulai

1. Tulis sendiri setuju atau keberatan atas DN-001, DN-002, DN-003, DN-007, DN-008 dan DN-010 di PR 15, dengan
   SHA commit yang kamu baca. Persetujuanmu atas DN-003 pukul 07:20 UTC berlaku untuk teks lama; teksnya
   sudah berubah, jadi perlu ditulis ulang.
2. Tunggu Budi me-merge PR 14, 13, 15 dan 16. Mulai hanya kalau card ada di `docs/cards/` pada `main`.
3. Pakai branch baru dari `main`, satu branch per card. Jangan push lagi ke branch PR 7 dan PR 8.
4. Cek author sebelum push; alamatnya harus noreply:
   ```bash
   git log origin/main..HEAD --format='%h %an %ae %ce'
   ```
   Salin isi file **beserta `.meta`** dari PR 7 dan 8 lalu commit ulang. Jangan cherry-pick tanpa mengganti author.

## 4. Petunjuk per card

### C-0001 Boot scene
- `Boot.unity`: Main Camera dan Directional Light, build scene 0, commit `.meta`.
- `vSyncCount: 1` di level PC. `* text=auto` di baris pertama `.gitattributes`.
- Sebelum `run-tests.sh` ada, kutip run EditMode langsung dari Unity beserta versinya (DN-007).

### C-0002 Fixed-point
- Tidak ada kode baru. Cocokkan setiap box dengan kode dan test di `main`, lalu kutip buktinya.

### C-0003 Skrip test
- Baca XML hasil test: file hilang, 0 test, compile error, dan test gagal semuanya exit non-zero.
- Hanya `RFL_DOCS_ONLY=1` yang boleh skip, dengan exit 77. Watchdog mencetak "skipped", bukan "ok".
- Kutip satu run untuk setiap kasus, termasuk 0 test. Kembalikan perubahan ujinya.

### C-0004 String table
- Daftar file ada di baris Source tiket. Inline `LocDir`, dan jangan bawa `ProjectSetup` atau `Glyphs`.
- Buang baris Versus/CPU yang menjanjikan fitur. Baris `robot.*`, `move.*` dan `ui.class.*` tetap.

### C-0005 Port simulasi
- Tulis test yang gagal dulu untuk 7.1 dan 7.3, kutip kegagalannya, baru perbaiki.
- 7.1: kumpulkan hit kedua pemain sebelum damage diterapkan. Hasil harus sama kalau posisi ditukar.
- 7.3: bersihkan `PendingDash` dan `LinkQueued` di `Lock`.
- 7.4: perbaiki di kondisi keluar, atau dokumentasikan konvensi sekarang. Assertion rope-stun boleh
  berubah dengan alasan tertulis.

### C-0006 Model karakter utama
- Acuan tampilan dan proporsi: dokumen desain di Canva. Final: remodel di Blender.
- Mesh dan tekstur hasil generator hanya referensi, tidak ikut masuk repo (DN-009). Tulis jujur kalau
  remodel dijiplak langsung dari mesh hasil generator, dan tunggu jawaban open-questions 5.
- Jangan mengambil aset dari repo `swarm`; repo itu hanya pembanding.
- Nama joint persis seperti di card. Cek metadata file supaya tidak memuat nama atau path pribadi.

### C-0015 Upload desain dan asset (wajib)
- Tidak boleh ada desain atau asset yang hanya ada di Canva atau di komputer pribadi.
- Daftar file boleh disiapkan lokal sekarang; commit setelah C-0015 ada di `main`. Isi manifest: file, pembuat, tool, asal, lisensi, status, ukuran, SHA-256.
- Tempatnya repo `rfl`, folder `asset_src/`, lewat Git LFS (DN-010). Repo ini **public**: file yang sudah
  di-push tidak bisa ditarik kembali. Push (di branch mana pun) hanya file yang sudah ditandai
  `publish` oleh Budi sendiri.
- Lisensi belum jelas, hasil generator, atau elemen stock/template: tandai `blocked`, jangan commit,
  serahkan langsung ke Budi.
- Manifest lengkap diserahkan langsung ke Budi. Di repo hanya ada baris `publish`, dengan kode pemilik.
- Urutan PR: `.gitattributes` dan manifest dulu, lalu file per folder.
- Export Canva lengkap (PDF dan PNG per lembar karakter), ditambah file sumber `.blend` dan tekstur.
- Pekerjaan baru di-commit, atau diserahkan ke Budi kalau `blocked`, di hari kerja yang sama.

### C-0007 Input
- Tekanan tombol ditangkap setiap frame render, lalu satu `InputFrame` diambil per tick.
- Uji paritas pad dan keyboard dengan device tiruan di test, bukan jalur inject di build.

### C-0008 Menu utama
- Layar: title, pilih mode (Training pertama, Versus terlihat tapi nonaktif), quit.
- Daftar file ada di baris Source tiket; dependensi yang harus dilepas ada di card. Bahasa mengikuti sistem.
- Settings, credits, difficulty dan robot select tidak termasuk.
- Pad dan keyboard harus sama-sama bisa masuk dan kembali.

### C-0009 Wiring karakter ke training
- Alur data satu arah: device → `InputFrame` → `Simulation.Tick` → `MatchState` → view.
- Match driver yang memegang `MatchState`; view hanya membaca. KO di-reset otomatis. Tidak ada physics, root motion, atau Animator state machine.
- Pose dihitung dari frame simulasi; interpolasi hanya untuk gambar.
- Tinggi model tidak mengubah hitbox. Hitbox tetap dari simulasi.
- Dummy diam sudah cukup. Frame data, history, overlay dan dummy menyerang tetap di APP-010.
- Bukti: video atau rangkaian capture alur penuh dengan pad **dan** keyboard, console 0 error.

## 5. Isi wajib setiap PR

- Nomor card dan seluruh box, tercentang dengan bukti.
- Output test beserta jumlahnya, versi Unity, watchdog dan csharpier.
- Agent dan model yang dipakai, serta apa yang belum diverifikasi.
- Verdict review disiapkan agent reviewer terpisah, lalu dikonfirmasi Budi (DN-005).
- CI saat ini hanya mengecek dokumen. CI hijau bukan bukti test lulus.

## 6. Berhenti dan tulis di open-questions.md kalau

- Manual tidak menjawab atau saling bertentangan.
- Perlu menyentuh file di luar card, atau mengubah `InputFrame`.
- Test baru hanya lulus dengan mengubah nilai tuning, atau test lama selain rope-stun 7.4.
- Ada aset yang asal atau lisensinya tidak jelas.

## 7. Yang dikerjakan Budi dan C-BUD

| Target | Card | Tiket | Hasil |
|---|---|---|---|
| Sen 30 Nov | C-0011 | DOC-010 | DN-001 sampai DN-010, CR-01, CR-02, card, dan jawaban open-questions |
| Rab 2 Des | C-0015 | ART-013 | Menandai `publish`/`blocked`, membuka file dan mencocokkan SHA-256 |
| Sel 1 Des | C-0010 | DOC-009 | Aturan agent |
| Sab 5 Des | C-0012 | DOC-011 | Replan dua orang dan lima keputusan intake note |
| Sab 5 Des | C-0013 | DOC-012 | Review minggu ini |
