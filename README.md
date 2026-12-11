## Răspunsuri întrebări – Laborator 08 (Iluminare Gouraud și Phong. Normale de suprafață)

### P1. Lumina ambientală și difuză (TODO 8.1)
**Ce s-ar vedea dacă ați scrie `dot(N, L)` fără `max(..., 0.0)`? Dar cu `L = normalize(P - uLightPos)`?**

* **Fără `max(..., 0.0)`:** Pe partea obiectului orientată opus sursei de lumină (unghi $> 90^\circ$), produsul scalar `dot(N, L)` devine negativ. Adunând o valoare negativă la componenta ambientală, lumina difuză scade din cea ambientală, făcând ca zona din umbră să devină complet neagră (trunchiată la `0.0` la afișare) chiar și atunci când $k_a > 0$, pierzându-se detaliile din zonele umbrite.
* **Cu `L = normalize(P - uLightPos)`:** Vectorul $\mathbf{L}$ este inversat (orientat dinspre sursa de lumină spre suprafață, în loc de la suprafață spre sursă). Iluminarea difuză se inversează complet: fețele orientate opus luminii devin luminate, iar cele orientate spre lumină rămân în umbră.

---

### P2. Matricea normalelor (TODO 8.2)
**De ce celelalte obiecte arată la fel înainte și după? Pentru ce transformări este `new Matrix3(model)` suficientă?**

* **De ce celelalte obiecte arată la fel:** Celelalte obiecte din scenă sunt doar translate, rotite sau scalate uniform (cu același factor pe toate axele $X, Y, Z$), transformări care nu distorsionează direcția normalelor. „Lentila”, în schimb, este scalată neuniform `(1.5, 0.4, 1.5)`, ceea ce aplatizează geometria pe axa $Y$; fără transpusa inversei $(M^{-1})^T$, normalele se înclină odată cu suprafața în loc să rămână perpendiculare pe ea.
* **Pentru ce transformări este `new Matrix3(model)` suficientă:** Pentru **translații** (eliminate automat de submatricea $3\times 3$), **rotații** (matrice ortogonale, pentru care $(R^{-1})^T = R$) și **scalări uniforme pozitive** ($s_x = s_y = s_z = s > 0$, deoarece $(sR)^{-1\,T} = \frac{1}{s}R$ are aceeași direcție cu $R$, iar factorul de scalare este eliminat la renormalizarea cu `normalize()` în shader).

---

### P3. Componenta speculară: Gouraud (TODO 8.3)
**De ce, la sfera cu 8 × 4 fețe, pata de lumină dispare uneori aproape complet, deși lumina este în fața sferei?**

* În umbrirea **Gouraud**, iluminarea (inclusiv componenta speculară) se calculează **doar în vârfurile** poligoanelor, iar culorile obținute sunt interpolate liniar pe suprafața triunghiurilor. La o sferă cu rezoluție mică ($8 \times 4$), distanța dintre vârfuri este mare; când direcția de reflexie trece prin interiorul unui triunghi (între vârfuri), unghiul față de observator este mare în toate cele trei vârfuri ale feței, deci intensitatea speculară calculată în vârfuri este aproape `0` și pata dispare prin interpolare.

---

### P4. Umbrirea Phong (TODO 8.4)
**Ștergeți `normalize` din `vec3 N = normalize(vNormal);` și salvați: ce se schimbă pe sfera cu 8 × 4 fețe? Explicați.**

* **Ce se schimbă:** Pata speculară își pierde forma rotundă și uniformă, devenind mai slabă în interiorul triunghiurilor și lăsând vizibile muchiile fețelor (rețeaua poligonală devine perceptibilă).
* **Explicație:** Interpolarea liniară a doi vectori unitari diferiți din vârfuri produce în interiorul triunghiului un vector cu lungime **mai mică decât 1** ($\|\mathbf{vNormal}\| < 1$, minimul fiind în centrul feței). Deoarece produsele scalare `dot(N, L)` și `dot(R, V)` depind direct de lungimea lui $\mathbf{N}$, scăderea lungimii normalei reduce artificial intensitatea iluminării (mai ales la componenta speculară, unde eroarea este amplificată de ridicarea la puterea `uShininess`).

---

### P5. Normalele calculate din triunghiuri (TODO 8.5)
**Cubul cu 8 vârfuri folosește același `ComputeNormals`, care e corect. De ce arată greșit? Ce ar trebui schimbat la formă, nu la funcție?**

* **De ce arată greșit:** Într-un cub cu 8 vârfuri partajate (`SharedCube`), fiecare colț este comun la trei fețe perpendiculare. `ComputeNormals` face media normalelor triunghiurilor adiacente, rezultând normale orientate „în diagonală” la colțuri; interpolarea acestora face cubul să pară „umflat” și șterge muchiile dure.
* **Ce trebuie schimbat la formă:** Trebuie **duplicate vârfurile de pe muchii/colțuri** (ca în `Shapes.Cube`, care folosește 24 de vârfuri — câte 4 vârfuri separate pentru fiecare dintre cele 6 fețe), astfel încât fiecare față să aibă propriile vârfuri și propria normală perpendiculară pe planul feței.

---

### P6*. Blinn-Phong și atenuarea (TODO 8.6)
**De ce componenta ambientală nu se înmulțește cu atenuarea?**

* Atenuarea modelează scăderea intensității unei **surse de lumină punctiforme** odată cu distanța față de aceasta. Componenta ambientală reprezintă o aproximare globală a **luminii indirecte** (împrăștiate din mediul înconjurător), care nu provine dintr-o sursă punctuală și nu depinde de distanța față de lampă; înmulțirea ei cu atenuarea ar face ca obiectele îndepărtate să devină complet negre.
