# 📚 Kütüphane Yönetim Sistemi 

Kütüphane operasyonlarını dijitalleştiren ve yönetim süreçlerini kolaylaştıran modern bir masaüstü uygulamasıdır. Bu proje; kütüphane çalışanlarının envanter takibini, üye yönetimini, ödünç verme süreçlerini ve stratejik raporlamayı tek bir merkezden yönetmesini sağlar. 

# 📌 Proje Özellikleri 

Giriş ve Yetkilendirme: Kullanıcı mail ve şifre doğrulaması ile "Yönetici", "Personel" ve "Kullanıcı" rollerine göre özelleştirilmiş erişim panelleri. 

Envanter (Kitap) Yönetimi: Kütüphanedeki kitapların ISBN, ad, yazar ve tür bilgilerine göre listelenmesi ve yönetilmesi.

Üye İşlemleri: Sisteme yeni kullanıcı/personel kaydı yapma, bilgileri doğrulama, güncelleme ve üyelik sonlandırma işlemleri. 

Ödünç & İade Takibi: Kitapların hangi üyede olduğunu, veriliş tarihini ve iade durumunu takip eden merkezi sistem. 

Gecikme Yönetimi: Teslim tarihi geçen kitapların ve iade edilmemiş işlemlerin anlık olarak raporlanması. 

Talep Sistemi: Kullanıcıların mevcut olmayan kitaplar için yöneticiye dijital talep gönderebilmesi. 

İstatistiksel Analiz: Tür bazlı kitap dağılımı ve aylık ödünç alma oranlarının tablo/grafik üzerinden takibi. 

# 📂 Kullanılan Teknolojiler 

C# (.NET Framework): Programlama dili. 

Windows Forms: Masaüstü uygulama tasarımı 

MySQL: Veri tabanı. 

Katmanlı Mimari: Veri Erişim Katmanı (DAL), İş Katmanı (BLL), Sunum Katmanı (UI) 

# Diyagram 

## User-Case Diyagramı 

<img width="1920" height="1080" alt="Giriş Ekranı (1)" src="https://github.com/user-attachments/assets/ec2cb851-07f4-4a50-a568-756251cf1ce5" />


# Ekran Görüntüleri  

## Giriş Ekranı 

<img width="645" height="528" alt="image" src="https://github.com/user-attachments/assets/5a271be6-35ad-44d5-a674-35a290cdd26a" />

Giriş Sayfası, Kütüphane yönetim sistemi kullanıcılarının uygulamaya erişim sağlamasını ve yetkilerine göre doğru sayfaya yönlendirilmesini sağlar. Kullanıcı adı ve şifre bilgilerine göre, sistem ilgili kullanıcının bir Kullanıcı mı, Personel mi yoksa Yönetici mi olduğunu kontrol eder ve bu doğrultuda uygun sayfayı açar. 

## Kullanıcı Ekranı

<img width="1212" height="427" alt="image" src="https://github.com/user-attachments/assets/ac575a45-5a8e-45cc-b9b5-54427e709eed" />

Kullanıcı Ekranı, Kullanıcıda aktif olarak emanet olan kitapları ve son teslim tarihlerini gösterir. Sağ üstteki Kitap talebi oluştur butonu, kullanıcının istediği fakat kütüphanede olmayan kitapları talep etmek içindir. Bu talep doğrudan yöneticinin ekranına düşer.  

## Personel Ekranı 

<img width="847" height="431" alt="image" src="https://github.com/user-attachments/assets/0eb77193-9328-45fe-951a-505c7e4ed74a" />

Personel ekranı, personeli istediği forma atan bir arayüzdür.

## Üye İşlemleri Ekranı 

<img width="539" height="523" alt="image" src="https://github.com/user-attachments/assets/703623ab-f721-4795-8516-a0293cdd2c2b" />

Üye işlemleri formunda personel ilgili bilgileri doldurarak yeni kullanıcıyı kaydeder. Personel yetkisi sebebiyle girilen kişi “kullanıcı” statüsüyle kaydolur.  

## Kitap İşlemleri Ekranı 

<img width="1315" height="517" alt="image" src="https://github.com/user-attachments/assets/7407478c-a4b4-4a97-a5fa-cb8892744c82" />

Personel, ilgili bilgileri girerek yeni kitabı kaydeder. Kayıtlı bir kitabı silmek istediğinde öznel bir değer olan ISBN numarasını girerek silme işlemini yapar.  

## Ödünç İşlemleri Ekranı 

<img width="1297" height="439" alt="image" src="https://github.com/user-attachments/assets/09bfd055-b4c1-4b17-ae63-ee52624fb0db" />

Personel kitabı ödünç alacak kullanıcının e-postasını ve ödünç alınacak kitabın ISBN değerini girer. Son teslim tarihi de seçildiğinde ödünç verilir. İade alma işlemi kitabın tablo üstünden seçilmesiyle olur.  

## Yönetici Ekranı 

<img width="711" height="430" alt="image" src="https://github.com/user-attachments/assets/55043994-6a7a-43af-935b-35abb9198dbc" />
<img width="712" height="429" alt="image" src="https://github.com/user-attachments/assets/aaae87d4-e8c7-456d-b18d-ba8e2217c661" />
<img width="707" height="422" alt="image" src="https://github.com/user-attachments/assets/65c9e0c0-4d04-469f-9916-43229a405a43" />
<img width="703" height="421" alt="image" src="https://github.com/user-attachments/assets/ccbd3723-3479-4e3d-972c-621ff576f674" />
<img width="707" height="421" alt="image" src="https://github.com/user-attachments/assets/2689d3bf-d53e-479b-8753-316191be2cbe" />

Genel anlamda bir raporlama ekranıdır. Yönetici teslimi geciken kitapları, hangi tür kitaptan kaç adet bulunduğunu, kullanıcıların talep ettiği kitapları, hangi ayda kaç tane kitap ödünç verildiğini görebilir. Yeni kullanıcı tanımlama kısmında yönetici ilgili bilgileri girerek yeni yönetici, personel ya da kullanıcı tanımlayabilir.

# 📞 İletişim

Herhangi bir sorunuz veya öneriniz varsa lütfen benimle iletişime geçin

E-posta: zeynepkapsiz41@gmail.com

# ▶ 𝚈𝚘𝚞𝚝𝚞𝚋𝚎 Video

Linkteki videodan otomasyonun detaylı anlatımı izleyebilirsiniz.

https://youtu.be/_p47pMrdS6U?si=sjSO8Z0MSXew1jym
















