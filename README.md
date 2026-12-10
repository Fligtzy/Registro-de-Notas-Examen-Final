# Registro-de-Notas-Examen-Final
# Registro de Calificaciones

- **Estudiante:** Fausto Junior Moreno Santana
- **Matrícula:** 2025-1582

## Descripción

Un docente necesita calcular el promedio de cada estudiante a partir de tres notas y llevar el resumen del curso. Desarrolle en un solo formulario (frmNotas) una aplicacion con ErrorProvider y MessageBox

## Datos de entrada

| Dato | Control | Validación |
|------|---------|------------|
| Matrícula | `txtMatricula` | No puede estar vacía |
| Nombre | `txtNombre` | No puede estar vacío ni tener números o símbolos |
| Nota 1, Nota 2, Nota 3 | `txtNota1`, `txtNota2`, `txtNota3` | Número entre 0 y 100 |

## Proceso

1. **Validar** los datos de entrada. Si alguno es inválido, se marca con `ErrorProvider` y se muestra un mensaje de **Error**.
2. **Calcular el promedio:** (nota 1 + nota 2 + nota 3) / 3.
3. **Determinar el estado:** 70 o más → Aprobado; menos de 70 → Reprobado (con mensaje de **Warning**).
4. **Actualizar contadores y acumuladores:** estudiantes, aprobados, reprobados, suma de promedios y promedio mayor.
5. **Resumen:** promedio del curso = suma de promedios / cantidad de estudiantes. Si no hay estudiantes, se muestra un **Warning**.

## Salida

- `lblResultado`: promedio y estado del estudiante registrado.
- `lblResumen` y mensaje de **Information**: aprobados, reprobados, promedio del curso y promedio mayor.



