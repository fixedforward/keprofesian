import type { AdminProfile, MasterListImportResult } from '../api'

interface GuideActor {
  name: string
  facts: { label: string; text: string }[]
}

interface GuideFlowStep {
  text: string
  kind?: 'check' | 'done'
  no?: string
}

interface GuideSection {
  id: string
  title: string
  tip?: string
  actors?: GuideActor[]
  flow?: GuideFlowStep[]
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
    adminGuide: 'Panduan admin',
    language: 'Bahasa',
    login: 'Masuk',
    myProfile: 'Profil saya',
    logout: 'Keluar',
  },
  errors: {
    no_master_match: 'Nomor telepon dan nama tidak cocok dengan data jemaat. Hubungi sekretariat gereja.',
    already_registered: 'Nomor ini sudah terdaftar. Klik Masuk untuk mengubah profil Anda.',
    invalid_phone: 'Nomor telepon tidak valid.',
    registration_not_found: 'Pendaftaran ini tidak ditemukan lagi. Daftar ulang.',
    invalid_code: 'Kode salah. Periksa email Anda dan coba lagi.',
    code_expired: 'Kode sudah tidak berlaku. Minta kode baru.',
    too_many_codes: 'Kode baru baru saja dikirim. Tunggu satu menit lalu coba lagi.',
    member_not_found: 'Belum ada profil dengan email atau nomor ini.',
    email_shared: 'Email ini dipakai oleh lebih dari satu jemaat. Masuk dengan nomor telepon Anda.',
    invalid_identifier: 'Isi email atau nomor telepon Anda.',
    profile_not_found: 'Profil Anda tidak ditemukan.',
  } as Record<string, string>,
  code: {
    sentTo: (email: string) => `Kami mengirim kode ke ${email}. Kode berlaku 10 menit. Tidak ada email? Cek folder spam.`,
    sentToYourEmail: 'Kami mengirim kode ke email di profil Anda. Kode berlaku 10 menit. Tidak ada email? Cek folder spam.',
    label: 'Kode dari email',
    submit: 'Konfirmasi',
    resend: 'Kirim ulang kode',
    resent: 'Kode baru sudah dikirim.',
  },
  login: {
    title: 'Masuk',
    intro: 'Masuk untuk mengubah profil Anda. Isi email atau nomor telepon dari profil Anda, lalu kami mengirim kode ke email Anda.',
    identifier: 'Email atau telepon',
    sendCode: 'Kirim kode',
    signUp: 'Daftar dulu',
    otherIdentifier: 'Pakai email atau nomor lain',
  },
  myProfile: {
    title: 'Profil saya',
    fixedHint: 'Nama dan telepon tidak bisa diubah, karena dicocokkan dengan data jemaat.',
    changeEmail: 'Ubah email',
    newEmail: 'Email baru',
    sendCode: 'Kirim kode',
    cancel: 'Batal',
    emailChanged: 'Email sudah diubah.',
    save: 'Simpan',
    saved: 'Perubahan disimpan.',
    deleteTitle: 'Hapus profil',
    deleteText: 'Profil Anda hilang dari direktori dan Anda keluar. Anda bisa mendaftar lagi nanti.',
    delete: 'Hapus profil saya',
    confirmDelete: 'Yakin ingin menghapus profil Anda?',
  },
  guide: {
    title: 'Panduan',
    intro: 'Cara memakai Profesi Jemaat, langkah demi langkah. Klik judul di bawah untuk langsung ke bagiannya.',
    contents: 'Isi panduan',
    tip: 'Tips',
    flow: 'Alur pendaftaran',
    yes: 'Ya',
    no: 'Tidak',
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
          'Klik **Kirim**. Kami mengirim kode 6 angka ke email Anda.',
          'Ketik kode itu dan klik **Konfirmasi**. Profil Anda langsung tampil di halaman **Publik**, dan Anda sudah masuk.',
        ],
      },
      {
        id: 'masuk',
        title: 'Masuk dan mengubah profil Anda',
        tip: 'Tidak ada email? Cek folder spam. Kode baru bisa diminta setelah satu menit.',
        steps: [
          'Klik **Masuk** di menu.',
          'Isi email atau nomor telepon dari profil Anda, lalu klik **Kirim kode**.',
          'Ketik kode dari email dan klik **Konfirmasi**. Anda tetap masuk selama 30 hari.',
          'Di **Profil saya**, ubah data Anda dan klik **Simpan**. Nama dan telepon tidak bisa diubah.',
          'Ingin memakai email lain? Klik **Ubah email**. Kami mengirim kode ke email baru itu.',
          'Ingin keluar dari direktori? Klik **Hapus profil saya**.',
          'Klik **Keluar** di menu untuk keluar.',
        ],
      },
      {
        id: 'gagal',
        title: 'Jika pendaftaran gagal',
        steps: [
          '**Tidak cocok dengan data jemaat**: periksa nama dan nomor. Jika sudah benar, hubungi sekretariat gereja. Mungkin data Anda belum ada.',
          '**Nomor ini sudah terdaftar**: profil Anda sudah ada. Klik **Masuk** untuk mengubahnya.',
          '**Kode salah** atau **kode sudah tidak berlaku**: klik **Kirim ulang kode** dan pakai kode di email terbaru.',
          '**Nomor telepon tidak valid**: periksa apakah nomornya lengkap.',
        ],
      },
    ] as GuideSection[],
  },
  adminGuide: {
    title: 'Panduan admin',
    intro: 'Cara mengelola Profesi Jemaat sebagai admin. Klik judul di bawah untuk langsung ke bagiannya.',
    sections: [
      {
        id: 'profil-vs-master-list',
        title: 'Master list dan profil: apa bedanya?',
        tip: 'Upload master list baru tidak pernah menghapus atau mengubah profil. Untuk menghapus profil, klik **Hapus** di daftar **Profil**.',
        actors: [
          {
            name: 'Master list',
            facts: [
              { label: 'Dari mana', text: 'File .xlsx dari gereja, di-upload oleh admin.' },
              { label: 'Isi', text: 'Nama dan nomor telepon semua jemaat.' },
              { label: 'Siapa melihat', text: 'Tidak ada. Tidak pernah tampil di **Publik**.' },
              { label: 'Untuk apa', text: 'Memeriksa apakah orang yang mendaftar adalah jemaat.' },
            ],
          },
          {
            name: 'Profil',
            facts: [
              { label: 'Dari mana', text: 'Diisi jemaat sendiri saat mendaftar.' },
              { label: 'Isi', text: 'Nama, telepon, email, bidang usaha, perusahaan, jabatan, link.' },
              { label: 'Siapa melihat', text: 'Semua orang di **Publik**, jika statusnya **Aktif**.' },
              { label: 'Untuk apa', text: 'Supaya jemaat bisa saling menemukan profesinya.' },
            ],
          },
        ],
        steps: [
          'Bayangkan master list sebagai **daftar tamu** dan profil sebagai **kartu nama**. Hanya orang di daftar tamu yang boleh membuat kartu nama, tetapi tidak semua tamu membuatnya.',
          'Satu jemaat di master list punya paling banyak satu profil yang tampil. Banyak jemaat di master list tidak punya profil sama sekali.',
          'Nama dan telepon di profil disalin saat mendaftar. Jika gereja kemudian mengubah nama di master list, profil tidak ikut berubah.',
          'Jemaat yang tidak ada lagi di file master list baru **tidak bisa mendaftar lagi**. Profil yang sudah dia buat tetap tampil, dan dia tetap bisa **Masuk**.',
          'Contoh: Budi ada di master list, mendaftar, dan profilnya **Aktif**. Bulan depan Budi tidak ada di file baru. Budi tidak bisa mendaftar lagi, tetapi kartunya tetap di **Publik** sampai admin atau Budi sendiri menghapusnya.',
        ],
      },
      {
        id: 'cara-kerja',
        title: 'Cara kerja aplikasi',
        tip: 'Jemaat tidak punya password. Mereka selalu masuk dengan kode dari email. Hanya admin yang login dengan password.',
        flow: [
          { text: 'Jemaat mengisi **Registrasi**: nama, telepon, email dan bidang usaha.' },
          { text: 'Nomor telepon valid?', kind: 'check', no: '"Nomor telepon tidak valid". Tidak ada yang disimpan.' },
          {
            text: 'Nama dan telepon cocok dengan jemaat aktif di **master list**?',
            kind: 'check',
            no: '"Tidak cocok dengan data jemaat". Tidak ada yang disimpan.',
          },
          { text: 'Jemaat ini belum punya profil **Aktif**?', kind: 'check', no: '"Nomor ini sudah terdaftar". Jemaat bisa **Masuk**.' },
          { text: 'Profil disimpan dengan status **Menunggu kode**. Kode 6 angka dikirim ke email.' },
          { text: 'Kode benar dan masih berlaku?', kind: 'check', no: 'Profil tetap **Menunggu kode**. Jemaat bisa klik **Kirim ulang kode**.' },
          { text: 'Status **Aktif**: profil tampil di **Publik**, dan jemaat sudah masuk.', kind: 'done' },
        ],
        steps: [
          'Gereja mengirim **master list**: file .xlsx dengan nama dan nomor telepon jemaat.',
          'Admin meng-upload master list di halaman **Admin**. Hanya jemaat yang ada di file itu yang bisa mendaftar.',
          'Jemaat mendaftar di **Registrasi** dengan nama, telepon dan email. Nama dan telepon harus cocok dengan master list.',
          'Jemaat menerima kode di email. Sampai kode itu diisi, statusnya **Menunggu kode** dan profilnya belum tampil.',
          'Setelah kode benar, statusnya **Aktif** dan profilnya langsung tampil di **Publik**.',
          'Nanti jemaat bisa **Masuk** dengan email atau telepon dan kode baru, lalu mengubah atau menghapus profilnya sendiri.',
          'Admin melihat semua profil, juga yang **Menunggu kode** dan **Dihapus**, di halaman **Admin**.',
        ],
      },
      {
        id: 'peran',
        title: 'Siapa bisa apa',
        steps: [
          '**Pengunjung** (tanpa login): mencari di **Publik**, mendaftar, dan membaca **Panduan**.',
          '**Jemaat** (setelah **Masuk**): semua yang pengunjung bisa, plus mengubah dan menghapus profilnya sendiri. Nama dan telepon tidak bisa diubah.',
          '**Admin** (login di **Admin**): upload master list, melihat semua profil, menghapus profil, dan membaca **Panduan admin**.',
        ],
      },
      {
        id: 'admin',
        title: 'Upload master list',
        tip: 'Jemaat yang tidak ada lagi di file baru tidak bisa mendaftar lagi. Profil yang sudah ada tetap tampil.',
        steps: [
          'Klik **Admin** di menu dan login dengan email dan password admin.',
          'Di **Upload master list**, pilih file .xlsx dari gereja. Lihat contoh file di bawah.',
          'Klik **Upload**.',
          'Baca hasilnya: berapa jemaat ditambah, berapa diubah, dan berapa tidak ada lagi di file.',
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
    noticeTitle: 'Sebelum mendaftar',
    notice: [
      'Anda harus sudah terdaftar sebagai jemaat **GPIB Filadelfia**. Nama dan nomor telepon Anda dicocokkan dengan data jemaat gereja. Belum terdaftar? Hubungi sekretariat gereja dulu.',
      'Pakai **email asli** yang bisa Anda buka. Kami mengirim kode ke email ini untuk menyelesaikan pendaftaran, dan nanti setiap kali Anda masuk.',
    ],
    success: 'Pendaftaran berhasil. Profil Anda sudah tampil di direktori.',
    viewDirectory: 'Lihat direktori',
    name: 'Nama',
    phone: 'Telepon',
    phoneHint: 'Wajib untuk memastikan bahwa Anda anggota jemaat. Gunakan nomor yang terdaftar di data jemaat.',
    email: 'Email',
    emailHint: 'Wajib. Pakai email asli: kode untuk menyelesaikan pendaftaran dan untuk masuk nanti dikirim ke sini.',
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
    checkEmail: 'Cek email Anda',
    viewMyProfile: 'Lihat profil saya',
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
      'File .xlsx dengan 10 anggota palsu. Jika di-upload, semua jemaat asli tidak bisa mendaftar lagi, jadi pakai hanya untuk tes.',
    downloadSample: 'Download contoh (.xlsx)',
    invalidMasterList: 'File bukan master list yang valid.',
    importSummary: (result: MasterListImportResult) =>
      `${result.added} ditambah, ${result.updated} diubah, ${result.deactivated} tidak ada lagi di file`,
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
      Pending: 'Menunggu kode',
    } as Record<AdminProfile['status'], string>,
    remove: 'Hapus',
    confirmRemove: (name: string) => `Hapus profil ${name}?`,
  },
}

export type Texts = typeof id
