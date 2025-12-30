## .NET Garbage Collector (GC) İncelemesi

Garbage Collector (GC), .NET runtime'ının otomatik bellek yönetimi mekanizmasıdır.
Uygulamanın artık ihtiyaç duymadığı nesneleri tespit eder ve belleklerini serbest bırakır.
Bu sayede geliştiriciler manuel bellek yönetimi ile uğraşmak zorunda kalmaz.

GC olmasaydı, uygulamanın bellek kullanımı sürekli artar ve sonunda OutOfMemoryException oluşurdu.
GC olmayan dillerde, geliştirici bellek allocation ve deallocation işlemlerini manuel olarak yönetmek zorundadır.

---

## Temel Kavramlar

## 1) Stack, Heap ve JIT (Just-In-Time Compiler)
- Stack: Metot çağrıları ve value-type veriler için kullanılır. Hızlıdır, scope bitince otomatik temizlenir.
- Heap: Reference-type nesneler burada tutulur. GC tarafından yönetilir.
- JIT: IL kodunu çalışma anında makine koduna çevirir.

## 2) Destructor ve Finalizer
- Finalizer (~ClassName): GC tarafından çağrılır, unmanaged kaynakları temizlemek için kullanılır.
- Zamanı deterministik değildir, bu yüzden tek başına güvenilmez.

## 3) Large Object Heap (LOH)
- 85.000 byte üzerindeki nesneler LOH’a gider.
- Varsayılan olarak sıkıştırma yapılmaz.
- Fragmentation riski yüksektir.

## 4) Managed vs Unmanaged Resources
- Managed: GC tarafından otomatik yönetilir (string, list, object vb.).
- Unmanaged: GC tarafından bilinmez (File, Socket, DB connection, Handle).
- Unmanaged kaynaklar için Dispose gereklidir.

## 5) Memory Leak
- GC olmasına rağmen referansı tutulan nesneler bellekten atılamaz.
- Static referanslar, event subscription’lar ve cache yanlış kullanımı yaygın nedenlerdir.

---

## Garbage Collector Nasıl Çalışır? (Generations Mantığı)

GC, nesneleri ömürlerine göre nesillere (Generations) ayırır.

### Generation 0 (Gen 0) – Gençlik Dönemi
- new List<Product>() gibi yeni oluşturulan nesneler burada doğar.
- Çok kısa ömürlü nesnelerin çoğu burada temizlenir.
- Temizlik çok hızlıdır.
- Hayatta kalan nesneler sıkıştırılır (compaction) ve Gen 1’e taşınır.

## Generation 1 (Gen 1) – Olgunluk Dönemi
- Kısa ve uzun ömürlü nesneler arasındaki tampon bölgedir.
- Cache’e alınan veya request sonrası yaşayan nesneler burada bulunabilir.

## Generation 2 (Gen 2) – Yaşlılık Dönemi
- Uzun ömürlü nesneler buraya terfi eder.
- Static değişkenler ve Singleton servisler genelde buradadır.
- Full GC çalışır (Stop-The-World).
- Maliyetlidir.

## Large Object Heap (LOH) – Devlerin Mezarlığı
- 85.000 byte üzeri nesneler doğrudan LOH’a alınır.
- Gen 0/1 sürecinden geçmez.
- Fragmentation riski yüksektir.
- Performans sorunlarına yol açabilir.

---

## Dispose Pattern ve IDisposable

GC managed kaynakları temizler.
Ancak unmanaged kaynakların ne zaman serbest bırakılacağını bilemez.

Bu yüzden IDisposable ve Dispose Pattern kullanılır.

## Neden Kullanıyoruz?
- Dosya kilitlerini kaldırmak
- Veritabanı bağlantılarını connection pool’a iade etmek
- Belleği deterministik olarak temizlemek

---

## using Bloğunun Önemi

using anahtar kelimesi, blok bittiği anda Dispose() metodunun çağrılmasını garanti eder.

- Kaynaklar anında serbest bırakılır
- Finalizer beklenmez
- Memory leak riski azalır

---

## Özet

- GC otomatik bellek yönetimi sağlar. Sıralı temizlik yapılır. Örneğin Gen 1 temizlenmek isteniyorsa önce Gen 0 işleme tabi tutulur sonra Gen 1 temizlenir. Unmanaged kaynaklar için Dispose Patern kullanılmalıdır.
