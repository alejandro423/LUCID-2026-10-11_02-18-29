# LUCID — Biblia narrativa (v1)

> Documento de trabajo. Define la historia, el tono y la estructura antes de elegir cómo se muestra en pantalla.

## 1. Premisa

Sos una persona con depresión que está en coma. El sueño es un refugio que tu mente construyó para no despertar. Cada capítulo es una capa de ese refugio. El objetivo no es "ganar": es decidir si volver.

El mundo real existe: una habitación de hospital, un monitor, una voz que te habla. Se muestra en el prólogo, en interludios cortos y en el epílogo. Eso le da continuidad a todo y explica la coma sin exponerla de golpe.

## 2. Tema y tono

- **Tema:** la diferencia entre sobrevivir y vivir; la rutina como anestesia; la memoria como refugio y como trampa.
- **Tono:** íntimo, quieto, melancólico. Sin golpes bajos ni dramatismo gratuito.
- **Regla:** no se muestra el intento ni se romantiza la depresión. La causa de la coma queda fuera de campo.
- **Esperanza:** despertar no es curarse. Es un comienzo. Los dos finales son válidos; ninguno castiga al jugador.

### Aviso de contenido

Este juego trata sobre depresión, aislamiento y la dificultad de despertar. No muestra autolesiones. Si necesitás ayuda, hablá con alguien de confianza.

## 3. El personaje

- Sin nombre ni rostro definido: el jugador es el personaje.
- Voz en primera persona, presente, frases cortas.
- No es un héroe: es alguien cansado que aprendió a funcionar en piloto automático.
- La "voz" del hospital es una persona querida (madre, amiga, pareja). No se revela del todo; se intuye por lo que dice.

## 4. Estructura

| Parte | Escena | Función narrativa |
|---|---|---|
| Prólogo | `Prologo` (a crear) | Establece la coma y el hospital. |
| 01 | `SampleScene` | Falso despertar. El sueño se presenta como real. |
| 02 | `Nostalgia` | La memoria como refugio. La tentación de quedarse. |
| 03 | `Mecanismos` | La rutina y la defensa. Apagar la máquina. |
| 04 | `Nivel 5` | El Ojo. La decisión final. |
| Epílogo | `Epilogo` (a crear) | La consecuencia de la elección. |

## 5. Capítulos

### Prólogo — "Antes de abrir los ojos"

- Negro. Un monitor. Una voz que dice el nombre del personaje.
- El jugador abre los ojos: todo borroso, una luz blanca, una mano. Vuelve a cerrarlos.
- 60-90 segundos, saltable.
- **Función:** que el jugador sepa que está en coma antes de entrar al sueño.

### 01 — Despertar

- **Mecánica:** movimiento, salto y dash.
- **Visual:** blanco hueso, negro, cian de monitor. Círculo.
- **Beat:** el personaje cree que despertó. El escenario parece su cuarto, pero se repite. La salida devuelve al inicio.
- **Voz:** "Todavía no."
- **Intro:** "Pensé que había despertado. La luz era blanca, el cuarto era el mío, todo estaba en su lugar. Pero el silencio tenía algo raro."
- **Outro:** "El pasillo volvió al mismo lugar. La puerta de salida era otra puerta cerrada. No estaba despierto."

### 02 — Nostalgia

- **Mecánica:** plataformas que se desvanecen; el ojo que observa.
- **Visual:** azul lavanda, formas blandas. Ojo.
- **Beat:** la memoria solo existe mientras el personaje se mueve. Si se queda quieto, se borra. La tentación de quedarse en un recuerdo.
- **Intro:** "Acá todo tiene el color de lo que ya pasó. Si me quedo quieto, las cosas se borran. Si me muevo, vuelven."
- **Outro:** "La memoria no es una casa. Es una ventana que se empaña apenas dejás de mirarla."

### 03 — Mecanismos

- **Mecánica:** botones, engranajes, plataformas móviles.
- **Visual:** óxido, acero, ámbar. Engranaje.
- **Beat:** la máquina hace ruido para tapar el silencio. El personaje apaga tres mecanismos: negación, anestesia y aislamiento. El silencio que queda incomoda.
- **Intro:** "La máquina hace ruido para que no escuche el silencio. Si apago los engranajes, tengo que quedarme con lo que hay abajo."
- **Outro:** "Todo quedó quieto. No dolió. Solo se sintió vacío."

### 04 — El Ojo

- **Mecánica:** combinación de todo.
- **Visual:** rojo profundo, violeta, negro. Puerta / ojo.
- **Beat:** el ojo es la parte que quiere que el personaje siga dormido. No es un monstruo: es una parte de él. La confrontación no es una pelea, es una decisión.
- **Intro:** "El ojo no parpadea. No me juzga. Solo espera. Siempre supe que al final iba a tener que mirarlo de frente."
- **Outro:** "El sueño se abrió en dos. De un lado, la cama. Del otro, la nada que conocía. Por primera vez, elegí."

### Epílogo — "Después"

- **Despertar:** la habitación del hospital, el monitor, una mano. El jugador aprieta una tecla para apretar esa mano. Texto: "Abrir los ojos no es curarse. Pero es un comienzo."
- **Quedarse:** el sueño se repite, más limpio y más vacío. Queda una luz pequeña. Texto: "A veces todavía te escucho."
- Créditos.

## 6. Finales

| Final | Condición | Tono |
|---|---|---|
| **Despertar** | Elegir la puerta de la luz. | Esperanza contenida. No es una cura. |
| **Quedarse** | Elegir la puerta del sueño. | Tristeza serena. No es un castigo. |

No hay final "correcto". El juego no le dice al jugador qué hacer con su vida.

## 7. Cómo mostrar la historia (decisión pendiente)

### Opción A — Monólogo interior + tarjetas entre capítulos

- Texto en primera persona, sin voz actuada.
- Barato, íntimo y coherente con la coma.
- **Recomendado para el MVP.**

### Opción B — Interludios jugables en el hospital

- Entre capítulos, 10-20 segundos en el mundo real: monitor, manos, una voz.
- El jugador aprieta una tecla para "volver a hundirse".
- Más trabajo, pero da continuidad y contraste.

### Opción C — Diálogo con la voz / el Ojo

- La voz del hospital o el Ojo como personajes con líneas.
- Más drama y conflicto; más escritura y UI.
- Riesgo: convertirse en un cliché si el Ojo explica demasiado.

### Opción D — Objetos de memoria

- Fotos, canciones o notas opcionales en los niveles.
- Recompensan la exploración y agregan líneas al final.
- Se puede combinar con A o B.

**Recomendación:** A + D para el MVP, con dos interludios cortos de B (prólogo y epílogo). C se puede sumar más adelante si se quiere un conflicto más explícito.

## 8. Reglas de escritura

- Frases cortas. Una idea por línea.
- No explicar el trauma: mostrarlo en el escenario, en el ritmo, en lo que falta.
- El personaje no se autocompadece; observa.
- La voz del hospital no da discursos; dice cosas pequeñas y concretas.
- El Ojo no amenaza; espera.
- No usar la depresión como "estética". Cada capítulo tiene una función psicológica clara.

## 9. Mapa técnico

- Configuración: `Assets/Resources/Config/GameConfig.asset`.
- Capítulos: `Assets/Config/Chapters/*.asset`.
- Tema: `Assets/Config/Theme.asset`.
- Edición: `LUCID > Panel de control`.
- Validación: `LUCID > 3. Validar configuración`.
- Build: `LUCID > 4. Limpiar Build Settings`.

## 10. Preguntas abiertas

- ¿La voz del hospital es una madre, una amiga o una pareja?
- ¿El personaje tiene nombre? (Recomendación: no; el jugador lo completa.)
- ¿El final "Quedarse" es definitivo o ambiguo?
- ¿Los recuerdos son collectibles o líneas fijas?
- ¿El prólogo es jugable o solo texto?

## 11. Actualización v2 — 6 capítulos

La versión actual del juego tiene seis capítulos. El orden es:

1. **Despertar** — falso despertar.
2. **Pulso** — el cuerpo insiste.
3. **Nostalgia** — la memoria como refugio.
4. **Insomnio** — la noche que no termina.
5. **Mecanismos** — la rutina como defensa.
6. **El Ojo** — la decisión final.

Las secciones 5 del documento describen el arco original de cuatro capítulos. Los dos capítulos nuevos son:

### 02 — Pulso

- **Mecánica:** el nivel base de Despertar, con una paleta roja y un corazón/anel que late en el fondo.
- **Visual:** rojo profundo, hueso, un anillo pulsante.
- **Beat:** el cuerpo sigue vivo aunque la mente quiera quedarse. El latido es a la vez amenaza y prueba de que hay algo que rescatar.
- **Intro:** "El corazón vuelve a latir. No sé si es un buen síntoma o solo el cuerpo resistiéndose a parar."
- **Outro:** "El pulso se calmó. Por un momento, el silencio dejó de dar miedo."

### 04 — Insomnio

- **Mecánica:** el nivel base de Nostalgia, con una paleta azul profunda y ojos estáticos en el fondo.
- **Visual:** índigo, verde pálido, ojos que observan sin moverse.
- **Beat:** la parálisis del sueño como metáfora de no poder reaccionar. Los ojos no son monstruos: son la conciencia de que algo está mal.
- **Intro:** "La noche no termina. Hay ojos en las paredes, pero no se mueven. Creo que soy yo el que no puede moverse."
- **Outro:** "Amanece, aunque no haya sol. Algo en mí se rinde."

Los dos capítulos usan los mismos sistemas que el resto: checkpoint, vidas, HUD, pausa, transición y panel de historia. La diferencia es la paleta, el tinte, la decoración procedural y el beat narrativo.
