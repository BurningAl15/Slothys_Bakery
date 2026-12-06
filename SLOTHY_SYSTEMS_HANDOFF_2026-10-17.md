## 2026-12-05 (tarde) — Builds locales macOS de Slothy

- **Café:** `scripts/unity-build.sh slothys-cafe macos --output Builds/Cli/macOS-Review-20261205/SlothysCafe` terminó OK; versión 1.0.44, arm64, 238 MB, 0 errores / 8 warnings. Unity Xcode universal project generado; `xcodebuild archive` OK, pero `xcodebuild -exportArchive` falló por `Cloud signing permission error`, falta de `Mac Installer Distribution` y profile para `com.FatCatGameStudio.SlothysCafe`. No hubo upload.
- **Bakery:** build local OK; 1.0.24, arm64, 155 MB, 0 errores / 31 warnings.
- **Pizza Master:** build local OK; 1.0.37, arm64, 160 MB, 0 errores / 24 warnings.
- Apps para revisión local: `SlothysCafe/Builds/Cli/macOS-Review-20261205/SlothysCafe.app`, `SlothysBakery/Builds/Cli/macOS-Review-20261205/SlothysBakery.app`, `SlothysPizzaMaster/Builds/Cli/macOS-Review-20261205/PizzaMaster.app`. No son binarios de Mac App Store ni universal; no se subieron.
- **Estado de destinos:** Android Internal y TestFlight son los únicos uploads aceptados hoy (Café 1.0.44/49 y 1.0.44/18; Bakery 1.0.24/28 y 1.0.24/18; Pizza 1.0.37/38 y 1.0.37/29). WebGL local, sin publicación itch; macOS local, sin upload a Mac App Store. Procesamiento/testers y QA físico de móvil no verificados.
- Logs Unity: `logs/unity-build/slothys-{cafe,bakery,pizza-master}-macos-app-20261205-*.log`; archive/export Café: `logs/store-upload/slothys-cafe-macos-testflight-20261205-153457.log`.
- **Siguiente:** solicitar/crear en Xcode la firma de Mac App Store (certificado Mac Installer Distribution, perfil y autorización de firma automática); luego reintentar exportación para los tres. Antes, revisar las tres apps localmente, incluida la ubicación/contraste del botón Salir.

## 2026-12-05 (continuación) — Smoke WebGL y release (Codex)

Bakery Android 1.0.24 (28) carga aceptada por Google Play Internal; iOS 1.0.24 (18) aceptada por App Store Connect/TestFlight. Logs en `logs/store-upload/slothys-bakery-*-20261205-131*.log`. No verificados procesamiento/testers ni QA físico. WebGL nuevo: sonda headless 60 s registrada sin excepciones ni Addressables síncronos; smoke visual de navegador confirmó la carga del selector de idioma. No se completó interacción por limitación de control del canvas. Capturas macOS/web EN/ES (10 por set; 2880×1800 y 1920×1080) están en `store-listings/2026-12-05`; no hay carga confirmada. Sin itch ni Mac App Store.

## 2026-12-05 13:48 — Builds y verificación multiplataforma (Codex)

Bakery — Android 1.0.24 (28): carga aceptada por Google Play Internal; iOS 1.0.24 (18): carga aceptada por App Store Connect/TestFlight. Logs en logs/store-upload/slothys-bakery-*-20261205-131*.log. Procesamiento/testers y QA físico aún sin verificar. WebGL nuevo: headless 60 s, cero errores Addressables síncronos y cero excepciones según registro de Claude; smoke visual interactivo de esta sesión no se completó porque los servidores locales 8768/8769 no aceptaron conexión del navegador interno. Capturas macOS localizadas (10 EN + 10 ES, 2880×1800) y web (10 por idioma, 1920×1080) siguen en store-listings/2026-12-05. Carga de capturas no verificada. Ninguna publicación itch ni Mac App Store.

## 2026-12-05 — WebGL: textos precargados y splash que espera a Localization (Claude)

2026-12-05T09:49:16-05:00 — Claude, arreglo WebGL (sin build): el error «WebGLPlayer does not support synchronous Addressable loading» se reprodujo en el build WebGL de Café 1.0.42 con Chrome headless (scripts/webgl-console-probe.mjs), al cargar el inicio. Causa: lecturas síncronas de Localization (SelectedLocale, GetLocalizedString, GetTable y un WaitForCompletion explícito en Café) antes de que las tablas estuvieran cargadas; también explica el español parcial (devolvían el texto de respaldo). Arreglo: todas las tablas de texto se precargan (LocalizationPreloadSetup; etiqueta Preload en los grupos de Addressables) y la splash de Café y Bakery espera LocalizationSettings.InitializationOperation (tope 15 s) antes de la primera escena. Pizza ya esperaba.Bakery: suite EditMode 42 total, 41 aprobadas, 0 fallidas, 1 omitida; 0 'error CS'.

Siguiente: Codex regenera el WebGL y verifica con `node scripts/webgl-console-probe.mjs` (en la raíz del workspace) que no aparece el error y que el juego queda en español al elegirlo.

## 2026-12-05 — Builds de prueba y WebGL (Codex)

EditMode 41 aprobadas, 0 fallidas, 1 omitida. Android 1.0.23 (27) aceptado por Google Play Internal; iOS 1.0.23 (17) aceptado por App Store Connect para TestFlight. Procesamiento, disponibilidad y QA en dispositivo no verificados. WebGL 1.0.23 generado: reproduce error Addressables WaitForCompletion; sin subir a itch. Bump commit dd79a29 con push.

Sin publicación a producción. Capturas de macOS/Web preparadas localmente; falta carga de fichas. FastTask cloud no verificado.

## 2026-12-05 — Actualización multiplataforma (Claude)

FastTask `684155e7-7ede-4802-b83e-76cef01754c4` → `testing`.

Pedido del propietario 2026-12-05 para la actualización Android/iOS/macOS/WebGL. (1) Recomendados por plataforma: com.fatcat.mobile 0.5.0 agrega StorePlatform Mac/Pc/Web; Mac y PC muestran el enlace de escritorio del registro o la versión web (itch.io), WebGL la web, nunca Google Play fuera de Android; catálogo local con enlaces itch.io. (2) Ajustes > Pantalla: Calidad (Ahorro 30 fps / Normal 60 / Fluida = refresco) en todas, Resolución (75 %/100 %) en móvil, Modo (pantalla completa/ventana) en escritorio; FatcatDisplay en com.fatcat.mobile; FatcatImmersive ya no fuerza pantalla completa en escritorio. (3) Botón de salir (trabajo previo de Codex para macOS, sin commitear, se incluyó): ahora macOS/Windows/Linux y Android, no en WebGL ni iOS (Apple no permite que la app se cierre sola); en Android se aparta del notch. Validación: suite EditMode 42 total, 41 aprobadas, 0 fallidas, 1 omitida, 0 'error CS'; DisplaySettingsPlayTests aprobada; capturas revisadas. Pendiente: build, capturas de ficha macOS/WebGL y QA en dispositivo.

## 2026-12-04 — Centrado del botón de salida

Se centró el texto del botón en el inicio; en Pizza se aumentó el contraste de la X. Builder y build local de desarrollo terminaron sin errores; falta revisión visual de esta nueva versión. El propietario confirmó que la versión anterior del botón funcionaba. Ver docs/AI_HANDOFF.md para rutas y estado.

## 2026-12-04 — Salida visible en el inicio

Por corrección del propietario, el botón de salida macOS se movió desde Ajustes a la esquina superior izquierda del inicio. Builder y build local de desarrollo sin errores; la prueba visual y de clic sigue pendiente. Ver docs/AI_HANDOFF.md para rutas y riesgos.

## 2026-12-04 — Salida macOS (en prueba)

Botón localizado añadido al constructor de Ajustes, solo activo en macOS. Build desarrollo /tmp/SlothysBakery-MacQuit.app 1.0.22: éxito, 0 errores, 86 avisos. EditMode 40 aprobadas, 0 fallidas, 1 omitida. Unity 6000.6.0f1 compiló y ejecutó el builder sin errores CS. Falta verificar mediante clic real, revisar diffs extensos del prefab y escena y capturas 16:9/20:9. No se subió a tiendas. Unity volvió a alterar Addressables automáticamente; preservar los cambios previos y revisar antes de cualquier recuperación.

## 2026-12-04 — WebGL / itch.io y feedback

El build WebGL previo llega al selector de idioma; faltan ratón, guardado y funciones móviles. Café y Bakery registran excepción de Addressables síncrono; Bakery muestra promoción ajena a Slothy. Ninguna subida itch verificada. El feedback compacto requiere validación visual en 16:9 y 20:9. Las apps macOS existentes son arm64. Ver docs/AI_HANDOFF.md.

## 2026-12-02 — MG3: solo fracciones mayores que 0 (Claude)

FastTask `00682661-0cb2-4278-872e-67ef0f2198a3` → `testing`.

- **Decisión del propietario:** en MG3 solo cuentan fracciones mayores que 0, porque hablamos de objetos que existen (puede haber 0, pero no negativos). Una respuesta con 0 o negativa se rechaza con su propio mensaje y **no cuenta como error**.
- **Código:**
  - `Minigame3_B.Evaluate` devuelve `Invalid`, `NotPositive`, `Wrong` o `Right`; `RejectNotPositive` muestra el mensaje, vacía el campo y no llama a `RecordAnswer`.
  - `BakeryFeedbackHooks.ShowMessageStamp` muestra un sello con texto propio.
- **Texto `feedback.positive_only`** en 6 idiomas:
  - ES/EN en `BakeryFeedbackBuilder.Texts`; FR/IT/DE/PT en `BakerySixLanguageInstaller`.
  - Se escribió con `BakeryFeedbackBuilder.AddTextsCi`, que solo agrega claves que faltan. Una primera versión reescribía `feedback.right` y `feedback.try_again` con los valores de este builder (distintos de los de `BakeryMinigameTextLocalizer`); se restauraron las tablas desde `HEAD` y se corrigió el método. El diff final de tablas son solo inserciones.
- **Validación:** suite EditMode completa con 41 pruebas: 40 aprobadas, 0 fallidas, 1 omitida (`StoreCapture`). 0 `error CS`. Prueba nueva: `Mg3_OnlyFractionsGreaterThanZeroCount`.
- **Pendiente:** ver el mensaje en dispositivo (en batch el sello no se dibuja) y comprobar que cabe en la burbuja en ES, FR y DE a 16:9 y 20:9. Sin build.

## 2026-12-02 — Caracterización Sakurai fase 2: validación (Claude)

FastTask `5a07d42c-7ec8-4cd3-bd74-426753f34886` → `done`.

- **Licencias:** Unity 6000.6.0f1 en batch conectó con LicensingClient fuera del sandbox. No se tocaron licencias ni credenciales.
- **Revisión de la extracción:** `MatchesQuestion` en `Minigame3_B.cs` es idéntica a la expresión original de `Option`.
- **Comando:** `Unity -batchmode -projectPath SlothysBakery -runTests -testPlatform EditMode`.
- **Corrida 1:**
  - 30 en total: 28 aprobadas, 1 fallida, 1 omitida. 0 `error CS`.
  - El fallo era de la prueba. La tabla de MG3 suponía que «igual», «mayor» y «menor» se excluyen, pero hoy `33/99` contra el objetivo autorado `0.333333333333333` es a la vez «igual» (tolerancia 1e-4) y «mayor» (el dato guardado es apenas menor que 1/3).
  - Se ajustó la tabla para fijar ese comportamiento real. Ninguna ronda autorada pide «mayor que 1/3», así que el jugador no lo ve hoy. El juego no se tocó.
- **Corrida 2:** 30 en total: 29 aprobadas, 0 fallidas, 1 omitida (`StoreCapture`, necesita `FATCAT_STORE_CAPTURE_DIR`). 0 `error CS`.
- **Addressables:** Unity borró `Assets/AddressableAssetsData/link.xml` y su `.meta` en cada corrida. Se recrearon desde `HEAD`; los grupos de Addressables no se tocaron.
- **Preferencias:** respaldadas y restauradas con `defaults export/import` en cada corrida.
- No hubo builds ni subidas.

## 2026-12-02 — Caracterización Sakurai fase 2 (Codex)

Documentación y tests de caracterización preparados; en Bakery se extrajo la comparación de MG3 a un método estático sin cambiar la regla. Unity 6000.6.0f1 batch no pudo conectar con LicensingClient dentro del sandbox; se interrumpió antes de compilar o ejecutar tests. Preferencias Bakery y Café respaldadas y restauradas con defaults. Suites, compilación y confirmación de comportamiento quedan pendientes. No se ejecutaron builds ni subidas. FastTask local en testing; sincronización cloud no verificada. Próximo paso: restaurar acceso al cliente de licencia y ejecutar ambas suites completas con respaldo/restauración de preferencias y revisión de git status y Addressables.

# Slothy's Bakery — sistemas reutilizables y siguiente corte

## Checkpoint posterior — 2026-10-17

- El trabajo previo está respaldado en `backup/bakery-pending-2026-10-17` (`64b6230`). Esta corrección vive en la rama nueva `fix/dynamic-question-ui-validation`; los artefactos `.utmp` modificados/generados se dejan locales y fuera de Git.
- `BakeryQuestionController` ya no acepta un payload con más opciones que botones de prefab, sin texto de pregunta, con alguna opción/botón nulo o sin texto de opción. En vez de dejar un nivel aparentemente activo pero imposible de responder, registra error y detiene el adaptador. No crea UI ni toca los minijuegos originales.
- Solo se revisó el código y `git diff --check`; no hay prefab/escena dinámica conectada para ejecutarlo y Unity Editor sigue inaccesible. Esta corrección reduce un bloqueo futuro, **no** vuelve jugable el daily challenge ni demuestra un build.
- El objetivo de prueba inmediata sigue siendo abrir Bakery 6000.6.0f1, revisar Console, juego legacy/rating y el estado de la escena DEV; la integración del adaptador en un prefab de Edit Mode es trabajo posterior.

Fecha de inspección: 2026-10-17. Rama creada para el siguiente cambio: `feat/bakery-prefab-rating`. Este documento registra estado y alcance; **no certifica un build ni una release**.

## Objetivo de producto indicado por el dueño

Los juegos Slothy actuales sirven como base y canal de audiencia para un futuro juego Slothy más grande y monetizable. El dueño reporta que los actuales tienen usuarios anuales, pero no generan dinero relevante; esta pasada no verificó cifras en analytics. El trabajo deseado es mejorarlos con anuncios, compra para quitar anuncios, daily challenge y localizaciones, y reutilizar los sistemas después en ese nuevo juego. También interesa orientar el producto hacia recomendaciones de profesores. No convertir estas metas en afirmaciones de validación comercial.

## Regla de UI acordada

Todo popup/panel visible debe existir como **prefab o escena editada en Edit Mode**. En ejecución se permite instanciar el prefab, asignar contenido/localización y enlazar callbacks; no crear Canvas, Button, Image o textos desde código. Probar en Play Mode solo después de guardar el asset, para no perder cambios al salir.

## Evidencia local actual

- `RatingManager.cs` es el único constructor de UI encontrado por búsqueda de `new GameObject` y `AddComponent` de componentes UI en los scripts de Bakery. Crea todo el popup en ejecución. El manager sí está en `1. Main Screen.unity`, pero `playStoreUrl` y `appStoreUrl` están vacías en esa escena; el botón de calificar no abre una ficha con esta configuración.
- `DailyChallengeManager` y dos definiciones (`DC_CompleteRounds`, `DC_AnswerCorrect`) existen, pero implementan una **meta diaria de progreso** (por ejemplo, completar rondas), no el modo diario multi-minijuego pedido por el dueño. No se encontró el GUID del manager en escenas/prefabs; tampoco se ha demostrado que esa meta esté activa o visible.
- Unity Localization y tablas `UI`, `GamePhrases` y `Notifications` con locales inglés/español existen. No se auditó cobertura de claves, textos hardcoded ni cambio de idioma en dispositivo.
- `SettingsManager` ya tiene flags `AdsConsent`, `PersonalizedAdsEnabled` y `AdsRemoved` en PlayerPrefs. No se encontró proveedor activo de ads, Billing/RevenueCat ni flujo de compra/restore; esos flags **no** equivalen a monetización funcional.
- `AnalyticsManager` tiene eventos de sesión, respuestas, rondas, completado y rating; la recepción real y el consentimiento no fueron validados aquí.
- `Packages/manifest.json` ahora declara `com.fatcat.slothy.core` por ruta absoluta local, en contradicción con el handoff anterior que decía que no se había añadido. Hay dos scripts `DynamicMinigames` sin seguimiento en Git (`BakeryQuestionController`, `BakeryQuestionLevelPayloadSO`), sin referencias encontradas en escenas/prefabs. Tratar como piloto experimental, no como reemplazo del flujo legacy ni como sistema portable demostrado.
- La rama heredó modificaciones preexistentes de Unity 6.6, URP, paquetes y ProjectSettings. El último AAB encontrado es del 2026-08-31 y antecede a estos cambios; no valida el estado actual.
- Se intentó abrir Unity 6.6: el Editor no expuso un servidor Pipeline alcanzable. Un batch con sandbox falló al abrir sockets locales; fuera del sandbox Package Manager conectó, pero la inicialización de licencia falló/reintentó y se detuvo. El control de UI confirmó que la Mac está bloqueada y no pudo desbloquearla automáticamente. No se creó prefab ni se modificó el código en esta pasada.

## Orden de implementación propuesto para evitar rehacer trabajo

1. **Bakery, primer corte:** convertir rating a un prefab editable, enlazar sus tres botones/localización desde `RatingManager`, configurar URL Android verificada y comprobar el flujo en Edit Mode, Play Mode y dispositivo. No aceptar un cambio solo de código sin asset funcional.
2. **Daily challenge:** construir un modo que seleccione y ejecute una secuencia de retos procedentes de varios minijuegos dinámicos. El manager existente de metas diarias puede reutilizarse solo como componente auxiliar de progreso/recompensa; conectarlo a una vista no satisface por sí solo el modo solicitado. Mantener las reglas reutilizables separadas de la presentación de Bakery; probar selección, transición, persistencia, cambio de día, repetición y premio.
3. **Ads + quitar ads:** elegir/validar proveedor y crear adaptadores por plataforma/tienda; una fuente fiable del estado de compra debe controlar ads, con restore donde aplique. No usar solo `PlayerPrefs` como prueba de propiedad. Pantallas de compra/consentimiento como prefabs. Validar test ads, compra, restore, modo offline y eventos recibidos antes de producción.
4. **Localización:** auditar cobertura de las tablas actuales y extraer textos visibles faltantes; el contenido del prefab debe obtenerse de claves con fallbacks. Probar al menos inglés/español y tamaños de texto en teléfono.
5. **Reutilización:** mover contratos/reglas genéricas al paquete Slothy Core solo después de demostrar un consumidor Bakery y otro juego aislado. Cada juego conserva prefabs, arte, catálogo/IDs de tienda y reglas específicas. No migrar gameplay legacy de varios juegos en una sola release.

El trabajo de los puntos 2–5 no está implementado ni probado por este documento. Publicación y revisión de tiendas son gates separados. El objetivo de recomendaciones por profesores requiere evidencia de uso/feedback y no bloquea el primer corte técnico.

## Aclaración del dueño y auditoría de sistemas dinámicos — 2026-10-17

**Decisión del dueño:** no reemplazar ni refactorizar destructivamente los minijuegos originales. Usar sus mecánicas, fades, animación de Slothy, typewriting e instrucciones como referencia para **sistemas nuevos reutilizables** y variantes dinámicas que corran en una o varias escenas nuevas. Los originales deben seguir funcionando mientras se prueban los nuevos. No llamar «hecho» al sistema por la mera existencia de clases o ScriptableObjects: necesita prefab/escena conectada, gameplay completo, tests y QA visual/dispositivo.

Estado comprobado por inspección estática (sin Play Mode ni build actual):

| Área | Qué existe | Qué falta demostrar |
| --- | --- | --- |
| Bakery — flujo original | `CanvasAnimator` mueve a Slothy, hace fade del globo, typewriting y llama a la explicación; `InstructionManager`/`ExplanationManager` usan DOTween. `CanvasAnimator` está serializado en Minigame1 y en el prefab `Animation and Core Package` usado por Minigame2/3. `SceneTransitionController` existe y está referenciado en escenas/prefab. | Mejorar/reutilizar esas capacidades sin tocar la ruta original; probar visualmente timings, interrupción, input y movimiento reducido. |
| Bakery — presentadores modulares | `DialogPresenter`, `TypeWriterPresenter`, `SpeechBubblePresenter` y otros componentes están en código. `DEV_ModularMinigame.unity` usa `GameFlowManager` y `ModularProgressionCanvas`. | No se encontraron los GUID de los tres presentadores de diálogo en escenas/prefabs, ni una escena dinámica que consuma el nuevo `BakeryQuestionController`. La escena DEV modular no prueba las variantes dinámicas pedidas. |
| Bakery — variantes dinámicas | `BakeryQuestionController` y `BakeryQuestionLevelPayloadSO` existen sin seguimiento en Git y el manifest local declara Slothy Core mediante una ruta absoluta. | No se hallaron assets de payload/definición ni prefab/escena que referencien ese controlador. No hay demostración de minijuegos dinámicos jugables en Bakery. |
| Slothy Core compartido | Contiene `TransitionService`/`PrefabTransitionView`, `NarrativeService`, secuencias, componentes de presentación pensados para prefabs de personaje/globo, reglas de flujo y payloads. | Son piezas de framework, no una integración completa de Bakery. `PrefabNarrativePresenter` implementa texto para Dialogue/Explanation; `CharacterCue` y `AnimationCue` aún no ejecutan una animación/instrucción específica allí. Faltan prefabs de juego y validación de un consumidor completo. |
| Cafe — variantes dinámicas | Hay launcher/resolver con seed, controladores de cutting/drag-drop/comparison/quiz, payloads, dos prefabs dinámicos encontrados (MG3 y MG4) y escenas DEV con `DynamicChallengeLauncher`. Existe una prueba PlayMode escrita para MG4 y pruebas EditMode de reglas. | No se corrieron esas pruebas en esta pasada. MG4 tenía validación automatizada reportada en handoff del 2026-09-25, pero seguía pendiente la paridad y el pointer manual. No se verificó una campaña dinámica completa ni todas las variantes en dispositivo. |
| Pizza Master — variantes dinámicas | Hay `RefactoredCuttingGame`, `RefactoredDragDropGame`, `RefactoredQuestionGame` y un `PizzaQuestionController` experimental sin seguimiento. | El flujo activo sigue siendo legacy según handoff; no se halló un prefab/escena conectado al nuevo controlador. No se demostró un segundo consumidor portable del contrato común. |

**Conclusión:** el trabajo está **parcialmente construido**, sobre todo en Cafe y en el paquete común; **no está terminado en Bakery** ni es todavía una base demostrada para todas las variaciones y el futuro juego. No sustituir un minijuego original hasta completar en una escena nueva un ciclo payload → intro/instrucciones → interacción → resultado → cleanup → segundo payload, con sus prefabs y pruebas. Los documentos `workspace/audits/slothy_three_projects_refactor_alignment_2026-09-25.md` y `slothy_pizza_second_consumer_audit_2026-09-25.md` citados por el handoff general no se localizaron en esta inspección; no asumir que están disponibles para otra sesión.

## Aclaración de producto: modo daily challenge multi-minijuego — 2026-10-17

**Pedido del dueño:** cada día debe ofrecer una sesión que saque aleatoriamente *algunos retos de los minijuegos*. Por ello, las nuevas variantes dinámicas deben poder recibir distintos contenidos/reglas y participar en una secuencia común. No confundir este modo con una misión pasiva tipo «completa N rondas». Tampoco reemplazar destructivamente los minijuegos originales.

**Brecha comprobada en código:** `DailyChallengeManager` de Bakery elige una sola definición de meta y acumula progreso por clave. En Cafe, `DynamicChallengeResolver.Resolve` elige un solo `MinigameDefinitionSO` y un solo `LevelDefinitionSO`; `DynamicChallengeLauncher.LoadToday` lo carga mediante `GameHost.LoadMinigame`. `GameHost` puede formar una playlist de niveles **dentro de un minijuego**, pero no se encontró un coordinador de una secuencia diaria **entre varios minijuegos**. Además, el launcher de Cafe no pasa a `GameHost` el `levelId` que el resolver eligió; se debe verificar la correspondencia entre el reto resuelto y el nivel efectivamente jugado.

**Contrato objetivo, no implementación existente:** una receta diaria ordenada con fecha/seed/versión y varias entradas `{minigameId, levelId o payload, dificultad, reglas}`, seleccionadas entre variantes compatibles; un orquestador que inicie cada entrada, reciba su resultado, limpie la instancia y avance a la siguiente; persistencia de receta/progreso para que el reto de un día no cambie a mitad de partida; intro, instrucciones, resultados y recompensas mediante prefabs/escenas editados en Edit Mode. Cada variante dinámica necesita aceptar una entrada de contenido y devolver un resultado de forma consistente. La cantidad de entradas, política de repetición, dificultad y si la selección diaria será igual para todos o específica por jugador siguen **sin decidir**. No afirmar que este modo está listo hasta probar una sesión completa en Unity y dispositivo.

**Continuación del 2026-10-17:** se inició un prototipo multi-minijuego en Cafe; detalles y validaciones pendientes en `../SlothysCafe/DAILY_CHALLENGE_HANDOFF_2026-10-17.md`. Está cableado solo en escena DEV, sin Play Mode validado ni UI final; no trasladar todavía a Bakery como feature terminada.


## FatCat Studio splash — 2026-11-20

- Task: `87dad55b-dc6d-47f3-91ac-ba8cacd96cb3` (`FastTask/tasks.json`), estado `testing`.
- Copiada sin modificaciones la carpeta `Assets/FatCatStudio/Splash` de Snuggle Sloths, con los mismos GUIDs y arte.
- `EditorBuildSettings.asset` inicia con `Assets/FatCatStudio/Splash/FatCatSplash.unity`; la siguiente escena sigue siendo `Assets/INART GAMES/Scenes/1. Main Screen.unity`.
- Validación estática: 20 archivos presentes byte-idénticos y escena en índice 0.
- Pendiente: importar/compilar con Unity 6000.6.0f1, verificar transición en Play Mode y en dispositivo.

## Revisión de mecánicas y modos — 2026-11-24

Análisis estático de los tres controladores activos, el guardado y su adaptación a Historia, Práctica, Diario, Turno y Chef en [REVISION_MECANICAS_Y_MODOS.md](Documentation/REVISION_MECANICAS_Y_MODOS.md). Incluye defectos de parseo de fracciones en MG3, pruebas pendientes y una secuencia de implementación. No se ejecutó Play Mode en esta revisión.

## Estandarización Slothy's Academy (P0, MG1-MG3, Pausa, Checkpoints, Modos y Adult Gate) — 2026-11-24 (Antigravity)

- **P0 (`e5a8dded-fc07-47b6-b2ee-24336181d5ad` -> `done`)**:
  - Reparado `BakeryShellBuilder.cs` (bindings completos de `SettingsScreenView`, `LocalePickerController`, `BakerySettingsBackend`, `BakeryLanguageGate`, `BakeryLanguageLabel`, glifos españoles completos en `LiberationSans SDF` con cierre `×`, filas `RowBox` de alto contraste, cableado de `SoundBtn`).
  - Deshabilitada `DEV_ModularMinigame.unity` en `EditorBuildSettings.asset`; `InitialMenuManager` ejecuta `PlayIntroSequence()` tras `SaveLoadState.InitMenuButtons()` en `Start()` para que `ContinueBtn` anime correctamente cuando hay guardado; `UI_Transition_Button` y `SceneTransitionController` protegidos contra referencias nulas.
- **MG1–MG3 dinámicos (`58597408-1a77-4a59-83b2-ca67ae21798a` -> `done`)**:
  - Corregido `SignSelectable.FindDropTarget` en Unity 6 (`CS0034` cast a `Vector2`), `SoundManager` null-safe (`_sfxCache`, `musicSource`, `sfxSource`), `Minigame1_Logic`/`Minigame3_B` null-safe sobre `SaveLoadState.Instance`, `Minigame3_B` tolerancia ajustada (`< 1e-4d`) y `CanvasAnimator.SkipForTests`.
- **Checkpoints, HUD de pausa, Modalidades y Adult Gate (`b41c92f0-7c18-4f2d-9b1e-3a72f5c018d4` -> `testing`)**:
  - `SaveLoadState` + `BakeryProgressData`: añade `currentRoundIndex` y `currentSceneName` (compatible con JSON legacy), `ApplyCompletedRounds` en `ProgressionCanvas`, checkpoint guardado antes del delay de transición en MG1/MG2/MG3 y completado hacia `SceneUtils.ToNextScene()`.
  - `BakeryPauseOverlay`: overlay `ScreenSpaceOverlay` (`PauseButton` + modal Pausa/Continuar/Reiniciar/Confirmación de menú) con `Time.timeScale = 0` y bloqueo en `GameStates`.
  - `BakerySession` + `BakeryStats` + `BakeryModesView`: soporte unificado de **Práctica por tema** (`mg1/mg2/mg3`), **Reto diario** determinista por fecha, **Turno** (desbloqueado tras Historia) y **Modo Chef** (desbloqueado tras Turno), resumen con aciertos/errores/estrellas (`RunSummaryScreen`) y `AchievementsScreen`, manteniendo intacto el guardado de Historia en PlayerPrefs.
  - `BakeryParentalGate` + `Assets/Resources/UI/ParentalGate.prefab`: puerta de multiplicación para adultos conectada a `rate`, `share` (`FatCat.Share`) y `more_games`.
- **Verificación Unity `6000.6.0f1`**:
  - `BakeryShellBuilder.RunCi`: exit 0.
  - Suite completa EditMode + PlayMode (`Fatcat.Slothy.Bakery.Tests`): **12/12 Passed, 0 Failed, 0 Skipped** usando perfil aislado (`BakeryTestPrefsScope`) e inspección visual real a 16:9 (`1920x1080`) y 20:9 (`2340x1080`) de Menú (sin/con Continuar), Selector de idioma, Ajustes ES/EN, MG1/MG2/MG3, Modal de Modos, Pausa, Resumen, Puerta para adultos y Logros.
- **Pendiente (Etapa 3 / Dispositivo)**:
  - Localización interna de textos/escenas legacy en `2. Minigame1`, `3. Minigame2`, `4. Minigame3`, integración de `NarratorFace` / `com.fatcat.feedback` dentro de rondas, Diploma, Recordatorios, Repisa/Postal de amigos y QA en dispositivo físico Android/iOS.


### iOS App Store Connect · 27 noviembre 2026

- App ID `com.FatCatGameStudio.SlothysBakery` registrado en Apple Developer y ficha `6839907319` creada en cuenta personal. Versión inicial de ficha `1.0.6`, acorde con ProjectSettings al momento de crearla. En preparación para envío, sin compilación asignada ni revisión enviada.
- Guardados nombre, descripción en inglés, palabras clave, copyright, categoría Educación, subtítulo, ausencia de login y publicación manual. Pendientes capturas, idiomas adicionales, soporte/contacto de revisión, privacidad, derechos, clasificación por edades, precio/disponibilidad y build iOS válido. Verificar estado real antes de enviar.
- FastTask local actualizado; sincronización cloud no confirmada.

- Actualización 27 noviembre: descripciones, palabras clave y subtítulos guardados en inglés y español (México), junto con la URL de soporte del estudio en ambos idiomas. Contacto de revisión y notas todavía sin guardar. Clasificación, privacidad, precio, capturas y build pendientes.


### iOS · políticas y revisión de privacidad · 27 noviembre 2026

- En App Store Connect se guardó la URL de la política pública ya enlazada en la ficha Google Play correspondiente. Ambos documentos de Google indican acceso público por enlace y última modificación el 21 marzo 2024. Falta validar y actualizar su contenido para el build actual de iOS antes de declarar prácticas.
- Ambos proyectos declaran Unity Analytics. Pizza inicializa Unity Services y registra eventos de nivel cuando existe consentimiento. Bakery contiene AnalyticsManager y llamadas a Unity Services. Es necesario verificar compilación final y servicios efectivos, incluyendo dependencias y consentimiento, antes de responder App Privacy. Los manifiestos exportados previamente enumeran tipos de datos y tracking y no deben considerarse por sí solos una declaración de lo que ocurre en el build final.
- App Privacy aún no está publicada. La revisión automática rechazó seleccionar $0 en Pizza por falta de autorización expresa del precio. No se cambió precio ni territorios. Contacto de revisión pendiente de autorización para reutilizar los datos de Café. Sin envío, build nuevo ni pruebas en dispositivo.

### 2026-11-28 — MG1 platos, teclado de respuesta y splash (Claude, `fix/bakery-mg1-answer-input`)

- **MG1 vacío en dispositivo:** la migración a DOTween movía platos y signo al punto 0 (fuera de pantalla). `MoveAlong` sigue el `Lerp(puntos, i)` original (de i a i+1). El test de MG1 comprueba que llegan a la mesa.
- **Teclado propio** (`Assets/Scripts/UI/FractionKeypad.cs`): 0-9, una "/" y borrar sobre un campo de solo lectura (sin teclado del sistema). `BakeryAnswerKeypadBuilder` lo arma en MG1 ([←][campo][teclado][Submit/Reset], sin solapes) y MG3. Test `Keypad_TypesDigitsAndOneSlash_AndDeletes`.
- **Splash de Unity desactivado** (el de FatCat va primero, en pantalla completa), como Pizza.
- **Builds:** 1.0.18 (Android 23, iOS 12) subidos a Play interno / TestFlight; siguiente build en curso. Suite EditMode completa verde. Pendiente prueba en dispositivo.


### iOS · autorización de precio y contacto · 28 noviembre 2026

El propietario confirmó que Pizza y Bakery son gratuitas y autorizó reutilizar los datos de contacto de Café en ambas fichas. La API de App Store Connect consultó las versiones, pero devolvió HTTP 403 al actualizar contacto y consultar precios con la clave configurada. No se aplicaron ni verificaron los cambios. La ventana Chrome estuvo cambiando por uso simultáneo durante la carga. Retomar en sesión administradora, aplicar $0 y copiar nombre, apellidos, teléfono y correo de Café, luego verificar cada ficha. FastTask cloud sin confirmar.


2026-12-05 cierre de ejecución Codex: nueva versión 1.0.25 Android versionCode 29, iOS build 19. Google Play Internal muestra la versión 1.0.25 activa y disponible para testers internos; App Store Connect muestra el build 19 Ready to Submit, sin invitaciones ni instalaciones reportadas. El log de iOS registra UPLOAD SUCCEEDED de Apple, pero fastlane terminó con error del archivo de reanudación; ASC confirma el build. Sin QA físico. Suite EditMode: 49 total, 48 passed, 0 failed, 1 skipped; 0 errores CS. WebGL probe 60 s: 0 excepciones y 0 cargas Addressables síncronas. Navegación con mouse y amigos Café/Pizza comprobados; Settings todavía muestra Vibración, Recordatorio diario y Compartir en WebGL. macOS export-only archivó universal (x86_64 arm64), pero export falló por autorización de firma Cloud y falta de certificado/perfil Mac App Store; no se subió. FastTask queda testing; falta QA físico, ocultar filas móviles en WebGL y habilitar firma Mac App Store. Logs: `logs/store-upload/slothys-bakery-android-internal-20261205-214712.log`, `logs/store-upload/slothys-bakery-ios-testflight-20261205-214739.log`, `logs/store-upload/slothys-bakery-macos-testflight-20261205-225954.log`, `logs/unity-build/slothys-bakery-webgl-web-20261205-222701.log`; probe `/private/tmp/slothys-bakery-webgl-probe-20261205-console.log`.
