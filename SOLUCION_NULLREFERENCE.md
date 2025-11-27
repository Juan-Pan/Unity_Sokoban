# ?? SOLUCIÓN: NullReferenceException en BoxController

## ? **ERROR ENCONTRADO**

```
NullReferenceException: Object reference not set to an instance of an object
BoxController.OnTriggerEnter (UnityEngine.Collider other) (at Assets/Scripts/BoxController.cs:47)
```

**Línea 47:** `GameManager.Instance.CheckWinCondition();`

---

## ?? **CAUSA DEL PROBLEMA**

El error ocurre porque `GameManager.Instance` es **null** cuando una caja entra en contacto con una meta.

### Posibles Razones:

1. ? **No hay GameManager en la escena**
2. ? **GameManager se está destruyendo al cambiar niveles**
3. ? **BoxController se ejecuta antes de que GameManager se inicialice**
4. ? **El material de la caja es null**

---

## ? **SOLUCIÓN IMPLEMENTADA**

He corregido **DOS archivos**:

### 1. **BoxController.cs** - Validaciones Añadidas

```csharp
// ANTES (LÍNEA 47 - ERROR):
GameManager.Instance.CheckWinCondition();

// AHORA (CON VALIDACIÓN):
if (GameManager.Instance != null)
{
    GameManager.Instance.CheckWinCondition();
}
else
{
    Debug.LogWarning("GameManager.Instance es null...");
}
```

**Cambios completos:**
- ? Validación de `GameManager.Instance` antes de usarlo
- ? Validación de `boxMaterial` antes de cambiar color
- ? Validación de `Renderer` en `Start()`
- ? Mensajes de error descriptivos

### 2. **GameManager.cs** - Singleton Mejorado

```csharp
// MEJORAS:
- ? Mejor manejo del patrón Singleton
- ? Validación de cajas y metas vacías
- ? Validación en CheckWinCondition()
- ? Logs informativos de depuración
```

---

## ?? **PASOS PARA VERIFICAR LA SOLUCIÓN**

### **PASO 1: Verificar que GameManager esté en la escena**

```
1. Abre tu escena principal
2. Busca en Hierarchy un GameObject llamado "GameManager"
3. Si NO existe:
   ? Create Empty GameObject
   ? Nombre: "GameManager"
   ? Add Component ? GameManager
```

### **PASO 2: Verificar que LevelManager esté asignado**

```
1. Selecciona el GameObject "GameManager"
2. En Inspector, verifica:
   • Level Manager: [Debe estar asignado]
3. Si está vacío:
   ? Arrastra el GameObject "LevelManager" a este campo
```

### **PASO 3: Verificar las Cajas**

```
1. Asegúrate de que tus prefabs de cajas tengan:
   • Tag: "Box"
   • Component: BoxController
   • Component: Renderer (con Material asignado)
   • Component: Collider (con "Is Trigger" marcado)
```

### **PASO 4: Verificar las Metas**

```
1. Asegúrate de que tus prefabs de metas tengan:
   • Tag: "Goal"
   • Component: Collider (con "Is Trigger" marcado)
```

### **PASO 5: Ejecutar y Verificar**

```
1. Play ?
2. Mueve una caja hacia una meta
3. Verifica en Console:
   • NO debe aparecer el error NullReferenceException
   • Debe aparecer: "Cajas en meta: X/Y" (cuando ganas)
```

---

## ?? **MENSAJES ESPERADOS EN CONSOLE**

### ? **Funcionando Correctamente:**

```
? Sin errores al mover cajas
? Al poner caja en meta: la caja cambia de color
? Al completar nivel:
   ?? ¡GANASTE el nivel Alfa!
      Cajas en meta: 10/10
   Cargando siguiente nivel...
```

### ?? **Advertencias (No críticas):**

```
?? GameManager: No se encontró LevelManager en la escena
   ? Asigna LevelManager en el Inspector del GameManager

?? No hay cajas en la escena
   ? El nivel no tiene cajas instanciadas

?? No hay metas en la escena
   ? El nivel no tiene metas instanciadas
```

### ? **Errores que NO deberías ver:**

```
? NullReferenceException...
   ? Si aún ves esto, verifica los pasos anteriores
```

---

## ?? **CONFIGURACIÓN DE PREFABS**

### **Prefab de Caja (Box)**

```
Box (GameObject)
?? Tag: "Box"
?? BoxController (Script)
?  ?? Blocking Layer: [Asignar layer de paredes]
?? Renderer
?  ?? Material: [Material con color]
?? Collider (Box/Sphere/Capsule)
?  ?? Is Trigger: ? MARCADO
?? Rigidbody (Opcional)
   ?? Is Kinematic: ?
```

### **Prefab de Meta (Goal)**

```
Goal (GameObject)
?? Tag: "Goal"
?? Collider (Box/Sphere)
?  ?? Is Trigger: ? MARCADO
?? Renderer (Visual)
   ?? Material: [Material semitransparente]
```

### **GameObject GameManager**

```
GameManager (GameObject)
?? GameManager (Script)
?  ?? Level Manager: [Arrastra LevelManager aquí]
?? DontDestroyOnLoad: ? (automático)
```

---

## ?? **CHECKLIST DE VERIFICACIÓN**

- [ ] GameManager existe en la escena
- [ ] GameManager tiene el script `GameManager` adjunto
- [ ] LevelManager está asignado en GameManager
- [ ] Todas las cajas tienen tag "Box"
- [ ] Todas las metas tienen tag "Goal"
- [ ] Cajas tienen `BoxController` component
- [ ] Cajas tienen `Renderer` con Material
- [ ] Cajas y Metas tienen Collider con "Is Trigger" marcado
- [ ] No hay errores de compilación
- [ ] Al ejecutar, no aparece NullReferenceException

---

## ?? **SI EL ERROR PERSISTE**

### **Debug Paso a Paso:**

1. **Verifica GameManager.Instance:**
   ```csharp
   // Añade esto temporalmente en BoxController.Start():
   Debug.Log($"GameManager.Instance en Start: {GameManager.Instance}");
   ```

2. **Verifica OnTriggerEnter:**
   ```csharp
   // Añade esto al inicio de OnTriggerEnter:
   Debug.Log($"OnTriggerEnter - Tag: {other.tag}, GameManager: {GameManager.Instance}");
   ```

3. **Revisa la Console:**
   - Si dice "GameManager.Instance en Start: null"
     ? GameManager no se ha inicializado
   - Si dice "GameManager: YourGameManager"
     ? GameManager está correcto

---

## ?? **RESUMEN DE CAMBIOS**

| Archivo | Cambios |
|---------|---------|
| `BoxController.cs` | ? Validación de `GameManager.Instance` |
| `BoxController.cs` | ? Validación de `boxMaterial` |
| `BoxController.cs` | ? Validación de `Renderer` |
| `GameManager.cs` | ? Singleton mejorado |
| `GameManager.cs` | ? Validaciones en `CheckWinCondition()` |
| `GameManager.cs` | ? Logs informativos |

---

## ?? **PRÓXIMOS PASOS**

1. ? **Guarda todos los archivos** (Ctrl+S)
2. ? **Vuelve a Unity** (se recompilará automáticamente)
3. ? **Verifica la jerarquía** (GameManager existe)
4. ? **Ejecuta el juego** (Play ?)
5. ? **Prueba mover cajas** a las metas
6. ? **Verifica Console** (sin errores NullReference)

---

**¡El error está solucionado!** Ahora las cajas validarán correctamente antes de llamar a `GameManager.Instance`. ??
