# Tələbə Siyahısı İdxalçısı

C# Windows Forms (.NET Framework 4.8, C# 7.3) bonus tapşırığı.

## Funksiyalar
- `students.json` faylını Newtonsoft.Json ilə oxuyur.
- Tələbə adını, yaşını və e-poçtunu yoxlayır.
- 16–60 aralığından kənar və ədəd olmayan yaşlar üçün custom exception atır.
- Təkrar e-poçt və boş e-poçt hallarını ayrıca tutur.
- Düzgün tələbələri DataGridView-da, xətaları ListBox-da göstərir.
- Fayl tapılmadıqda və JSON formatı pozulduqda proqramın çökməsinin qarşısını alır.

## İşə salmaq
1. Visual Studio-da `StudentImporter.sln` faylını açın.
2. NuGet paketlərini bərpa edin (Newtonsoft.Json 13.0.3).
3. .NET Framework 4.8 Developer Pack quraşdırılmış olmalıdır.
4. Build və Start edin.

`students.json` faylı layihəyə Content kimi əlavə olunub və hər build zamanı output qovluğuna kopyalanır.

## Gözlənilən nəticə
Nümunə JSON faylı ilə 3 düzgün tələbə və 4 xətalı element göstərilir.

## Ekran görüntüləri
Təhvil verməzdən əvvəl aşağıdakı şəkilləri əlavə edin:
- `screenshots/success.png` — uğurlu yükləmə nəticəsi.
- `screenshots/file-not-found.png` — students.json olmayan hal.

Ekran görüntüləri proqramı öz kompüterinizdə işə saldıqdan sonra çəkilməlidir.
