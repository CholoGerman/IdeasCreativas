# Historias de Usuario - Sistema de Ideas Creativas

# Estructura básica de una historia de usuario
Como <TIPO_DE_USUARIO>
quiero <OBJETIVO_DESEADO>
para <RAZÓN_O_BENEFICIO>

## Registro de Alumno
Como Alumno
Quiero registrarme en la plataforma
Para poder ser asignado a un equipo y participar del sistema.

### Acceptance Criteria / Criterios de aceptación
- Como usuario no registrado,
    - voy a la página de registro de alumno
    - ingreso nombre/email
    - ingreso password
    - ingreso comprobación de password
    - ENTONCES
        - el usuario no existe previamente
        - el password y la confirmación coinciden
        - veo el mensaje "Registro exitoso"
        - el sistema le asigna un número identificador único
        - me lleva a la página de login
    
    **
    - ENTONCES
        - el email/usuario ya estaba registrado
        - veo el mensaje "El usuario ya existe, intente iniciar sesión"
        - me muestra el formulario con los errores
    
    **
    - ENTONCES
        - el password y la confirmación no coinciden
        - veo el mensaje "Los passwords no coinciden"
        - me muestra el formulario con los errores

## Login de Usuarios
Como Usuario (Alumno o Profesor)
Quiero iniciar sesión con mis credenciales
Para acceder a las funciones correspondientes a mi rol.

### Acceptance Criteria / Criterios de aceptación
- Como Alumno registrado,
    - ingreso mi usuario y contraseña
    - ENTONCES
        - los datos son correctos
        - accedo a mi panel de alumno
    
    **
- Como Profesor (Administrador),
    - ingreso el usuario y contraseña predefinidos (hardcodeados)
    - ENTONCES
        - los datos coinciden con los valores predefinidos
        - accedo al panel de administración
        - el sistema reconoce mi número identificador único de profesor

## Gestión de Equipos y Asignación
Como Profesor
Quiero crear equipos y asignarles alumnos
Para organizar los grupos de trabajo del curso.

### Acceptance Criteria / Criterios de aceptación
- Como profesor logueado,
    - voy a la sección de gestión de equipos
    - ingreso el nombre del equipo
    - ENTONCES
        - el nombre no está duplicado
        - el sistema crea el EquipoAlumnos con un número identificador único
        - veo el mensaje "Equipo creado con éxito"

    **
- Como profesor logueado,
    - selecciono un Alumno de la lista de registrados
    - selecciono un EquipoAlumnos existente
    - hago click en "Asignar a equipo"
    - ENTONCES
        - el Alumno queda vinculado al equipo seleccionado
        - el sistema actualiza la relación mediante los IDs correspondientes

## Postular Idea
Como Alumno
Quiero postular una idea creativa desde mi equipo
Para que el profesor pueda evaluarla.

### Acceptance Criteria / Criterios de aceptación
- Como Alumno logueado y asignado a un equipo,
    - voy a la página de postulación de ideas
    - ingreso el título y texto de la idea creativa
    - hago click en el botón de postular
    - ENTONCES
        - el sistema guarda la idea con un número identificador único
        - vincula la idea automáticamente al ID de mi EquipoAlumnos
        - guarda la fecha y hora exacta de postulación
        - veo el mensaje "La idea fue postulada con éxito, espere aprobación"

## Validar Idea
Como Profesor
Quiero revisar y calificar las ideas de los equipos
Para dar feedback y aprobar los proyectos.

### Acceptance Criteria / Criterios de aceptación
- Como Profesor logueado,
    - accedo al listado de ideas postuladas
    - veo qué equipo postuló cada idea y en qué horario
    - selecciono una idea para evaluar
    - ENTONCES
        - veo tres checkboxes: "Es creativa", "Está bien planteada", "Aprobada"
        - marco los criterios correspondientes
        - el sistema actualiza el estado de la idea (con su ID único)
        - veo el mensaje "Evaluación guardada con éxito"
        - la idea queda marcada según los ticks seleccionados

## Desvincular Alumno de Equipo
Como Profesor
Quiero poder quitar a un alumno de su equipo asignado
Para reorganizar los grupos o corregir asignaciones incorrectas.

### Acceptance Criteria / Criterios de aceptación
- Como profesor logueado,
    - veo la sección "Alumnos Asignados" con la lista de alumnos vinculados
    - hago click en el botón "Desvincular" de un alumno
    - ENTONCES
        - el alumno deja de pertenecer al equipo
        - el sistema actualiza su id_equipo a null
        - el alumno vuelve a aparecer como "Sin equipo" en la lista de asignación

## Filtrar Ideas por Equipo
Como Profesor
Quiero poder filtrar las ideas postuladas por equipo
Para revisar los aportes de cada grupo de forma separada.

### Acceptance Criteria / Criterios de aceptación
- Como profesor logueado,
    - accedo al panel de validación de ideas
    - selecciono un equipo en el selector de filtro
    - ENTONCES
        - el sistema muestra únicamente las ideas cuyo id_equipo coincide con el seleccionado
        - si selecciono "Todos los equipos" se vuelven a mostrar todas las ideas
        - el filtro activo se mantiene al aprobar o rechazar ideas

## Ver Estado Detallado de mi Idea
Como Alumno
Quiero ver el resultado de la evaluación del profesor por cada criterio
Para saber qué aspectos de mi idea debo mejorar.

### Acceptance Criteria / Criterios de aceptación
- Como Alumno logueado y perteneciente a un equipo,
    - accedo al listado de ideas de mi equipo
    - veo una idea que el profesor ya evaluó
    - ENTONCES
        - veo el estado individual de cada criterio: "Creativa", "Bien planteada" y "Aprobada"
        - cada criterio muestra ✓ en verde si fue marcado o ✗ en rojo si no
        - si la idea no fue evaluada aún, no se muestran los criterios

    **
    - ENTONCES
        - la idea fue marcada como creativa pero no como bien planteada
        - veo "✓ Creativa" y "✗ Bien planteada"
        - entiendo que debo reformular el planteo de mi idea
