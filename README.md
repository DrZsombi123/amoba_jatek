# Amoba jatek

Ez egy C# konzolos amoba beadando program. A jatek ket jatekosra keszult: az egyik jatekos `X`, a masik `O` jelet rak a tablara.

## Inditas

```powershell
dotnet run
```

## Menupontok

- `1 Uj jatek`: tabla meretenek bekerese.
- `2 Jatek mentese`: az aktualis allas mentese CSV fajlba.
- `3 Jatek betoltese`: mentett allas betoltese CSV fajlbol.
- `4 X lepes`: X jel lerakasa.
- `5 O lepes`: O jel lerakasa.
- `6 Statisztika`: informaciok az aktualis jatekrol.
- `0 Kilepes`: program bezarasa.

## Szabalyok

- A tabla merete `N x N`, ahol `N` legalabb 5 es legfeljebb 30.
- Csak ures mezore lehet lepni.
- A jatekosok felvaltva lepnek.
- Az nyer, akinek eloszor lesz 5 jele egymas mellett vizszintesen, fuggolegesen vagy atlosan.
- Ha betelik a tabla es nincs nyertes, a jatek dontetlen.

## Mentes

Az alapertelmezett mentesi fajl:

```text
saves/amoba_save.csv
```

A mentes CSV formatumu, pontosvesszovel elvalasztott szoveges fajl. A program nem hasznal JSON mentest.
