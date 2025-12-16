# 💣 Mayın Tarlası (Minesweeper)

**Mayın Tarlası**, C# programlama dili ve Windows Forms (WinForms) teknolojisi kullanılarak geliştirilmiş, klasik strateji oyununun modern bir uyarlamasıdır. Proje, Nesne Yönelimli Programlama (OOP) prensipleri ve rekürsif algoritmalar kullanılarak tasarlanmıştır.

## 🚀 Proje Hakkında

Bu proje, algoritma kurma becerilerini ve masaüstü uygulama geliştirme yetkinliğini sergilemek amacıyla geliştirilmiştir. Oyun, kullanıcıya dinamik zorluk seviyeleri sunar ve oyun alanını seçilen zorluğa göre anlık olarak (Runtime) oluşturur.

## 🛠️ Teknolojiler ve Mimari

* **Dil:** C#
* **Framework:** .NET (Windows Forms)
* **Mimari:** OOP (Object Oriented Programming)
* **Algoritmalar:**
    * **Flood Fill (Recursive):** Boş bir hücreye tıklandığında, komşu boş hücrelerin zincirleme olarak açılmasını sağlayan algoritma.
    * **Randomize Matrix Generation:** Mayınların her oyunda rastgele ve çakışmadan yerleştirilmesi.

## ⚙️ Temel Özellikler

### 🎚️ Dinamik Zorluk Seviyeleri
Oyun başında kullanıcıya 3 farklı mod sunulur ve pencere boyutu buna göre ayarlanır:
* **Kolay:** 8x8 Izgara - 10 Mayın
* **Orta:** 12x12 Izgara - 20 Mayın
* **Zor:** 16x16 Izgara - 40 Mayın

### 🎮 Oynanış Mekanikleri
* **Sol Tık:** Hücreyi açar.
* **Mayın Kontrolü:** Eğer açılan hücrede mayın varsa oyun biter 💥.
* **İpucu Sistemi:** Açılan hücrede mayın yoksa, etrafındaki (komşu 8 kare) mayın sayısını gösterir.
* **Otomatik Genişleme:** Etrafında hiç mayın olmayan bir alana tıklanırsa, güvenli bölge otomatik olarak genişler (Rekürsif Fonksiyon).
* **Yeniden Oyna:** Oyun bittiğinde tek tuşla tahta sıfırlanır ve yeni mayınlar dağıtılır.

## 📂 Sınıf Yapısı (Code Structure)

Proje temiz kod prensipleriyle modüllere ayrılmıştır:
* **`Form1.cs`**: Oyunun arayüzünü, butonları ve kullanıcı etkileşimlerini yönetir.
* **`Tahta` Sınıfı:** Oyunun matematiksel motorudur. Matris işlemlerini ve mayın mantığını yönetir.
* **`Hucre` Sınıfı:** Her bir karenin durumunu (Mayınlı mı? Açıldı mı? Komşu sayısı kaç?) tutar.
* **`HucreButton` Sınıfı:** Standart Windows butonundan türetilmiş, koordinat bilgisi taşıyan özel buton nesnesidir.

## 📷 Ekran Görüntüleri

| Zorluk Seçimi | Oyun Ekranı & Game Over |
|---------------|-------------------------|
| <img src="https://github.com/user-attachments/assets/6b6875cb-20bc-47e1-9a94-90d490770cc9" width="100%"> | <img src="https://github.com/user-attachments/assets/f5062a48-4336-4baa-af1a-7ff30827f3e6" width="100%"> |

---
Developed by **Firdevs Kara** | Computer Engineering Student 💻
