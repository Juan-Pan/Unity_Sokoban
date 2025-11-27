# ? CONFIGURACIÓN RÁPIDA - Solo Niveles del Archivo

## ?? Objetivo Simple
Cargar **ÚNICAMENTE** los 35 niveles del archivo `niveles.txt`, sin niveles por defecto.

---

## ?? PASOS (Solo 3)

### **PASO 1: Asignar el Archivo**

1. **Abre Unity**
2. **Selecciona** el GameObject que tiene el componente `LevelManager`
3. **En el Inspector**, busca la sección "Archivo de Niveles"
4. **Arrastra** el archivo `niveles.txt` desde `Assets/Scripts/` al campo **Level File Asset**

```
???????????????????????????????????????
? LevelManager (Script)               ?
???????????????????????????????????????
? Prefabs                             ?
?  • Wall Prefab: [Tu prefab]         ?
?  • Player Prefab: [Tu prefab]       ?
?  • Box Prefab: [Tu prefab]          ?
?  • Goal Prefab: [Tu prefab]         ?
?                                     ?
? Configuración                       ?
?  • Cell Size: 1                     ?
?                                     ?
? Archivo de Niveles                  ?
?  • Level File Asset: niveles.txt ? ?
???????????????????????????????????????
```

### **PASO 2: Ejecutar**

1. Click en **Play ?**
2. Abre la **Console** (Ctrl+Shift+C)

### **PASO 3: Verificar**

Busca este mensaje en la Console:

```
? CORRECTO:
???????????????????????????????????????
?? Leyendo niveles desde: niveles
?? Encontrados 35 niveles en el archivo
? NIVELES CARGADOS: 35/35
???????????????????????????????????????
?? Cargando nivel 1/35: Alfa
? Nivel cargado: Alfa
   • Dificultad: Easy
   • Tamaño: 18 x 14
   • Cajas/Metas: 10
   • Autor: DrFogh
```

```
? ERROR (si ves esto):
???????????????????????????????????????
? ERROR: No hay archivo de niveles asignado.
   Solución: Arrastra 'niveles.txt' al campo...
```

---

## ? CHECKLIST

- [ ] El archivo `niveles.txt` está en `Assets/Scripts/`
- [ ] `LevelManager` existe en la jerarquía
- [ ] `Level File Asset` tiene asignado `niveles.txt`
- [ ] Todos los prefabs están asignados (Wall, Player, Box, Goal)
- [ ] Al ejecutar, la Console muestra "? NIVELES CARGADOS: 35/35"

---

## ?? USAR LOS NIVELES

```csharp
// Cargar nivel específico (recuerda: índice = nivel - 1)
levelManager.LoadLevel(0);   // Nivel 1: Alfa
levelManager.LoadLevel(4);   // Nivel 5: Delta
levelManager.LoadLevel(34);  // Nivel 35: Big Omega

// Navegación
levelManager.LoadNextLevel();      // Siguiente
levelManager.LoadPreviousLevel();  // Anterior
levelManager.ReloadCurrentLevel(); // Reiniciar
```

---

## ?? SI HAY PROBLEMAS

### Problema: "No hay archivo de niveles asignado"

**Solución:**
1. Busca `niveles.txt` en `Assets/Scripts/`
2. Arrástralo al campo `Level File Asset` en el Inspector

### Problema: "No se encontraron niveles en el archivo"

**Solución:**
1. Verifica que `niveles.txt` tenga contenido
2. Abre el archivo y verifica que tenga los niveles (debe empezar con símbolos como `#`, `@`, `$`)

### Problema: "X cajas != Y metas"

**Solución:**
Algunos niveles pueden tener errores. El sistema los omite automáticamente y carga solo los válidos.

---

## ?? INFORMACIÓN ÚTIL

| Dato | Valor |
|------|-------|
| Total de niveles | 35 |
| Primer nivel | Alfa (índice 0) |
| Último nivel | Big Omega (índice 34) |
| Formato | Estándar Sokoban (.txt) |
| Autor | DrFogh |
| Colección | It Is All Greek |

---

## ?? CAMBIOS REALIZADOS

### **Antes (Sistema Complejo):**
- ? Niveles por defecto como fallback
- ? Opción de cargar desde archivo externo
- ? Niveles personalizados del Inspector
- ? Múltiples opciones confusas

### **Ahora (Sistema Simple):**
- ? **SOLO** carga desde `niveles.txt`
- ? Un único campo: `Level File Asset`
- ? Sin opciones extras
- ? Mensajes claros en Console

---

## ?? ¡YA ESTÁ!

Solo necesitas:
1. Asignar `niveles.txt` al campo
2. Ejecutar el juego
3. ¡Los 35 niveles están listos!

**Eso es todo.** ??
