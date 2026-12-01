# Handoff 02 untuk Rafif: 30 November – 5 Desember 2026

Disiapkan C-BUD atas permintaan Budi, menjawab pesanmu tanggal 30 November. DN yang disebut
berlaku setelah PR catatan persetujuan di-merge. Temuan rinci tetap di `rafif_review_handoff.md`.

## 1. Target minggu ini

Yang ditunjukkan di akhir minggu: **Boot → menu utama → pilih Training → kontrol karakter utama
dengan pad atau keyboard → pukul dummy → kembali ke menu.**

Tidak ada tiket yang diikat ke hari tertentu. Yang penting semuanya terkirim minggu ini, dengan urutan:

| Card | Tiket | Hasil | Menunggu |
|---|---|---|---|
| C-0015 | ART-013 | **Wajib:** semua desain dan asset naik lewat PR yang dicek Budi | DN-013 |
| C-0001 | APP-001 | Boot scene dan setting proyek | Take-over check (C-0017) |
| C-0002 | APP-003 | Tiket fixed-point ditutup dengan bukti | C-0001 |
| C-0004 | APP-017 | String table ID dan EN | C-0001 |
| C-0022 | ART-014 | Model sementara (first pass) untuk pemain dan dummy | Aturan Git LFS di `main` |
| C-0006 | ART-012 | Model final | Lembar Canva baru dan export-nya, open-questions 1–6 |
| C-0005 | APP-016 | Port simulasi, 7.1 dan 7.3 beres | C-0002, C-0003 |
| C-0016 | APP-036 | Kontrol dan aturan mengikuti dokumen desain; lompat bebas dihilangkan | C-0005, export v1.2 |
| C-0007 | APP-032 | Input pad dan keyboard | C-0016 |
| C-0008 | APP-034 | Menu utama dan pilih Training | C-0001, C-0004, C-0007 |
| C-0009 | APP-033 | Karakter bisa dikontrol di training (satu model) | C-0022, C-0007, C-0008, C-0016 |

Jam kerja dan hari istirahat mengikuti WORKING-RULES. Kalau waktu kurang: sederhanakan detail permukaan
model dulu, lalu kurangi pose, lalu geser C-0009 utuh. Regression test, provenance dan review tidak
dipotong. DOC-008 (C-0014) pindah ke minggu depan.

**Cara kerja:** agent juga menulis program. Kamu, sebagai AI engineer, adalah supervisornya: tentukan
pendekatan, baca setiap diff, jalankan cek, dan putuskan apa yang masuk PR (CR-01).
**Sumber utama desain:** dokumen Canva, dalam bentuk export dengan revisi yang disebut Budi (DN-011).

## 2. Jawaban atas pesanmu

| Pertanyaan | Jawaban |
|---|---|
| APP-016 dan APP-006 | Usulan 1 dipakai; polling perangkat pindah ke APP-032 (DN-004). |
| Tuning di C# | Boleh sampai APP-005, hanya untuk nilai dari `8beff27` (DN-003). |
| Card langkah 1 | C-0001. Check disalin dari tiket; cek Windows pindah ke APP-002 (DN-002). |
| Frame rate | Simulasi 60 tick/detik, render mengikuti VSync (DN-002). |
| POWER, SPEED, CpuLevel di port sim | Dibawa sebagai data pasif, tanpa layar atau perilaku (DN-006). |
| Backlog dan open-questions | Backlog di PR 14, open-questions di PR 15. |
| Temuanmu atas PR 2 | CR-01 dan DOC-009, PR 16. Aturan akun tidak diubah di sana. |

## 3. Sebelum mulai

1. Persetujuanmu atas DN-001 sampai DN-011 sudah diterima (PR 15, 30 Nov, 09:18 UTC) dan ditautkan di
   decision log. Tidak ada yang perlu ditulis lagi.
2. Lakukan **take-over check** di `tools/ci_handoff.md` dulu (boleh sekarang), lalu C-0001. DN-001 sampai
   DN-012 sudah berlaku. Push asset menunggu DN-013: setelah
   itu lewat PR, dan Budi mengecek di sana.
   Model sementara (C-0022, first pass) dipakai untuk demo minggu ini; push-nya menunggu aturan Git LFS di `main`.
   Model final (C-0006) menunggu lembar stock body baru di Canva dan export-nya. Export Game Plan v1.2 tanggal 1 Des
   2026 menjadi acuan C-0016; **C-0007, C-0008 dan C-0009 menunggu C-0016** lewat urutannya.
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

### C-0002 Fixed-point
- Tidak ada kode baru. Cocokkan setiap box dengan kode dan test di `main`, lalu kutip buktinya.

### C-0003 dan C-0017 Pipeline CI (dikerjakan Budi dan C-BUD, lalu diserahkan ke kamu)
- Petunjuk pakai ada di `tools/ci_handoff.md` setelah PR-nya di-merge.
- Kamu mengulang satu run merah dan satu run hijau, lalu memegang pemakaian harian.
- Tidak ada secret atau lisensi Unity di CI. Test simulasi dan data jalan dengan .NET tanpa Unity.
- Pasang .NET SDK 11.0.100 di Mac. Naikkan `minimum_tests.txt` di root repo setiap menambah test
  (baris itu boleh diubah dari card mana pun). Test yang butuh Unity masuk `Tests/EditMode/Unity/`. Perubahan di `.github/` dan `tools/` tetap direview Budi.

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
- Rancang lembar stock body (depan, belakang, samping) di Canva dulu, lalu export dengan revisi dan tanggal.
- Prosesnya bebas, termasuk basis dari generator. File model yang di-upload wajib `.blend` yang sudah dimodifikasi
  di Blender (DN-014): capture **sesudah** dan daftar perubahan di PR; capture **sebelum** langsung ke Budi, jangan di PR. Sebutkan semua tool di PROVENANCE.
- Jangan mengambil aset dari repo `swarm`; repo itu hanya pembanding.
- Nama joint persis seperti di card. Cek metadata file supaya tidak memuat nama atau path pribadi.

### C-0015 Upload desain dan asset (wajib)
- Asset naik **lewat PR**, dan Budi mengecek di PR itu (DN-013, arahan Budi
  sebagai admin, berlaku setelah PR 25 di-merge; sampai itu jangan push asset). Baca DN-013 sebelum push pertama.
  Karyamu tetap milikmu (DN-010): kalau ada file yang tidak ingin kamu publikasikan, jangan push dan beri tahu Budi.
- Repo ini **public**: branch yang di-push sudah terlihat umum sebelum Budi mengecek, dan tidak bisa ditarik.
  Jalankan daftar di card **sendiri, bukan agent**, pada setiap file di setiap commit **sebelum push**. Ragu
  berarti tidak di-push; tanya Budi. Dokumen desain dan export-nya tidak di-push tanpa izin tertulis Budi.
- Hasil generator yang belum diubah (mesh, tekstur, gambar) tidak di-push, juga tidak di dalam `.blend` atau FBX.
  Bersihkan objek tersembunyi, file packed dan orphan data sebelum menyimpan (DN-014).
- Urutan PR: `.gitattributes` (Git LFS) dulu, lalu file per folder beserta baris manifest dan PROVENANCE.
- File yang ditahan: sebutkan ke Budi, dan simpan dua salinan.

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
- Aksi yang tersedia mengikuti tabel APP-036.
- Tinggi model tidak mengubah hitbox. Hitbox tetap dari simulasi.
- Dummy diam sudah cukup. Frame data, history, overlay dan dummy menyerang tetap di APP-010.
- Bukti: video atau rangkaian capture alur penuh dengan pad **dan** keyboard, console 0 error.

## 5. Isi wajib setiap PR

- Nomor card dan seluruh box, tercentang dengan bukti.
- Output test beserta jumlahnya, versi Unity, watchdog dan csharpier.
- Agent dan model yang dipakai, serta apa yang belum diverifikasi.
- Verdict review disiapkan agent reviewer terpisah, lalu dikonfirmasi Budi (DN-005).
- Check `core-tests` hijau di Linux, Mac dan Windows. Kalau menyentuh C# atau asset, tambah run Mac
  `tools/run-tests.sh --editmode` (dan `--playmode`) di Unity 6000.3.28f1 (DN-007).

## 6. Berhenti dan tulis di open-questions.md kalau

- Manual tidak menjawab atau saling bertentangan.
- Perlu menyentuh file di luar card (kecuali `minimum_tests.txt`), atau mengubah `InputFrame` (perlu DN baru, termasuk untuk C-0016).
- Test baru hanya lulus dengan mengubah nilai tuning, atau test lama selain rope-stun 7.4.
- Ada aset yang asal atau lisensinya tidak jelas.

## 7. Yang dikerjakan Budi dan C-BUD minggu ini

| Card | Tiket | Hasil |
|---|---|---|
| C-0011 | DOC-010 | DN-001 sampai DN-011, CR-01 sampai CR-03, card, jawaban open-questions |
| C-0003, C-0017 | APP-031, APP-035 | Pipeline CI, lalu handoff ke kamu |
| C-0010 | DOC-009 | Aturan agent |
| C-0018 | DOC-013 | Pengecekan PR asset |
| C-0019 | DOC-014 | Keputusan intake note dan tiket yang ditahan |
| C-0020 | DOC-015 | Aturan upload di hari yang sama |
| C-0021 | DOC-016 | Pemeriksaan PDF manual |
| C-0012 | DOC-011 | Replan dua orang |
| C-0013 | DOC-012 | Review minggu ini |
