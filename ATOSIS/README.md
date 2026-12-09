# ATOSIS — Akademik Teşvik Ödeneği Sistemi

## Çalıştırma 

- .NET 8, MySQL (`atosis`), bağlantı `appsettings.json`, ilk önce db.sql çalıştırılmalı *(Planlanan: Migration ile veritabanı ve tablolar otomatik oluşturulacak.)*
- `dotnet run` → giriş: `http://localhost:5294` veya `https://localhost:7097`
- Kullanıcı adı `@giresun.edu.tr` olmadan da yazılabilir; şifre örnek kayıtlarda `12345`
- Birden fazla rolü olan kullanıcı önce rol seçer, sonra ilgili panele düşer

---

## İşleyiş

1. Öğretim elemanı (standart kullanıcı) aktif dönem ve takvim penceresi açıkken başvuru yapar: beyan puanı, kanıt dosyaları, aydınlatma metni, beyan formu.
2. **Birim akademik teşvik komisyonu** kendi fakültesindeki dosyaları inceler, oy verir (onay veya revize; birim **red veremez**). Revizede aday dosyayı günceller.
3. Tüm üyeler onayladıktan sonra imzalı Form 2-3–4 yüklenir; dosya **ATDDİK**’e gider. *(Mevcut sürümde oylama tamamlandıktan sonra komisyon üyelerinden herhangi biri sevk işlemini gerçekleştirebilmektedir. Planlanan geliştirmede bu yetki yalnızca komisyon başkanına verilecektir, toplu sevk — eksikler.)*
4. **ATDDİK** inceleme / itiraz takvimine göre onay, red veya revize verir. Ön sonuç sonrası aday itiraz edebilir.
5. **Sekreterya** takvimi, dönemleri ve komisyon atamalarını yönetir; başvuruları salt okunur izler. **Admin** buna katsayı düzenleme ve sekreterya ataması ekler.

Durum sırası kabaca: Yeni başvuru → İncelemede → Onay / Revize → Birim süreci tamamlandı (ATDDİK’e sevk) → ATDDİK kararı → gerekirse İtiraz.

---

## Başlıca tablolar

- `Kullanicilar`, `Unvanlar`, `Fakulteler`, `Bolumler`
- `Roller`, `Kullanici_Roller`, `Yetkiler`, `Rol_Yetkileri`
- `Komisyon_Turleri`, `Komisyonlar`, `Komisyon_Uyeleri`, `Komisyon_Degerlendirmeleri`
- `Akademik_Donemler`, `SurecTakvimleri`
- `Basvurular`, `Basvuru_Dosyalari`, `Basvuru_Hareketleri`, `Basvuru_Durum_Tanimlari`
- `Faaliyet_Kategorileri`, `Faaliyetler`, `Makale`, `Indeksler`, `QSiniflari`, `Nitelikler`
- `Duyurular`, `SistemLoglari`

---

## Roller ve paneller

Girişte seçilen role göre menü değişir. Hepsinin ortak ekranı **Genel bakış** ve **Yardımcı bilgiler / formlar**dır.

### Standart kullanıcı

- **Yeni başvuru:** Puan beyanı ve dosya yükleme
- **Başvurularım:** Durum takibi, revize, itiraz
- **Akademik teşvik puanı hesaplama:** Elle / yerel katsayılarla hesap *(kalkacak; puan YÖKSİS’ten gelecek — eksikler)*
- **YÖKSİS:** Akademik aramadan faaliyet çekme (şu an kazıma ile)

### Birim komisyon üyesi

- **Gelen başvurular:** Kendi biriminin dosyaları, oy (onay / revize)
- **Komisyon kararları:** Üyeler ve oylar
- **Komisyon üye yönetimi:** Yalnızca birim **başkanı** kendi komisyonuna üye ekler / çıkarır
- Onaylanan dosyayı Form 2-3–4  ile ATDDİK’e sevk (mevcut davranış: oylama bitince herhangi bir üye)

### ATDDİK (Akademik Teşvik Düzenleme, Denetleme ve İtiraz Komisyonu)

- Birim süreci biten ve itiraz edilen dosyaları inceler
- Onay / red / revize; redde açıklama zorunlu
- Nihai karar takvim pencerelerine bağlıdır

### Sekreterya

- Gelen başvurular (salt okunur)
- **Tüm kullanıcılar**
- **Komisyon atamaları** (listeden üye ekleme)
- **Komisyon kararları** özeti
- **Süreç takvimi / dönem** yönetimi
- **Yardımcı bilgiler / formlar** üzerinden duyuru ekleme-silme

### Admin

- Sekreteryanın tüm ekranları
- **Katsayılar** (ünvan, indeks, Q, nitelik, kategori tavanı) — *(bu özellik kalkacak — eksikler)*
- Kullanıcıya sekreterya rolü verme / alma
- Oylama yapmaz

### Süper kullanıcı

- Sistem logları / debug
- Yardımcı bilgiler

*(Yetkili kullanıcı rolü veritabanında tanımlıdır; ana paneller pratikte yukarıdaki roller üzerinden açılır.)*

---

## Yapılacaklar / eksiklikler

1. **LDAP:** Kullanıcılar şu an veritabanından geliyor. LDAP bağlanacak. Sekreterya komisyon atamasında üyeler **sicil numarası** ile yazılacak.
2. **Excel şablonu:** Komisyon üyesi seçiminde sekreterya Excel şablonu doldurup yükleyecek; kayıtlar temel alandaki tabloya işlenecek. Şu an yalnızca listedeki kullanıcılardan tek tek ekleniyor.
3. **Duyurular:** Şu an yalnızca Yardımcı bilgiler / formlar panelinde. İstenen panele (ör. genel bakış) duyuru ekleme / gösterme gelecek.
4. **YÖKSİS ve kanıt:** Standart kullanıcıda YÖKSİS verisi web scraping ile alınıyor; bu düzeltilecek. Kanıt dosyaları faaliyet bazında **bireysel** yüklenecek (şu an toplu).
5. **ATDDİK’e sevk:** Birim başvurularını ana komisyona **yalnızca birim komisyon başkanı**, **toplu** gönderecek. Şu an herkes oy verdikten sonra komisyondaki herhangi biri gönderebiliyor.
6. **Puan hesabı:** Akademik puan şu an panelde manuel hesaplanıyor; katsayılar veritabanında tutuluyor ve admin’den değiştirilebiliyor. Bu özellik kalkacak. Puan **YÖKSİS’ten çekilecek**.
7. **Veritabanı ve Migrasyon:** Veritabanı ve tablolar şu an manuel oluşturuluyor. Migration yapısı entegre edilerek proje çalıştırıldığında veritabanı ve tabloların otomatik oluşturulması sağlanacak.
