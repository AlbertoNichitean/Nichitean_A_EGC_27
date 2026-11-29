# Laboratorul 07 – Shadere procedurale și materiale interactive

## 1. Răspunsuri la întrebări (Secțiunea 8)

### P1. Reîncărcarea shaderelor
* **Întrebare:** *Ce s-ar putea întâmpla dacă `Reload` ar șterge programul vechi **înainte** de a verifica dacă cel nou se compilează?*
* **Răspuns:** Dacă programul vechi ar fi șters (`GL.DeleteProgram`) înainte de verificarea compilării și link-uirii noului shader, iar în fișier există o eroare de sintaxă, aplicația ar rămâne fără un program shader valid. Obiectele care utilizează acel material nu ar mai putea fi randate corect (ar dispărea de pe ecran sau ar genera erori OpenGL în bucla de randare), în loc să continue să funcționeze cu ultima versiune validă.

### P2. Uniforme din C#: degradeul
* **Întrebare:** *Uniformele `uColorA` și `uColorB` sunt setate și în `Load`. De ce nu este suficient să le setăm acolo, ci trebuie setate la fiecare cadru?*
* **Răspuns:** În `Load` se trimit doar valorile inițiale ale culorilor. La apăsarea tastei `Space`, obiectele `Tween` (`_colorA` și `_colorB`) își recalculează valorile intermediare la fiecare cadru în `Update(dt)` pentru a realiza tranziția lină. Dacă nu am copia `_colorA.Value` și `_colorB.Value` în `UniformSet` la fiecare cadru, shaderul ar primi în continuare doar valorile statice din `Load`, iar animația culorilor nu ar fi vizibilă.

### P3. Modele repetitive
* **Întrebare:** *Creșteți `model.uScale` la 20 cu dungile active și priviți-le cu atenție: de ce unele dungi par mai groase decât altele? Legați observația de secțiunea 6.2.*
* **Răspuns:** Funcția `stripes` folosește `step(0.5, fract(p.x))`, care produce o tranziție bruscă (fără antialiasing), iar placa video eșantionează fragment shaderul discret, doar în centrele pixelilor. La `uScale = 20`, lățimea unei dungi nu se împarte exact la un număr întreg de pixeli pe ecran; în funcție de poziția centrelor pixelilor față de pragul `0.5`, unele dungi acoperă mai mulți pixeli decât cele alăturate (aliasing / efect Moiré). Acesta este efectul de margini „în trepte” din secțiunea 6.2, care se elimină prin netezirea tranziției cu `smoothstep` (și `fwidth`).

### P4. Discul cu unde
* **Întrebare:** *Ce se schimbă dacă înlocuiți `d * uFrequency - uTime * ...` cu `d * uFrequency + uTime * ...`? Dar dacă înlocuiți `distance(vUV, uCenter)` cu `abs(vUV.x - uCenter.x)`?*
* **Răspuns:**
  1. **Schimbarea semnului (`-` în `+`):** Se inversează sensul de propagare al undelor — inelele concentrice nu mai pornesc din centru spre exterior, ci converg din exterior spre centrul discului (pentru a păstra faza `d * uFrequency + uTime * uSpeed` constantă pe măsură ce `uTime` crește, distanța `d` trebuie să scadă).
  2. **Înlocuirea `distance(vUV, uCenter)` cu `abs(vUV.x - uCenter.x)`:** Distanța se măsoară doar pe axa orizontală față de dreapta `x = uCenter.x` (ignorând coordonata `y`). Discul rotund cu inele concentrice se transformă într-o bandă verticală traversată de dungi/unde verticale paralele care se deplasează stânga–dreapta.

### P5. Paleta cosinus
* **Întrebare:** *Ce vector al paletei (`a`, `b`, `c` sau `d`) trebuie schimbat ca un canal să se repete de **două** ori mai des decât celelalte? (Și de ce benzile coboară, deși `t` crește în timp?)*
* **Răspuns:**
  * Trebuie modificat vectorul **`c`** (frecvența din formula `a + b * cos(2π * (c * t + d))`), dublând componenta corespunzătoare acelui canal (`c.x` pentru roșu, `c.y` pentru verde sau `c.z` pentru albastru), deoarece `c` stabilește numărul de cicluri complete pe intervalul `[0, 1]`.
  * Benzile coboară spre polul sud deoarece `t = vUV.y * uRepeat + uTime * uSpeed`: pe măsură ce `uTime` crește, aceeași valoare de fază `t` se atinge pentru o coordonată `vUV.y` tot mai mică.

---

## 2. Cerințe de laborator implementate
- **`Shader.cs` (`Reload`):** reîncărcare la cald a shaderelor la salvarea fișierelor sau la apăsarea tastei `R`, păstrând programul vechi activ în caz de eroare de compilare.
- **`UniformSet.cs` (`Apply`):** transmiterea uniformelor `Vector2`, `Vector3`, `bool` (pe lângă `float`, `int`, `Color4`, `Matrix4`) către shaderul activ.
- **`Shaders/` și `LabScene.cs`:**
  - `gradient.frag` – degrade rotit cu `uAngle`, trepte (`uSteps`) și tranziție `Tween` între culori (`Space`).
  - `pattern.frag` – modele repetitive (`stripes`, `checker`, `gridLines`).
  - `rings.frag` – disc cu margini netede (`smoothstep`) și unde concentrice animate (`uTime`).
  - `palette.frag` – paletă cosinus Inigo Quilez cu tranziții `Tween` (`C`).
  - `noise.frag` – zgomot procedural și turbulență pe cub 3D.

---

## 3. Tema acasă – Varianta A: Ceasul (`Teme/ClockScene.cs`, `Shaders/clock.frag`)
- **Desenare procedurală în fragment shader:** cadran rotund pe un singur `Quad` cu exterior transparent (`Material.Transparent = true`), ramă cu umbrire radială, 60 de gradații (orele mai lungi și mai groase) și 3 ace (orar, minutar, secundar) cu umbră discretă și margini netezite (`smoothstep` + `fwidth`).
- **Animație sincronizată cu timpul de joc (`dt`):** unghiurile acelor sunt calculate în C# din timpul de joc (respectă pauza `P` și scara timpului `[` / `]`), iar secundarul sare o dată pe secundă printr-o mișcare scurtă `EaseOut`.
- **Controale interactive:**
  - `Tab`: comutare între scena laboratorului și scena ceasului (`tema: ceasul`).
  - `Space`: tranziție lină (`Tween`) între tema de zi și tema de noapte.
  - `↑` / `↓` și `←` / `→`: reglarea parametrilor `uRimWidth` (grosimea ramei), `uTickLength` (lungimea gradațiilor) și `uShowSeconds` (afișarea secundarului).
  - `U` / `I`: afișarea coordonatelor UV și a stării scenei în consolă.
