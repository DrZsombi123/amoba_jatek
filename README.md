# Amoba jatek

Ez egy C# WPF amoba beadando program. A jatek ket jatekosra keszult: az egyik jatekos `X`, a masik `O` jelet rak a tablara.

## Inditas

```powershell
dotnet run
```

## Felulet

- Bal oldalt lehet uj jatekot inditani, menteni, betolteni es statisztikat kerni.
- Kozepen lathato a kattinthato `N x N` tabla.
- Alul a statuszsor mutatja a kovetkezo jatekost, a nyertest vagy a hiba uzenetet.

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
