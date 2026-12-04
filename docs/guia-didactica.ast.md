# Guía didáutica — Recomendaciones lliteraries con datos

**Proyeutu:** Mr. Momo — Recomendaos por tipu de llibru
**Ferramienta:** `MrmomoRecomendados` (.NET 10, Windows/Linux)
**Nivel recomendáu:** ESO, Bachilleratu, Formación Profesional y educación de
persones adultes. Adaptable a Primaria col sofitu del profesoráu.
**Duración:** 2 a 4 sesiones de 50–60 minutos.
**Árees:** Llingua y Lliteratura, Matemátiques, Teunoloxía/Informática,
Educación Plástica y Visual, Ética y Valores.

---

## 1. Ficha téunica

| Elementu | Descripción |
| --- | --- |
| Fonte de datos | Catálogu públicu de <https://mrmomo.es/catalogo> |
| Formatu de salida | CSV (UTF-8 con BOM, compatible con Excel y LibreOffice) |
| Ferramienta | Aplicación de consola .NET, executable en Windows y Linux |
| Requisitos | Windows 10/11 x64 o Linux x64. La versión publicada nun necesita .NET |
| Tiempu d'execución | Menos de 10 segundos con una conexón normal |
| Datos personales | Nengunu: nun hai cuentes, cookies nin siguimientu |
| Llicencia | MIT (códigu). Los datos pertenecen a los sos titulares |

> **Idea clave pal alumnáu:** una recomendación nun cai del cielu. Daquién
> decide un criteriu, aplícalu a unos datos y obtien una llista. Esti proyeutu
> fai visible esi procesu y permite discutilu.

---

## 2. Oxetivos didáuticos

Al terminar l'actividá, l'alumnáu será capaz de:

1. Identificar qué ye un datu abiertu y qué condiciones tien la so reutilización.
2. Executar una ferramienta de llinia de comandos en Windows o Linux.
3. Interpretar y filtrar un ficheru CSV con una fueya de cálculu.
4. Calcular recuentos, medies y porcentaxes sencillos sobre un conxuntu real.
5. Diseñar un criteriu de recomendación y xustificalu con argumentos.
6. Detectar sesgos y llímites nuna seleición algorítmica.
7. Comunicar los resultaos con una ficha, una infografía o una campaña de
   llectura.

---

## 3. Competencies

- **Competencia en comunicación llingüística:** lleer, resumir y argumentar;
  ellaborar recomendaciones escrites y orales.
- **Competencia matemática y en ciencia, teunoloxía ya inxeniería:** contar,
  arrexuntar, calcular porcentaxes, lleer tables y gráficos.
- **Competencia dixital:** usar la terminal, xestionar ficheros, importar CSV,
  citar fontes y respetar la propiedá intelectual.
- **Competencia personal, social y d'aprender a aprender:** comparar criterios,
  revisar el trabayu propio y collaborar.
- **Competencia ciudadana:** reflexonar sobre algoritmos, sesgos y accesu a la
  cultura.

---

## 4. Materiales

- Ordenador con Windows o Linux.
- ZIP de la release `mrmomo-recomendados-1.0.0.zip`.
- Fueya de cálculu (Excel, LibreOffice Calc o Google Sheets).
- Proyeutor o pizarra dixital.
- Copia impresa d'esta guía y de la rúbrica d'evaluación.
- Conexón a Internet pa la primer execución.

---

## 5. Preparación del profesoráu

1. Descarga'l ZIP dende la páxina de *Releases* del repositoriu.
2. Descomprímelu nuna carpeta accesible pal alumnáu.
3. Comprueba que la primer execución funciona nel equipu del aula.
4. Llee el `README.ast.md` y l'apartáu «Uso responsable y llímites».
5. Decide si l'alumnáu usará Windows o Linux y prepara la ruta de los
   executables.
6. Ten preparáu un CSV d'exemplu (`docs/ejemplo-recomendados.csv`) por si falla
   la conexón.

> **Conseyu:** si la rede del centru bloquia la descarga, usa'l CSV d'exemplu y
> esplica que se xeneró cola mesma ferramienta. L'actividá d'analís pue facese
> igual.

---

## 6. Secuencia de sesiones

### Sesión 1 — Del catálogu a la entruga

**Oxetivu:** contextualizar, formular entrugues y acordar el criteriu.

1. **Activación (10 min).** Entruga al grupu: «¿Cómo escoyeríes un llibru pa
   daquién de 12 años?». Anota los criterios na pizarra: edá, tema, portada,
   autoría, númberu de páxines, recomendaciones d'amigos, premios…
2. **Esploración (15 min).** Abre <https://mrmomo.es/catalogo> y alcuentra:
   coleiciones, clasificaciones, años y númberu de llibros.
3. **Ética de los datos (10 min).** Esplica qué ye `robots.txt`, qué significa
   facer una sola petición y por qué hai que citar la fonte.
4. **Formulación d'hipótesis (15 min).** En grupos, escribid dos entrugues que
   se puedan responder col CSV. Exemplos:
   - ¿Qué coleición tien más llibros recientes?
   - ¿Cuántos llibros de 2026 hai en cada coleición?
   - ¿Qué clasificación temática ye la más frecuente?
5. **Cierre (5 min).** Cada grupu escribe la so entruga y el criteriu que va usar.

**Productu de la sesión:** dos entrugues d'investigación por grupu.

---

### Sesión 2 — Executar la ferramienta

**Oxetivu:** obtener el CSV y comprobar que los datos son correctos.

#### Windows

```bat
cd ruta\a\mrmomo-recomendados-1.0.0\windows-x64
MrmomoRecomendados.exe --per-type 5 --output recomendaos.csv
```

Tamién se pue facer doble clic en `run-windows.bat`.

#### Linux

```bash
cd ruta/a/mrmomo-recomendados-1.0.0/linux-x64
chmod +x MrmomoRecomendados
./MrmomoRecomendados --per-type 5 --output recomendaos.csv
```

#### Comprobaciones

- El programa amuesa «Libros encontrados: 1.102» (el númberu pue variar si la
  web camuda).
- Créase `recomendaos.csv`.
- El ficheru ábrese na fueya de cálculu con 11 columnes.
- La columna `tipo` contién les coleiciones y `Sin colección`.
- Los acentos vense correctamente (gracies al BOM UTF-8).

**Actividá rápida:** camuda `--per-type 5` por `--per-type 10` y compara'l
númberu de fileres. ¿Qué relación hai ente'l númberu de tipos y el total?

**Productu de la sesión:** un CSV por grupu y una captura del resume de consola.

---

### Sesión 3 — Analizar y visualizar

**Oxetivu:** convertir fileres n'información y n'argumentos.

Propón esta batería de xeres, adaptando'l nivel:

1. **Recuentu por tipu.** Usa una tabla dinámica o `CONTAR.SI` pa contar cuántos
   llibros hai por `tipo`.
2. **Años.** Calcula l'añu mínimu, máximu y la media. ¿Qué tipu tien los llibros
   más recientes?
3. **Páxines.** Calcula la media de `paginas` por coleición. ¿Hai diferencies?
4. **Clasificaciones.** Cuenta les clasificaciones más frecuentes. ¿Coinciden
   colo que esperabes?
5. **Gráficu.** Fai un gráficu de barres col númberu de llibros por coleición.
6. **Ficha de recomendación.** Escueye tres llibros y escribe pa caún:
   - a quién se lo recomendaríes;
   - una razón basada nos datos (añu, tema, páxines);
   - una razón lliteraria (títulu, portada, autoría);
   - una alvertencia o llímite.

**Entruga de debate:** «Si el criteriu fora “los más vendíos” en llugar de “los
más recientes”, ¿camudaría la llista? ¿Qué voces quedaríen fuera?».

**Productu de la sesión:** un gráficu y tres fiches de recomendación.

---

### Sesión 4 — Diseñar el nuesu propiu criteriu

**Oxetivu:** pasar de consumir datos a diseñar un algoritmu xustu.

1. **Llaboratoriu de criterios (20 min).** Cada grupu propón una regla:
   - «Los 5 más recientes de cada coleición».
   - «Los 5 con más páxines».
   - «Los 5 de temática de familia».
   - «Amiestu: 2 recientes + 2 clásicos + 1 sorpresa».
2. **Implementación (15 min).** Executa la ferramienta coles opciones
   disponibles:

```bash
# Por clasificación temática
MrmomoRecomendados --type-by classification --per-type 5

# Por añu
MrmomoRecomendados --type-by year --per-type 3

# Orde alfabéticu
MrmomoRecomendados --sort title

# Tolos llibros
MrmomoRecomendados --all
```

3. **Comparación (10 min).** Poned en común les llistes. ¿Qué llibros apaecen en
   varies? ¿Cuáles desaparen? ¿Por qué?
4. **Campaña (10 min).** Diseñad un cartel o una publicación pa la biblioteca
   del centru cola llista final y una nota metodolóxica: «Cómo escoyimos estos
   llibros».
5. **Cierre (5 min).** Reflexón individual: «¿Qué aprendí sobre los datos y
   sobre les recomendaciones?».

**Productu final:** campaña de llectura con llista, xustificación y nota
metodolóxica.

---

## 7. Adaptaciones

### Primaria (últimu ciclu)

- Executa tu la ferramienta y entrega el CSV yá filtrado.
- Trabaya solo les columnes `titulo`, `coleccion`, `paginas` y `anio`.
- Sustituye'l gráficu por pegatines o dibuxos.
- La ficha de recomendación pue ser oral o con un dibuxu.

### Bachilleratu y FP

- Amiesta un analís de sesgos: ¿qué autoríes o temátiques tán sobrerrepresentaes?
- Pide una memoria téunica con captures, comandos y decisiones.
- Propón una meyora del códigu: nuevu criteriu d'orde, otru formatu de salida o
  una opción pa filtrar por añu.

### Educación de persones adultes

- Rellaciona l'actividá con consumu cultural, biblioteques y competencia
  dixital.
- Debate sobre datos abiertos, privacidá y propiedá intelectual.

---

## 8. Evaluación

### Rúbrica (4 niveles)

| Criteriu | 4 — Escelente | 3 — Afayadizu | 2 — Básicu | 1 — Insuficiente |
| --- | --- | --- | --- | --- |
| Execución téunica | Executa y esplica los comandos; resuelve incidencies | Executa con ayuda puntual | Executa solo con instrucciones | Nun consigue executar |
| Calidá de los datos | Verifica fileres, columnes y codificación | Detecta la mayoría de comprobaciones | Comprueba solo lo básico | Nun verifica |
| Analís | Usa tables, gráficos y porcentaxes correctamente | Usa tables y un gráficu | Llee el CSV ensin transformalu | Nun interpreta |
| Argumentación | Xustifica el criteriu con datos y llímites | Xustifica con datos | Xustifica de forma xeneral | Nun xustifica |
| Ética y fontes | Cita la fonte, respeta robots.txt y reflexona sobre sesgos | Cita la fonte y respeta les normes | Menciona la fonte | Omite la fonte |
| Productu final | Campaña clara, orixinal y bien fundamentada | Campaña clara | Productu incompletu | Ensin productu |

### Instrumentos

- Observación directa durante les sesiones.
- CSV xeneráu y captura del resume.
- Ficha de recomendación.
- Gráficu o tabla.
- Campaña final.
- Reflexón individual.

---

## 9. Solución de problemes

| Problema | Causa probable | Solución |
| --- | --- | --- |
| «No se pudo descargar el catálogo» | Rede, proxy o web caída | Comprueba la conexón; usa `docs/ejemplo-recomendados.csv` |
| «No se ha encontrado ningún libro» | La web camudó d'estructura | Executa con `--verbose` y abre una incidencia col HTML |
| El CSV vese con caráuteres raros | Abrióse con una codificación incorreuta | Usa UTF-8; el ficheru yá lleva BOM |
| Windows bloquia el `.exe` | Filtru de seguridá | Verifica la fonte y les sumes SHA-256; permite la execución |
| Linux: «Permiso denegado» | Falta'l bit d'execución | `chmod +x MrmomoRecomendados` |
| Nun apaez «Sin colección» | Usóse `--only-collected` | Quita esa opción |
| El númberu de llibros camudó | La editorial actualizó'l catálogu | Ye normal; anota la fecha d'execución |

---

## 10. Glosariu

- **CSV:** testu planu con valores separtaos por comes; una filera por rexistru.
- **UTF-8 con BOM:** codificación que permite a Excel reconocer acentos y eñes.
- **Catálogu:** conxuntu de llibros que la editorial amuesa na so web.
- **Coleición:** llinia editorial con voz y públicu propios (Abrazos,
  Adamantium…).
- **Clasificación:** categoría temática del llibru (cuentos, fantasía, familia…).
- **Algoritmu:** conxuntu ordenáu de pasos pa resolver un problema.
- **Sesgu:** tendencia d'un criteriu a favorecer unos casos y dexar fuera otros.
- **Datu abiertu:** datu accesible y reutilizable con condiciones d'atribución.
- **`robots.txt`:** ficheru qu'indica a los robots qué rutes pueden rastrexar.
- **SHA-256:** buelga dixital d'un ficheru; sirve pa comprobar que nun camudó.

---

## 11. Enllaces

- Repositoriu: <https://github.com/BENDER35/mrmomo-recomendados>
- Espeyu: <https://gitlab.com/BENDER_5000/mrmomo-recomendados>
- Catálogu: <https://mrmomo.es/catalogo>
- Documentación téunica: [`README.ast.md`](../README.ast.md)
- CSV d'exemplu: [`ejemplo-recomendados.csv`](ejemplo-recomendados.csv)

---

## 12. Nota final pal profesoráu

Esti proyeutu nun pretende sustituir el criteriu d'un bibliotecariu o d'un
docente. Pretende facer visible una idea cenciella y poderosa: **tola llista de
recomendaciones depende d'un criteriu**. Camudar el criteriu camuda la llista.
Enseñar a mirar esa decisión con datos, contestu y ética ye'l verdaderu oxetivu
de l'actividá.
