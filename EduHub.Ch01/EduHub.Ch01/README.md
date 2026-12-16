# EduHub.Ch01 � Domain Modeling & Requirements

EduHub l� h? th?ng qu?n l� c�u l?c b? v� s? ki?n sinh vi�n. B�i t?p Ch??ng 1 m� h�nh h�a mi?n nghi?p v? b?ng c�c th?c th? C# c� ?�ng g�i d? li?u, Factory Method v� ki?m tra ??u v�o.

## C�c l?p Domain

| L?p | M� t? |
|---|---|
| `Member` | H? s? th�nh vi�n g?m h? t�n, email v� th?i ?i?m t?o. |
| `Club` | C�u l?c b?, qu?n l� danh s�ch th�nh vi�n v� thao t�c th�m th�nh vi�n. |
| `Event` | S? ki?n thu?c CLB, c� th?i gian, s?c ch?a v� danh s�ch ??ng k�. |
| `Registration` | ??ng k� c?a th�nh vi�n, h? tr? x�c nh?n v� h?y theo tr?ng th�i. |
| `CheckIn` | B?n ghi check-in cho m?t ??ng k�, g?m ph??ng th?c v� th?i ?i?m. |

## Ch?y ?ng d?ng

C?n c�i .NET SDK 9.0.321 (ho?c b?n v� m?i h?n theo c?u h�nh `global.json`). T?i th? m?c ch?a `EduHub.Ch01.csproj`, ch?y:

```bash
dotnet run
```

?ng d?ng minh h?a quy tr�nh t?o CLB, th�m th�nh vi�n, t? ch?c s? ki?n, ??ng k�, x�c nh?n, check-in, b�o c�o v� x? l� vi ph?m nghi?p v?.

## ?nh minh h?a

![Demo Output](docs/demo-output.png)

T�i li?u: [User Stories](docs/user-stories.md) � [Class Diagram](docs/class-diagram.md).
