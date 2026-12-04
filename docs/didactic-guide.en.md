# Didactic guide — Literary recommendations with data

**Project:** Mr. Momo — Recommended books by type
**Tool:** `MrmomoRecomendados` (.NET 10, Windows/Linux)
**Recommended level:** lower/upper secondary, vocational training and adult
education. Adaptable to primary school with teacher support.
**Duration:** 2 to 4 sessions of 50–60 minutes.
**Subjects:** Language and Literature, Mathematics, Technology/Computing, Art,
Ethics and Citizenship.

---

## 1. Fact sheet

| Item | Description |
| --- | --- |
| Data source | Public catalogue at <https://mrmomo.es/catalogo> |
| Output format | CSV (UTF-8 with BOM, compatible with Excel and LibreOffice) |
| Tool | .NET console application, runs on Windows and Linux |
| Requirements | Windows 10/11 x64 or Linux x64. The published build does not require .NET |
| Runtime | Under 10 seconds on a normal connection |
| Personal data | None: no accounts, cookies or tracking |
| Licence | MIT (code). Data belongs to its respective owners |

> **Key idea for students:** a recommendation does not fall from the sky.
> Someone chooses a criterion, applies it to data and obtains a list. This
> project makes that process visible and open to discussion.

---

## 2. Learning objectives

By the end of the activity, students will be able to:

1. Explain what open data is and under which conditions it can be reused.
2. Run a command-line tool on Windows or Linux.
3. Read and filter a CSV file with a spreadsheet.
4. Calculate simple counts, averages and percentages from a real dataset.
5. Design a recommendation criterion and justify it with arguments.
6. Identify bias and limitations in an algorithmic selection.
7. Communicate results through a card, infographic or reading campaign.

---

## 3. Competences

- **Literacy:** read, summarise and argue; write and present recommendations.
- **Mathematical, scientific, technological and engineering competence:** count,
  group, calculate percentages, read tables and charts.
- **Digital competence:** use the terminal, handle files, import CSV, cite
  sources and respect intellectual property.
- **Personal, social and learning to learn:** compare criteria, revise one's own
  work and collaborate.
- **Citizenship:** reflect on algorithms, bias and access to culture.

---

## 4. Materials

- Windows or Linux computer.
- Release ZIP `mrmomo-recomendados-1.0.0.zip`.
- Spreadsheet (Excel, LibreOffice Calc or Google Sheets).
- Projector or interactive whiteboard.
- Printed copy of this guide and the assessment rubric.
- Internet connection for the first run.

---

## 5. Teacher preparation

1. Download the ZIP from the repository's *Releases* page.
2. Extract it to a folder accessible to students.
3. Check that the first run works on the classroom computer.
4. Read `README.en.md` and the “Responsible use and limitations” section.
5. Decide whether students will use Windows or Linux and prepare the executable
   paths.
6. Keep a sample CSV (`docs/ejemplo-recomendados.csv`) ready in case the network
   fails.

> **Tip:** if the school network blocks the download, use the sample CSV and
> explain that it was generated with the same tool. The analysis activity still
> works.

---

## 6. Session sequence

### Session 1 — From catalogue to question

**Goal:** set the context, formulate questions and agree on a criterion.

1. **Warm-up (10 min).** Ask: “How would you choose a book for a 12-year-old?”
   Write the criteria on the board: age, topic, cover, author, page count,
   friends' recommendations, awards…
2. **Exploration (15 min).** Open <https://mrmomo.es/catalogo> and locate
   collections, classifications, years and the number of books.
3. **Data ethics (10 min).** Explain what `robots.txt` is, why the tool makes a
   single request and why the source must be cited.
4. **Hypotheses (15 min).** In groups, write two questions that can be answered
   with the CSV. Examples:
   - Which collection has the most recent books?
   - How many 2026 books are there in each collection?
   - Which subject classification is the most frequent?
5. **Wrap-up (5 min).** Each group writes its question and chosen criterion.

**Session output:** two research questions per group.

---

### Session 2 — Run the tool

**Goal:** obtain the CSV and check that the data is correct.

#### Windows

```bat
cd path\to\mrmomo-recomendados-1.0.0\windows-x64
MrmomoRecomendados.exe --per-type 5 --output recommended.csv
```

You can also double-click `run-windows.bat`.

#### Linux

```bash
cd path/to/mrmomo-recomendados-1.0.0/linux-x64
chmod +x MrmomoRecomendados
./MrmomoRecomendados --per-type 5 --output recommended.csv
```

#### Checks

- The program reports “Libros encontrados: 1.102” (the number may change if the
  website changes).
- `recommended.csv` is created.
- The file opens with 11 columns.
- The `tipo` column contains collections and `Sin colección` (“No collection”).
- Accents display correctly (thanks to the UTF-8 BOM).

**Quick activity:** change `--per-type 5` to `--per-type 10` and compare the
number of rows. What is the relationship between the number of types and the
total?

**Session output:** one CSV per group and a screenshot of the console summary.

---

### Session 3 — Analyse and visualise

**Goal:** turn rows into information and arguments.

Choose tasks according to the level:

1. **Count by type.** Use a pivot table or `COUNTIF` to count books per `tipo`.
2. **Years.** Calculate minimum, maximum and average year. Which type has the
   newest books?
3. **Pages.** Calculate average `paginas` per collection. Are there differences?
4. **Classifications.** Count the most frequent classifications. Do they match
   your expectations?
5. **Chart.** Create a bar chart of the number of books per collection.
6. **Recommendation card.** Choose three books and write for each one:
   - who you would recommend it to;
   - a data-based reason (year, topic, pages);
   - a literary reason (title, cover, author);
   - a caveat or limitation.

**Discussion question:** “If the criterion were ‘best sellers’ instead of
‘newest’, would the list change? Which voices would be left out?”

**Session output:** one chart and three recommendation cards.

---

### Session 4 — Design our own criterion

**Goal:** move from consuming data to designing a fair algorithm.

1. **Criterion lab (20 min).** Each group proposes a rule:
   - “The 5 newest books in each collection.”
   - “The 5 books with the most pages.”
   - “The 5 books about family.”
   - “A mix: 2 recent + 2 classics + 1 wildcard.”
2. **Implementation (15 min).** Run the tool with the available options:

```bash
# By subject classification
MrmomoRecomendados --type-by classification --per-type 5

# By year
MrmomoRecomendados --type-by year --per-type 3

# Alphabetical order
MrmomoRecomendados --sort title

# Every book
MrmomoRecomendados --all
```

3. **Comparison (10 min).** Share the lists. Which books appear in several?
   Which disappear? Why?
4. **Campaign (10 min).** Design a poster or social media post for the school
   library with the final list and a methodological note: “How we chose these
   books”.
5. **Wrap-up (5 min).** Individual reflection: “What have I learned about data
   and recommendations?”

**Final output:** a reading campaign with a list, justification and
methodological note.

---

## 7. Adaptations

### Primary school (upper grades)

- Run the tool yourself and hand out a pre-filtered CSV.
- Work only with `titulo`, `coleccion`, `paginas` and `anio`.
- Replace the chart with stickers or drawings.
- The recommendation card can be oral or drawn.

### Upper secondary and vocational training

- Add a bias analysis: which authors or topics are over-represented?
- Ask for a technical report with screenshots, commands and decisions.
- Propose a code improvement: a new sort criterion, another output format or a
  year filter.

### Adult education

- Connect the activity to cultural consumption, libraries and digital
  competence.
- Discuss open data, privacy and intellectual property.

---

## 8. Assessment

### Rubric (4 levels)

| Criterion | 4 — Excellent | 3 — Adequate | 2 — Basic | 1 — Insufficient |
| --- | --- | --- | --- | --- |
| Technical execution | Runs and explains commands; solves issues | Runs with occasional help | Runs only with instructions | Cannot run |
| Data quality | Checks rows, columns and encoding | Detects most checks | Checks only basics | Does not check |
| Analysis | Uses tables, charts and percentages correctly | Uses tables and one chart | Reads CSV without transforming | Does not interpret |
| Argumentation | Justifies criterion with data and limits | Justifies with data | General justification | No justification |
| Ethics and sources | Cites source, respects robots.txt and reflects on bias | Cites source and follows rules | Mentions source | Omits source |
| Final product | Clear, original and well-founded campaign | Clear campaign | Incomplete product | No product |

### Instruments

- Direct observation during sessions.
- Generated CSV and console summary screenshot.
- Recommendation card.
- Chart or table.
- Final campaign.
- Individual reflection.

---

## 9. Troubleshooting

| Problem | Likely cause | Solution |
| --- | --- | --- |
| “Could not download the catalogue” | Network, proxy or site down | Check connection; use `docs/ejemplo-recomendados.csv` |
| “No books found” | Website structure changed | Run with `--verbose` and open an issue with the HTML |
| CSV shows strange characters | Opened with the wrong encoding | Use UTF-8; the file already includes a BOM |
| Windows blocks the `.exe` | Security filter | Verify the source and SHA-256 checksums; allow execution |
| Linux: “Permission denied” | Missing execute bit | `chmod +x MrmomoRecomendados` |
| “Sin colección” is missing | `--only-collected` was used | Remove that option |
| Number of books changed | Publisher updated the catalogue | Normal; record the run date |

---

## 10. Glossary

- **CSV:** plain text with comma-separated values; one row per record.
- **UTF-8 with BOM:** encoding that helps Excel recognise accents and ñ.
- **Catalogue:** the set of books the publisher shows on its website.
- **Collection:** editorial line with its own voice and audience (Abrazos,
  Adamantium…).
- **Classification:** subject category (stories, fantasy, family…).
- **Algorithm:** ordered set of steps to solve a problem.
- **Bias:** tendency of a criterion to favour some cases and leave others out.
- **Open data:** data that is accessible and reusable under attribution terms.
- **`robots.txt`:** file that tells crawlers which paths they may visit.
- **SHA-256:** digital fingerprint of a file, used to check it has not changed.

---

## 11. Links

- Repository: <https://github.com/BENDER35/mrmomo-recomendados>
- Mirror: <https://gitlab.com/BENDER_5000/mrmomo-recomendados>
- Catalogue: <https://mrmomo.es/catalogo>
- Technical documentation: [`README.en.md`](../README.en.md)
- Sample CSV: [`ejemplo-recomendados.csv`](ejemplo-recomendados.csv)

---

## 12. Final note for teachers

This project does not aim to replace the judgement of a librarian or a teacher.
It aims to make a simple but powerful idea visible: **every recommendation list
depends on a criterion**. Change the criterion and the list changes. Teaching
students to examine that decision with data, context and ethics is the real goal
of the activity.
