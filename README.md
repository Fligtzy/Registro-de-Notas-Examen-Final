# Registro-de-Notas-Examen-Final
# Registro de Calificaciones

**Registro de calificaciones**

- **Estudiante:** Fausto Junior Moreno Santana
- **Matrícula:** 2025-1582

## Descripción

El docente escribe la matrícula, el nombre y las tres notas del estudiante. Al registrar, la aplicación valida los datos con `ErrorProvider`, muestra el promedio y el estado, y actualiza los contadores del curso. Con **Resumen** se ven los aprobados, los reprobados, el promedio del curso y el promedio mayor.

## Reglas

- **Promedio** = (nota 1 + nota 2 + nota 3) / 3
- Se **aprueba** con 70 o más; con menos de 70, **reprobado**.



## Contadores y acumuladores

Variables a nivel de formulario: `estudiantes`, `aprobados`, `reprobados`, `sumaPromedios` y `promedioMayor`.



## Validaciones con ErrorProvider

| Campo | Muestra error si |
|-------|------------------|
| `txtMatricula` | Está vacío |
| `txtNombre` | Está vacío o contiene números o símbolos |
| `txtNota1`, `txtNota2`, `txtNota3` | No es un número entre 0 y 100 |

## Mensajes de alerta (MessageBox)

| Tipo | Cuándo aparece |
|------|----------------|
| **Error** | Hay campos inválidos. |
| **Warning** | Se pide el resumen sin estudiantes, o se registra un promedio menor de 70. |
| **Question (Sí/No)** | Al pulsar Salir. |
| **Information** | Resumen del curso. |




 Capturas

