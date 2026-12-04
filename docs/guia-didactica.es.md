# Guía didáctica — Recomendaciones literarias con datos

**Proyecto:** Mr. Momo — Recomendados por tipo de libro
**Herramienta:** `MrmomoRecomendados` (.NET 10, Windows/Linux)
**Nivel recomendado:** ESO, Bachillerato, Formación Profesional y educación de
personas adultas. Adaptable a Primaria con apoyo del profesorado.
**Duración:** 2 a 4 sesiones de 50–60 minutos.
**Áreas:** Lengua y Literatura, Matemáticas, Tecnología/Informática, Educación
Plástica y Visual, Ética y Valores.

---

## 1. Ficha técnica

| Elemento | Descripción |
| --- | --- |
| Fuente de datos | Catálogo público de <https://mrmomo.es/catalogo> |
| Formato de salida | CSV (UTF-8 con BOM, compatible con Excel y LibreOffice) |
| Herramienta | Aplicación de consola .NET, ejecutable en Windows y Linux |
| Requisitos | Windows 10/11 x64 o Linux x64. La versión publicada no necesita .NET |
| Tiempo de ejecución | Menos de 10 segundos con una conexión normal |
| Datos personales | Ninguno: no hay cuentas, cookies ni seguimiento |
| Licencia | MIT (código). Los datos pertenecen a sus titulares |

> **Idea clave para el alumnado:** una recomendación no cae del cielo. Alguien
> decide un criterio, lo aplica a unos datos y obtiene una lista. Este proyecto
> hace visible ese proceso y permite discutirlo.

---

## 2. Objetivos didácticos

Al terminar la actividad, el alumnado será capaz de:

1. Identificar qué es un dato abierto y qué condiciones tiene su reutilización.
2. Ejecutar una herramienta de línea de comandos en Windows o Linux.
3. Interpretar y filtrar un archivo CSV con una hoja de cálculo.
4. Calcular recuentos, medias y porcentajes sencillos sobre un conjunto real.
5. Diseñar un criterio de recomendación y justificarlo con argumentos.
6. Detectar sesgos y límites en una selección algorítmica.
7. Comunicar los resultados con una ficha, una infografía o una campaña de
   lectura.

---

## 3. Competencias

- **Competencia en comunicación lingüística:** leer, resumir y argumentar;
  elaborar recomendaciones escritas y orales.
- **Competencia matemática y en ciencia, tecnología e ingeniería:** contar,
  agrupar, calcular porcentajes, leer tablas y gráficos.
- **Competencia digital:** usar la terminal, manejar archivos, importar CSV,
  citar fuentes y respetar la propiedad intelectual.
- **Competencia personal, social y de aprender a aprender:** comparar criterios,
  revisar el propio trabajo y trabajar en equipo.
- **Competencia ciudadana:** reflexionar sobre algoritmos, sesgos y acceso a la
  cultura.

---

## 4. Materiales

- Ordenador con Windows o Linux.
- ZIP de la release `mrmomo-recomendados-1.0.1.zip`.
- Hoja de cálculo (Excel, LibreOffice Calc o Google Sheets).
- Proyector o pizarra digital.
- Copia impresa de esta guía y de la rúbrica de evaluación.
- Conexión a Internet para la primera ejecución.

---

## 5. Preparación del docente

1. Descarga el ZIP desde la página de *Releases* del repositorio.
2. Descomprímelo en una carpeta accesible para el alumnado.
3. Comprueba que la primera ejecución funciona en el equipo del aula.
4. Lee el `README.md` y el apartado «Uso responsable y límites».
5. Decide si el alumnado usará Windows o Linux y prepara la ruta de los
   ejecutables.
6. Ten preparado un CSV de ejemplo (`docs/ejemplo-recomendados.csv`) por si falla
   la conexión.

> **Consejo:** si la red del centro bloquea la descarga, usa el CSV de ejemplo y
> explica que se generó con la misma herramienta. La actividad de análisis se
> puede hacer igual.

---

## 6. Secuencia de sesiones

### Sesión 1 — Del catálogo a la pregunta

**Objetivo:** contextualizar, formular preguntas y acordar el criterio.

1. **Activación (10 min).** Pregunta al grupo: «¿Cómo elegirías un libro para
   alguien de 12 años?». Anota los criterios en la pizarra: edad, tema, portada,
   autoría, número de páginas, recomendaciones de amigos, premios…
2. **Exploración (15 min).** Abre <https://mrmomo.es/catalogo> y localiza:
   colecciones, clasificaciones, años, número de libros.
3. **Ética de los datos (10 min).** Explica qué es `robots.txt`, qué significa
   hacer una sola petición y por qué hay que citar la fuente.
4. **Formulación de hipótesis (15 min).** En grupos, escribid dos preguntas que
   se puedan responder con el CSV. Ejemplos:
   - ¿Qué colección tiene más libros recientes?
   - ¿Cuántos libros de 2026 hay en cada colección?
   - ¿Qué clasificación temática es la más frecuente?
5. **Cierre (5 min).** Cada grupo escribe su pregunta y el criterio que usará.

**Producto de la sesión:** dos preguntas de investigación por grupo.

---

### Sesión 2 — Ejecutar la herramienta

**Objetivo:** obtener el CSV y comprobar que los datos son correctos.

#### Windows

```bat
cd ruta\a\mrmomo-recomendados-1.0.1\windows-x64
MrmomoRecomendados.exe --per-type 5 --output recomendados.csv
```

También se puede hacer doble clic en `run-windows.bat`.

#### Linux

```bash
cd ruta/a/mrmomo-recomendados-1.0.1/linux-x64
chmod +x MrmomoRecomendados
./MrmomoRecomendados --per-type 5 --output recomendados.csv
```

#### Comprobaciones

- El programa muestra «Libros encontrados: 1.102» (el número puede variar si la
  web cambia).
- Se crea `recomendados.csv`.
- El archivo se abre en la hoja de cálculo con 11 columnas.
- La columna `tipo` contiene las colecciones y `Sin colección`.
- Los acentos se ven correctamente (gracias al BOM UTF-8).

**Actividad rápida:** cambia `--per-type 5` por `--per-type 10` y compara el
número de filas. ¿Qué relación hay entre el número de tipos y el total?

**Producto de la sesión:** un CSV por grupo y una captura del resumen de
consola.

---

### Sesión 3 — Analizar y visualizar

**Objetivo:** convertir filas en información y en argumentos.

Propón esta batería de tareas, adaptando el nivel:

1. **Recuento por tipo.** Usa una tabla dinámica o `CONTAR.SI` para contar
   cuántos libros hay por `tipo`.
2. **Años.** Calcula el año mínimo, máximo y la media. ¿Qué tipo tiene los libros
   más recientes?
3. **Páginas.** Calcula la media de `paginas` por colección. ¿Hay diferencias?
4. **Clasificaciones.** Cuenta las clasificaciones más frecuentes. ¿Coinciden con
   lo que esperabas?
5. **Gráfico.** Haz un gráfico de barras con el número de libros por colección.
6. **Ficha de recomendación.** Elige tres libros y escribe para cada uno:
   - a quién se lo recomendarías;
   - una razón basada en los datos (año, tema, páginas);
   - una razón literaria (título, portada, autoría);
   - una advertencia o límite.

**Pregunta de debate:** «Si el criterio fuera “los más vendidos” en lugar de “los
más recientes”, ¿cambiaría la lista? ¿Qué voces quedarían fuera?».

**Producto de la sesión:** un gráfico y tres fichas de recomendación.

---

### Sesión 4 — Diseñar nuestro propio criterio

**Objetivo:** pasar de consumir datos a diseñar un algoritmo justo.

1. **Laboratorio de criterios (20 min).** Cada grupo propone una regla:
   - «Los 5 más recientes de cada colección».
   - «Los 5 con más páginas».
   - «Los 5 de temática de familia».
   - «Mezcla: 2 recientes + 2 clásicos + 1 sorpresa».
2. **Implementación (15 min).** Ejecuta la herramienta con las opciones
   disponibles:

```bash
# Por clasificación temática
MrmomoRecomendados --type-by classification --per-type 5

# Por año
MrmomoRecomendados --type-by year --per-type 3

# Orden alfabético
MrmomoRecomendados --sort title

# Todos los libros
MrmomoRecomendados --all
```

3. **Comparación (10 min).** Poned en común las listas. ¿Qué libros aparecen en
   varias? ¿Cuáles desaparecen? ¿Por qué?
4. **Campaña (10 min).** Diseñad un cartel o una publicación para la biblioteca
   del centro con la lista final y una nota metodológica: «Cómo hemos elegido
   estos libros».
5. **Cierre (5 min).** Reflexión individual: «¿Qué he aprendido sobre los datos y
   sobre las recomendaciones?».

**Producto final:** campaña de lectura con lista, justificación y nota
metodológica.

---

## 7. Adaptaciones

### Primaria (último ciclo)

- Ejecuta tú la herramienta y entrega el CSV ya filtrado.
- Trabaja solo las columnas `titulo`, `coleccion`, `paginas` y `anio`.
- Sustituye el gráfico por pegatinas o dibujos.
- La ficha de recomendación puede ser oral o con un dibujo.

### Bachillerato y FP

- Añade un análisis de sesgos: ¿qué autorías o temáticas están sobrerrepresentadas?
- Pide una memoria técnica con capturas, comandos y decisiones.
- Propón una mejora del código: nuevo criterio de orden, otro formato de salida
  o una opción para filtrar por año.

### Educación de personas adultas

- Relaciona la actividad con consumo cultural, bibliotecas y competencia digital.
- Debate sobre datos abiertos, privacidad y propiedad intelectual.

---

## 8. Evaluación

### Rúbrica (4 niveles)

| Criterio | 4 — Excelente | 3 — Adecuado | 2 — Básico | 1 — Insuficiente |
| --- | --- | --- | --- | --- |
| Ejecución técnica | Ejecuta y explica los comandos; resuelve incidencias | Ejecuta con ayuda puntual | Ejecuta solo con instrucciones | No consigue ejecutar |
| Calidad de los datos | Verifica filas, columnas y codificación | Detecta la mayoría de comprobaciones | Comprueba solo lo básico | No verifica |
| Análisis | Usa tablas, gráficos y porcentajes correctamente | Usa tablas y un gráfico | Lee el CSV sin transformarlo | No interpreta |
| Argumentación | Justifica el criterio con datos y límites | Justifica con datos | Justifica de forma general | No justifica |
| Ética y fuentes | Cita la fuente, respeta robots.txt y reflexiona sobre sesgos | Cita la fuente y respeta las normas | Menciona la fuente | Omite la fuente |
| Producto final | Campaña clara, original y bien fundamentada | Campaña clara | Producto incompleto | Sin producto |

### Instrumentos

- Observación directa durante las sesiones.
- CSV generado y captura del resumen.
- Ficha de recomendación.
- Gráfico o tabla.
- Campaña final.
- Reflexión individual.

---

## 9. Solución de problemas

| Problema | Causa probable | Solución |
| --- | --- | --- |
| «No se pudo descargar el catálogo» | Red, proxy o web caída | Comprueba la conexión; usa `docs/ejemplo-recomendados.csv` |
| «No se ha encontrado ningún libro» | La web cambió de estructura | Ejecuta con `--verbose` y abre una incidencia con el HTML |
| El CSV se ve con caracteres raros | Se abrió con una codificación incorrecta | Usa UTF-8; el archivo ya lleva BOM |
| Windows bloquea el `.exe` | Filtro de seguridad | Verifica la fuente y las sumas SHA-256; permite la ejecución |
| Linux: «Permiso denegado» | Falta el bit de ejecución | `chmod +x MrmomoRecomendados` |
| No aparece «Sin colección» | Se usó `--only-collected` | Quita esa opción |
| El número de libros cambió | La editorial actualizó el catálogo | Es normal; anota la fecha de ejecución |

---

## 10. Glosario

- **CSV:** texto plano con valores separados por comas; una fila por registro.
- **UTF-8 con BOM:** codificación que permite a Excel reconocer acentos y eñes.
- **Catálogo:** conjunto de libros que la editorial muestra en su web.
- **Colección:** línea editorial con voz y público propios (Abrazos, Adamantium…).
- **Clasificación:** categoría temática del libro (cuentos, fantasía, familia…).
- **Algoritmo:** conjunto ordenado de pasos para resolver un problema.
- **Sesgo:** tendencia de un criterio a favorecer unos casos y dejar fuera otros.
- **Dato abierto:** dato accesible y reutilizable con condiciones de atribución.
- **`robots.txt`:** archivo que indica a los robots qué rutas pueden rastrear.
- **SHA-256:** huella digital de un archivo; sirve para comprobar que no cambió.

---

## 11. Enlaces

- Repositorio: <https://github.com/BENDER35/mrmomo-recomendados>
- Espejo: <https://gitlab.com/BENDER_5000/mrmomo-recomendados>
- Catálogo: <https://mrmomo.es/catalogo>
- Documentación técnica: [`README.md`](../README.md)
- CSV de ejemplo: [`ejemplo-recomendados.csv`](ejemplo-recomendados.csv)

---

## 12. Nota final para el profesorado

Este proyecto no pretende sustituir el criterio de un bibliotecario o de un
docente. Pretende hacer visible una idea sencilla y poderosa: **toda lista de
recomendaciones depende de un criterio**. Cambiar el criterio cambia la lista.
Enseñar a mirar esa decisión con datos, contexto y ética es el verdadero
objetivo de la actividad.
