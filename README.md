# Slendytubbies II

Versión experimental para PS3 y Windows de 64 bits. Proyecto de la comunidad sin afiliación oficial.

[Descargar v1.0.0](https://github.com/yeroi/Slendytubbies-2-PS3/releases/tag/v1.0.0) · [Historial de cambios](CHANGELOG.md)

## Contenido

Código de juego y de integración de esta edición, herramientas de compilación e iconos. Es una distribución de código para integrar en el proyecto de Unity correspondiente. El repositorio por sí solo no contiene los mapas, escenas, modelos, música, bibliotecas externas ni el SDK de consola.

1. Abre tu proyecto de esta edición con Unity 5.4.0b3 y haz una copia de seguridad.
2. Integra los archivos de `Assets` conservando los archivos `.meta` y las dependencias de tu proyecto.
3. Comprueba el orden de las escenas en Build Settings. Los métodos de exportación están en `Assets/Editor`. PS3 requiere un entorno de desarrollo compatible.

## Partidas

Selecciona Europa y compara la edición y la referencia de seis caracteres en los dos equipos. La lista muestra salas de la misma versión. Las salas privadas y las partidas ya iniciadas pueden quedar fuera de la lista pública.

Para usar tu aplicación Photon Realtime, copia `SL1.CFG.example` como `SL1.CFG` junto al ejecutable de Windows o en la raíz del USB de PS3. Completa el App ID. El nombre opcional admite hasta 16 letras ASCII, números, guiones y guiones bajos. Un nombre elegido en el juego tiene prioridad. El ID predeterminado está vacío en el código publicado.

## Créditos

Slendytubbies pertenece a sus respectivos titulares. Los iconos proceden de [Gamepad Prompt Asset Pack](https://github.com/AL2009man/Gamepad-Prompt-Asset-Pack), de Al. Lopez. Su licencia MIT figura en [DS3-LICENSE.txt](Assets/DS3-LICENSE.txt) y corresponde únicamente a los iconos.
