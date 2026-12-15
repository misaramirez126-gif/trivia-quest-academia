# Changelog

## [2.5.2] - 2026-12-15
### Improved
- Mejorado el espacio y escalado responsivo para imágenes grandes en todos los modos (`.prompt-text img` y `#rg-roads-question` hasta `46vh`), más zoom a pantalla completa al tocar cualquier figura.

## [2.5.1] - 2026-12-15
### Improved
- En el Modo Carrera (Fase 2 de 5 carriles), la pregunta ahora permanece visible justo encima de los 5 caminos para poder consultarla mientras eliges tu carril.

## [2.5.0] - 2026-12-15
### Changed
- **Juego de Carritos en Autopista de 5 Carriles (UNTUPRO)**: ahora las preguntas y sus 5 alternativas (`A`–`E`) aparecen **dentro del juego** bajando por los 5 carriles de la autopista. Conduce o toca el carril correcto, activa **TURBO**, pausa cuando necesites resolver con calma y repite automáticamente las preguntas falladas en el **Pit-Stop**.

## [2.4.0] - 2026-12-07
### Added
- **Nuevo nombre oficial: UNTUPRO**.
- **Modo Carrera Turbo (Juego de Carritos)**: disponible en cada banco y por área. Compite contra un Rival IA en una pista animada con Nitro por racha, velocímetro (`km/h`), efectos de sonido de motor/turbo y **Pit-Stop de Repaso Inteligente** (las preguntas falladas se reinsertan automáticamente unas posiciones después para fijarlas más rápido).

## [2.3.7] - 2026-12-06
### Improved
- **Matemática Preuniversitaria (CAEPU 1–9)**: recortadas las alternativas de las 114 imágenes y pasadas como opciones reales de texto en los botones de la app, permitiendo barajarlas libremente sin confusiones.

## [2.3.6] - 2026-12-06
### Fixed
- Corregido el orden y visualización de alternativas en preguntas con opciones dentro de la imagen (`a)`, `b)`, `c)`, `d)`, `e)`): ya no se barajan ni quedan en blanco, manteniendo la correspondencia exacta `A) -> a)` .. `E) -> e)` con su clave y procedimiento.

## [2.3.5] - 2026-12-06
### Added
- **Procedimientos paso a paso en el 100% de las preguntas**: todas las preguntas de Matemática, RM, Física, Química, Razonamiento Verbal (Analogías, Sinónimos, Antónimos, Tecnolectos, Enunciado Incluido, Lengua) y Cultura General/Ciencias ahora muestran su procedimiento o explicación clara al responder.
- **Series Verbales (152 ejercicios únicos)**: añadidos 4 nuevos bancos (`rv_sv_1` a `rv_sv_4`) en Razonamiento Verbal con procedimiento completo y sin duplicados.

## [2.3.4] - 2026-12-06
### Added
- 5 nuevos bancos de Historia (Semanas 7 a 11: Virreinato, Independencia, Fundación de la República, Civilismo y Oncenio–Belaunde) con 199 preguntas verificadas.
- 4 nuevos bancos de Geografía (Semanas 7, 9, 10 y 11: Climatología, Geografía Política, Geopolítica y Geografía Económica) con 157 preguntas verificadas sin duplicados.

## [2.3.3] - 2026-12-06
### Fixed
- Configurada firma persistente (`release.jks` en GitHub Secrets) para los APK de Android, permitiendo actualizar versiones OTA directamente encima de la app instalada sin necesidad de desinstalar.

## [2.3.2] - 2026-12-06
### Fixed
- Recortadas limpiamente las figuras `RM I-I #31` (cuadrícula inclinada completa sin texto encima), `#35` y `RM I-II #49`.
- Añadido `backdrop-filter: blur(24px)` en `header.app-header` para el tema OLED y scroll automático al inicio al abrir un banco en móvil.

## [2.3.1] - 2026-12-06
### Changed
- Extraídas las 5 alternativas a texto en Biología II, Psicología UNT y cientos de preguntas de RM, Física, Matemática, Química y Enunciado Incluido mediante OCR en español, manteniendo las claves exactas (`data-correct`) del HTML original.
- Recortadas únicamente las figuras geométricas debajo del enunciado en texto, conservando la imagen completa solo cuando las expresiones matemáticas/químicas no pueden representarse limpiamente en texto.

## [2.3.0] - 2026-12-06
### Added
- **Actualización OTA en Web:** Comprobación automática contra `version.json` con aviso modal para recargar la página cuando exista una nueva versión.
- **Actualización OTA en Android:** Puente nativo (`AndroidUpdater`) para detectar nuevos releases de GitHub, descargar el `.apk` con barra de progreso e iniciar la instalación automática.

## [2.2.1] - 2026-12-06
### Changed
- Eliminados todos los `ring-*` y `border-*` restantes en pestañas, tarjetas, opciones e iconos.
- Suavizados los fondos oscuros OLED y botones hacia tonos translúcidos suaves sin colores sólidos agresivos y sin morado.

## [2.2.0] - 2026-12-06
### Added
- Integración completa de los **11 bancos de Escritorio\bancos** (2,572 preguntas únicas nuevas, ~3,900+ preguntas en total sin repeticiones) mediante carga modular bajo demanda (`banks/*.js`):
  - **Razonamiento Verbal:** Enunciado Incluido (I–IV) y Lengua y Literatura (Partes 1–9).
  - **Razonamiento Matemático y Matemática:** RM II-I a IV-III (con enunciado en texto arriba y figuras recortadas abajo) + Matemática CAEPU (Partes 1–9).
  - **Ciencias:** Psicología UNT (I–III) y Banco I, Biología Tumbes (I–II), Química Tumbes (II–IV) y Teórico (1–2), Física (I–II).
  - **Conocimientos Generales:** Historia (Sem 1–6), Geografía y Astronomía (Sem 1–6) y Economía (I–II).

## [2.1.0] - 2026-12-06
### Changed
- Diseño OLED negro puro sin bordes y sin tonos morados, con 3 temas (`OLED`, `Aero Oscuro`, `Aero Claro`) y animaciones completas.

## [2.0.0] - 2026-12-06
### Added
- 172 preguntas de RM (`RM I-I` a `RM I-IV`) con figuras recortadas y procedimientos + iconos vectorizados SVG.
