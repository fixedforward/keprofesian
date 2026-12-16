import type { AdminProfile, MasterListImportResult } from '../api'

interface GuideSection {
  id: string
  title: string
  tip?: string
  steps: string[]
}

export const id = {
  languageName: 'Bahasa Indonesia',
  genericError: 'Terjadi kesalahan. Coba lagi.',
  noProfiles: 'Belum ada profil.',
  nav: {
    directory: 'Publik',
    register: 'Registrasi',
    admin: 'Admin',
    guide: 'Panduan',
    language: 'Bahasa',
  },
  guide: {
    title: 'Panduan',
    intro: 'Cara memakai Profesi Jemaat, langkah demi langkah. Klik judul di bawah untuk langsung ke bagiannya.',
    contents: 'Isi panduan',
    tip: 'Tips',
    sections: [
      {
        id: 'cari',
        title: 'Mencari profesi jemaat',
        steps: [
          'Klik **Publik** di menu.',
          'Ketik nama, pekerjaan atau alamat di kotak **Cari**. Hasilnya muncul sendiri, tanpa menekan tombol.',
          'Ingin melihat satu bidang usaha saja? Pilih bidangnya di **Semua kategori**.',
          'Hubungi orangnya lewat telepon atau email di kartunya, atau klik link Web / IG / FB.',
        ],
      },
      {
        id: 'daftar',
        title: 'Mendaftarkan profil Anda',
        tip: 'Anda hanya bisa mendaftar jika nama dan nomor telepon Anda ada di data jemaat gereja.',
        steps: [
          'Klik **Registrasi** di menu.',
          'Isi **Nama** seperti di data jemaat. Nama depan saja sudah cukup: "Budi" cocok dengan "Budi Santoso".',
          'Isi **Telepon** dengan nomor yang terdaftar di data jemaat. Nomor ini dipakai untuk memastikan bahwa Anda anggota jemaat. 0812..., +62 812... dan 812... semuanya bisa.',
          'Isi **Email**. Email ini wajib: nanti Anda login dengan email ini untuk mengubah profil Anda. Email tidak perlu ada di data jemaat.',
          'Pilih **Bidang usaha**.',
          'Isi kolom lain jika mau: perusahaan, jabatan, alamat, sertifikasi, hobby dan link.',
          'Centang kotak persetujuan. Tanpa centang, tombol **Kirim** tidak bisa diklik.',
          'Klik **Kirim**. Profil Anda langsung tampil di halaman **Publik**.',
        ],
      },
      {
        id: 'gagal',
        title: 'Jika pendaftaran gagal',
        steps: [
          '**Tidak cocok dengan data jemaat**: periksa nama dan nomor. Jika sudah benar, hubungi sekretariat gereja. Mungkin data Anda belum ada.',
          '**Nomor ini sudah terdaftar**: profil Anda sudah ada. Hubungi admin jika ingin mengubahnya.',
          '**Nomor telepon tidak valid**: periksa apakah nomornya lengkap.',
        ],
      },
      {
        id: 'admin',
        title: 'Untuk admin: upload master list',
        tip: 'Jemaat yang tidak ada lagi di file baru menjadi tidak aktif. Mereka tidak bisa mendaftar lagi, tetapi profil yang sudah ada tetap tampil.',
        steps: [
          'Klik **Admin** di menu dan login dengan email dan password admin.',
          'Di **Upload master list**, pilih file .xlsx dari gereja. Lihat contoh file di bawah.',
          'Klik **Upload**.',
          'Baca hasilnya: berapa jemaat ditambah, diubah dan dinonaktifkan.',
          'Baris yang salah dilewati dan disebut nomornya, misalnya "Baris 7: nomor telepon tidak valid". Perbaiki baris itu di Excel, lalu upload lagi.',
          'Untuk menghapus profil, klik **Hapus** di daftar **Profil**.',
        ],
      },
    ] as GuideSection[],
    example: {
      id: 'contoh-file',
      title: 'Contoh file master list',
      intro: 'Begini isi file .xlsx yang valid. Hanya sheet pertama yang dibaca.',
      required: 'wajib',
      notes: [
        'Kolom **No.Contact** dan **Nama Lengkap** wajib ada. Huruf besar atau kecil tidak penting.',
        'Baris judul di atas header boleh, asal header ada di 5 baris pertama.',
        'Kolom lain boleh ada atau tidak, misalnya **Pekerjaan**, **Hobby** dan **Alamat Tempat Tinggal (Lengkap)**.',
        'Nomor boleh ditulis 0812..., +62 812... atau 812...',
        'Baris tanpa nama, dengan nomor yang salah, atau dengan nomor yang sudah ada di baris lain dilewati.',
      ],
    },
  },
  categories: {
    Konstruksi: 'Konstruksi',
    Kuliner: 'Kuliner',
    'Jasa Keuangan': 'Jasa Keuangan',
    Teknologi: 'Teknologi',
    Perdagangan: 'Perdagangan',
    Pendidikan: 'Pendidikan',
    Kesehatan: 'Kesehatan',
    Hukum: 'Hukum',
    Lainnya: 'Lainnya',
  } as Record<string, string>,
  directory: {
    title: 'Cari profesi jemaat',
    search: 'Cari',
    searchPlaceholder: 'Cari nama, pekerjaan, alamat...',
    category: 'Kategori',
    allCategories: 'Semua kategori',
    certification: (value: string) => `Sertifikasi: ${value}`,
    hobby: (value: string) => `Hobby: ${value}`,
  },
  register: {
    title: 'Daftarkan profil profesi',
    success: 'Pendaftaran berhasil.',
    viewDirectory: 'Lihat direktori',
    name: 'Nama',
    phone: 'Telepon',
    phoneHint: 'Wajib untuk memastikan bahwa Anda anggota jemaat. Gunakan nomor yang terdaftar di data jemaat.',
    email: 'Email',
    emailHint: 'Wajib untuk login nanti, agar Anda bisa mengubah profil Anda.',
    company: 'Perusahaan/Toko',
    businessField: 'Bidang usaha',
    chooseBusinessField: 'Pilih bidang usaha',
    jobTitle: 'Jabatan',
    address: 'Alamat lengkap',
    certification: 'Sertifikasi profesi',
    hobby: 'Hobby',
    links: 'Web / IG / FB',
    linkLabel: (number: number) => `Label link ${number}`,
    linkUrl: (number: number) => `URL link ${number}`,
    linkLabelPlaceholder: 'Web / Instagram / Facebook',
    removeLink: 'Hapus link',
    addLink: 'Tambah link',
    consent: 'Saya setuju data profil, termasuk alamat lengkap, telepon, dan email, tampil di direktori publik.',
    submit: 'Kirim',
    errors: {
      no_master_match: 'Nomor telepon dan nama tidak cocok dengan data jemaat. Hubungi sekretariat gereja.',
      already_registered: 'Nomor ini sudah terdaftar.',
      invalid_phone: 'Nomor telepon tidak valid.',
    } as Record<string, string>,
  },
  admin: {
    title: 'Admin',
    loading: 'Memuat...',
    email: 'Email',
    password: 'Password',
    login: 'Login',
    wrongLogin: 'Email atau password salah.',
    devLogin: 'Login sebagai admin dev',
    loggedInAs: (email: string) => `Masuk sebagai ${email}`,
    logout: 'Logout',
    uploadTitle: 'Upload master list',
    file: 'File master list (.xlsx)',
    upload: 'Upload',
    sampleTitle: 'Contoh file',
    sampleText:
      'File .xlsx dengan 10 anggota palsu. Jika di-upload, semua anggota asli menjadi tidak aktif, jadi pakai hanya untuk tes.',
    downloadSample: 'Download contoh (.xlsx)',
    invalidMasterList: 'File bukan master list yang valid.',
    importSummary: (result: MasterListImportResult) =>
      `${result.added} ditambah, ${result.updated} diubah, ${result.deactivated} dinonaktifkan`,
    rowError: (row: number, reason: string) => `Baris ${row}: ${reason}`,
    rowErrors: {
      invalid_phone: 'nomor telepon tidak valid',
      missing_name: 'nama kosong',
      duplicate_phone: 'nomor telepon dobel',
    } as Record<string, string>,
    profiles: 'Profil',
    name: 'Nama',
    phone: 'Telepon',
    category: 'Kategori',
    status: 'Status',
    statuses: {
      Active: 'Aktif',
      Removed: 'Dihapus',
    } as Record<AdminProfile['status'], string>,
    remove: 'Hapus',
    confirmRemove: (name: string) => `Hapus profil ${name}?`,
  },
}

export type Texts = typeof id
