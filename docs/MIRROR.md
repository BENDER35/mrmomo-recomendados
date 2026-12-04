# Espejo automático bidireccional GitHub ↔ GitLab

Este documento explica cómo se ha configurado y verificado el espejo del
repositorio. No contiene ningún token real.

- **GitHub (canónico):** `BENDER35/mrmomo-recomendados`
- **GitLab (espejo):** `BENDER_5000/mrmomo-recomendados`
- **Rama espejada:** `main`
- **Etiquetas:** también se replican.

---

## 1. Diseño

Se usan dos automatizaciones, una en cada plataforma, más un latido periódico
en GitLab:

| Dirección | Disparador | Automatización | Secretos |
| --- | --- | --- | --- |
| GitHub → GitLab | `push` a `main` o etiqueta `v*` | `.github/workflows/mirror.yml` | `GITLAB_TOKEN` en GitHub Actions |
| GitLab → GitHub | `push` a `main` o etiqueta | `.gitlab-ci.yml` | `GITHUB_TOKEN` en variables CI/CD de GitLab |
| Reconciliación bidireccional | **cada 5 min** | `.gitlab-ci.yml` (pipeline schedule `4601807`) | `GITHUB_TOKEN` y `GITLAB_PUSH_TOKEN` |

El *pipeline schedule* de GitLab es el **latido de seguridad**: cada 5 minutos
compara `main` en ambas plataformas. Si GitHub tiene commits que GitLab no
tiene, los recupera por *fast-forward*, actualiza GitLab y vuelve a empujar a
GitHub. Si los dos lados ya coinciden, los empujes son un no-op.

Se retiró el `schedule` de GitHub porque, en la verificación, GitHub no ejecutó
las citas cron en la ventana esperada. El latido de GitLab es verificable y
cubre las dos direcciones por sí solo.

Ambas automatizaciones empujan **el mismo commit** (mismo SHA). Cuando GitLab
recibe un commit que ya existe en GitHub, el empuje de vuelta no cambia la
referencia y no dispara una nueva ejecución. Además, el empuje interno de
recuperación usa `-o ci.skip`. Por eso no se produce un bucle infinito.

```text
  push en GitHub ──► GitHub Actions ──► push a GitLab
       ▲                                      │
       │                                      ▼
       └────────── GitLab CI ◄────────── push en GitLab
```

### Por qué no se usa solo el espejo nativo de GitLab

El espejo nativo de GitLab (pull mirror + push mirror) depende del plan y de la
versión de GitLab. La solución con CI funciona en los planes gratuitos de ambas
plataformas, deja un registro visible en cada ejecución y permite verificar
fácilmente qué commit viajó y cuándo.

---

## 2. Configuración en GitHub

### 2.1 Secreto `GITLAB_TOKEN`

1. En GitLab, crea un **project access token** para
   `BENDER_5000/mrmomo-recomendados` con:
   - rol: **Maintainer**
   - scope: **write_repository**
   - caducidad: la que exija la política del centro (por ejemplo, 1 año)
2. En GitHub, entra en **Settings → Secrets and variables → Actions → New
   repository secret**.
3. Nombre: `GITLAB_TOKEN`.
4. Valor: el token de GitLab.

El workflow usa:

```text
https://oauth2:${GITLAB_TOKEN}@gitlab.com/BENDER_5000/mrmomo-recomendados.git
```

### 2.2 Permisos del workflow

`.github/workflows/mirror.yml` necesita `contents: read`. El token de GitLab se
inyecta solo en el paso de empuje y nunca se escribe en el repositorio.

---

## 3. Configuración en GitLab

### 3.1 Variables `GITHUB_TOKEN` y `GITLAB_PUSH_TOKEN`

`GITHUB_TOKEN`:

1. Crea un token de GitHub con permiso de escritura sobre el repositorio
   (por ejemplo, un *fine-grained token* con `Contents: Read and write`, o un
   token clásico con `repo`).
2. En GitLab, entra en **Settings → CI/CD → Variables → Add variable**.
3. Key: `GITHUB_TOKEN`.
4. Value: el token de GitHub.
5. Marca **Masked**.
6. Deja **Protected** desmarcado si `main` no está protegida o si el runner debe
   poder usarla en esa rama.

`GITLAB_PUSH_TOKEN`:

1. Crea un **project access token** en este mismo proyecto de GitLab con rol
   **Maintainer** y scope **write_repository**.
2. Añádelo como variable `GITLAB_PUSH_TOKEN`, también **Masked** y **Protected**
   desmarcado.
3. Se usa solo para el empuje interno de recuperación cuando GitHub va por
   delante. Ese empuje lleva `-o ci.skip` para no lanzar otra pipeline.

La job usa:

```text
https://BENDER35:${GITHUB_TOKEN}@github.com/BENDER35/mrmomo-recomendados.git
https://oauth2:${GITLAB_PUSH_TOKEN}@gitlab.com/BENDER_5000/mrmomo-recomendados.git
```

### 3.2 Pipeline

`.gitlab-ci.yml` define una única etapa `mirror`. La job:

- se ejecuta en `main`, en etiquetas y cada 5 minutos por *schedule*;
- clona con profundidad completa y trae `main` y las etiquetas de GitHub;
- si GitHub va por delante, hace *fast-forward* y actualiza GitLab con
  `-o ci.skip`;
- si GitLab va por delante, empuja a GitHub;
- si las dos ramas han divergido, falla con un mensaje claro y no fuerza nada;
- empuja `HEAD:refs/heads/main` y las etiquetas.

---

## 4. Verificación realizada

La verificación se hizo con commits reales en ambos sentidos.

### 4.1 GitHub → GitLab

```bash
# En el clon de GitHub
git commit --allow-empty -m "test: mirror github -> gitlab"
git push origin main

# Esperar a que termine el workflow "Mirror to GitLab"
gh run list --workflow=mirror.yml --limit 1

# Comparar SHA
git ls-remote https://github.com/BENDER35/mrmomo-recomendados.git refs/heads/main
glab api projects/BENDER_5000%2Fmrmomo-recomendados/repository/commits/main \
  | python3 -c 'import json,sys; print(json.load(sys.stdin)["id"])'
```

Resultado esperado: los dos SHA coinciden.

### 4.2 GitLab → GitHub

```bash
# En un clon de GitLab
git commit --allow-empty -m "test: mirror gitlab -> github"
git push origin main

# Esperar a que termine la pipeline de GitLab
glab ci list

# Comparar SHA
git ls-remote https://gitlab.com/BENDER_5000/mrmomo-recomendados.git refs/heads/main
gh api repos/BENDER35/mrmomo-recomendados/commits/main --jq .sha
```

Resultado esperado: los dos SHA coinciden.

> **Verificado el 2026-12-04:** este apartado se actualizó con un commit creado
> directamente en GitLab. La pipeline `#3151399312` lo replicó en GitHub y los
> dos `main` quedaron con el mismo SHA. El detalle está en
> [`VERIFICACION.md`](VERIFICACION.md).

### 4.3 Comprobación de bucle

Después de ambos empujes:

1. No debe haber una cadena de ejecuciones nuevas en GitHub ni en GitLab.
2. El SHA de `main` debe ser el mismo en las dos plataformas.
3. Las etiquetas deben existir en ambas.

---

## 5. Diagnóstico y recuperación

### El workflow de GitHub falla con `403` o `401`

- El secreto `GITLAB_TOKEN` no existe, caducó o no tiene `write_repository`.
- Regenera el token y actualiza el secreto.

### La pipeline de GitLab falla con `403` o `401`

- La variable `GITHUB_TOKEN` no existe, caducó o no tiene permiso de escritura.
- Regenera el token y actualiza la variable en GitLab.

### `non-fast-forward` o divergencia

Si alguien hace commits distintos en las dos plataformas antes de que el espejo
se sincronice, los SHA divergen. Solución recomendada:

```bash
git fetch --all
git log --oneline --graph --all
# Decidir qué historia es la buena y empujar una única rama main
git push origin main
```

Evita reescribir historia en `main`. Si necesitas recuperar el espejo:

```bash
# Forzar una sincronización puntual desde el lado canónico
git push gitlab main --force-with-lease
```

Usa `--force-with-lease` solo tras revisar la divergencia.

### El pipeline no se ejecuta

- Comprueba **Settings → CI/CD → General pipelines**.
- Comprueba que hay runners disponibles.
- Comprueba que la rama no está excluida en `.gitlab-ci.yml`.

### Las etiquetas no se replican

- Verifica que el empuje incluye `--tags`.
- Comprueba que la etiqueta se creó después del último commit espejado.

---

## 6. Limitaciones

- El espejo replica `main` y las etiquetas. Las ramas de trabajo no se replican
  automáticamente.
- Las *issues*, *pull requests*, *merge requests*, wikis y releases no forman
  parte del espejo Git. Las releases se publican por separado en cada
  plataforma.
- Los secretos caducan según la política de cada plataforma. Anota la fecha de
  caducidad y renovación.
- El espejo no sustituye una copia de seguridad. Mantén una copia externa si el
  proyecto se usa en producción.
