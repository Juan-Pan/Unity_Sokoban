# ?? REFERENCIA RÁPIDA: Índices de Niveles

## ?? IMPORTANTE: Los índices empiezan en 0

```
??????????????????????????????????????????????????????????????
?  NIVEL EN ARCHIVO  ?  ÍNDICE EN CÓDIGO  ?  MÉTODO CORRECTO ?
??????????????????????????????????????????????????????????????
?  Nivel 1 (Alfa)    ?         0          ?  LoadLevel(0)    ?
?  Nivel 2 (Beta)    ?         1          ?  LoadLevel(1)    ?
?  Nivel 3 (Gamma)   ?         2          ?  LoadLevel(2)    ?
?  Nivel 4 (BigGamma)?         3          ?  LoadLevel(3)    ?
?  Nivel 5 (Delta)   ?         4          ?  LoadLevel(4) ? ?
?  Nivel 6 (BigDelta)?         5          ?  LoadLevel(5)    ?
?  ...               ?        ...         ?       ...        ?
?  Nivel 35 (BigOmega)?        34         ?  LoadLevel(34)   ?
??????????????????????????????????????????????????????????????
```

---

## ?? LISTA COMPLETA DE LOS 35 NIVELES

| # | Índice | Nombre Nivel | Letra Griega | Cajas | Autor |
|---|--------|--------------|--------------|-------|-------|
| 1 | **0** | Alfa | ? Alpha | 10 | DrFogh |
| 2 | **1** | Beta | ? Beta | 9 | DrFogh |
| 3 | **2** | Gamma | ? Gamma | 8 | DrFogh |
| 4 | **3** | Big Gamma | ? Big Gamma | 5 | DrFogh |
| 5 | **4** | Delta | ? Delta | 10 | DrFogh, Anian |
| 6 | **5** | Big Delta | ? Big Delta | 11 | DrFogh |
| 7 | **6** | Epsilon | ? Epsilon | 8 | DrFogh, Anian |
| 8 | **7** | Zeta | ? Zeta | 7 | DrFogh |
| 9 | **8** | Eta | ? Eta | 10 | DrFogh, Anian |
| 10 | **9** | Theta | ? Theta | 10 | DrFogh |
| 11 | **10** | Big Theta | ? Big Theta | 10 | DrFogh, Anian |
| 12 | **11** | Iota | ? Iota | 7 | DrFogh |
| 13 | **12** | Kappa | ? Kappa | 8 | DrFogh |
| 14 | **13** | Lambda | ? Lambda | 11 | DrFogh |
| 15 | **14** | Big Lambda | ? Big Lambda | 9 | DrFogh |
| 16 | **15** | Mu | ? Mu | 10 | DrFogh |
| 17 | **16** | Nu | ? Nu | 10 | DrFogh |
| 18 | **17** | Xi | ? Xi | 12 | DrFogh |
| 19 | **18** | Big Xi | ? Big Xi | 9 | DrFogh |
| 20 | **19** | Omicron | ? Omicron | 8 | DrFogh |
| 21 | **20** | Pi | ? Pi | 10 | DrFogh |
| 22 | **21** | Big Pi | ? Big Pi | 10 | DrFogh |
| 23 | **22** | Rho | ? Rho | 9 | DrFogh |
| 24 | **23** | Sigma1 | ? Sigma | 7 | DrFogh |
| 25 | **24** | Sigma 2 | ? Sigma2 | 7 | DrFogh |
| 26 | **25** | Big Sigma | ? Big Sigma | 12 | DrFogh |
| 27 | **26** | Tau | ? Tau | 7 | DrFogh |
| 28 | **27** | Upsilon | ? Upsilon | 9 | DrFogh |
| 29 | **28** | Big Upsilon | ? Big Upsilon | 10 | DrFogh |
| 30 | **29** | Phi | ? Phi | 11 | DrFogh |
| 31 | **30** | Big Phi | ? Big Phi | 13 | DrFogh |
| 32 | **31** | Chi | ? Chi | 17 | DrFogh |
| 33 | **32** | Psi | ? Psi | 11 | DrFogh |
| 34 | **33** | Omega | ? Omega | 10 | DrFogh |
| 35 | **34** | Big Omega | ? Big Omega | 12 | DrFogh |

---

## ?? EJEMPLOS DE USO

### Cargar Niveles Específicos:

```csharp
// ? INCORRECTO - Esto da error o carga nivel equivocado
levelManager.LoadLevel(1);  // Carga Beta, NO Alfa
levelManager.LoadLevel(5);  // Carga Big Delta, NO Delta

// ? CORRECTO
levelManager.LoadLevel(0);  // Carga Alfa (nivel 1)
levelManager.LoadLevel(4);  // Carga Delta (nivel 5)
levelManager.LoadLevel(34); // Carga Big Omega (nivel 35)
```

### Navegación Relativa:

```csharp
// Estás en nivel 5 (Delta, índice 4)
levelManager.LoadNextLevel();     // Va a nivel 6 (Big Delta, índice 5)
levelManager.LoadPreviousLevel(); // Vuelve a nivel 4 (Big Gamma, índice 3)
```

### Bucle de Todos los Niveles:

```csharp
int totalNiveles = levelManager.GetTotalLevelCount(); // 35

for (int i = 0; i < totalNiveles; i++)
{
    levelManager.LoadLevel(i);
    Debug.Log($"Cargando nivel {i + 1}: {levelManager.GetCurrentLevelName()}");
}
```

---

## ?? CÓMO VERIFICAR EL ÍNDICE ACTUAL

```csharp
// Obtener índice (0-34)
int indice = levelManager.GetCurrentLevelIndex();

// Obtener número de nivel para mostrar al usuario (1-35)
int numeroNivel = indice + 1;

// Mostrar información
Debug.Log($"Índice: {indice}, Nivel: {numeroNivel}, Nombre: {levelManager.GetCurrentLevelName()}");

// Ejemplo de salida:
// Índice: 4, Nivel: 5, Nombre: Delta
```

---

## ?? ATAJOS DE TECLADO (Ejemplo)

```csharp
void Update()
{
    // Números 1-9: Cargar niveles directos
    if (Input.GetKeyDown(KeyCode.Alpha1))
        levelManager.LoadLevel(0);  // Nivel 1
    
    if (Input.GetKeyDown(KeyCode.Alpha5))
        levelManager.LoadLevel(4);  // Nivel 5
    
    // Flechas: Navegación
    if (Input.GetKeyDown(KeyCode.RightArrow))
        levelManager.LoadNextLevel();
    
    if (Input.GetKeyDown(KeyCode.LeftArrow))
        levelManager.LoadPreviousLevel();
    
    // R: Reset
    if (Input.GetKeyDown(KeyCode.R))
        levelManager.ReloadCurrentLevel();
}
```

---

## ?? TABLA DE CONVERSIÓN RÁPIDA

| Quieres ir a... | Usa este código |
|-----------------|-----------------|
| Primer nivel (Alfa) | `LoadLevel(0)` |
| Nivel 5 (Delta) | `LoadLevel(4)` |
| Nivel 10 (Theta) | `LoadLevel(9)` |
| Nivel 15 (Big Lambda) | `LoadLevel(14)` |
| Nivel 20 (Omicron) | `LoadLevel(19)` |
| Nivel 25 (Sigma 2) | `LoadLevel(24)` |
| Nivel 30 (Phi) | `LoadLevel(29)` |
| Último nivel (Big Omega) | `LoadLevel(34)` |

---

## ? FÓRMULA MÁGICA

```
?????????????????????????????????????????
?  ÍNDICE = NÚMERO DE NIVEL - 1         ?
?  NÚMERO DE NIVEL = ÍNDICE + 1         ?
?????????????????????????????????????????
```

### Ejemplos:

```
Quiero cargar el nivel 12:
  Índice = 12 - 1 = 11
  Código: LoadLevel(11)

Estoy en índice 7:
  Nivel = 7 + 1 = 8
  Estás en: Zeta (nivel 8)
```

---

## ?? DEPURACIÓN

Si algo no funciona, imprime esta información:

```csharp
void DebugNivelActual()
{
    int idx = levelManager.GetCurrentLevelIndex();
    int num = idx + 1;
    int total = levelManager.GetTotalLevelCount();
    string nombre = levelManager.GetCurrentLevelName();
    
    Debug.Log("????????????????????????????????????");
    Debug.Log($"Índice interno:     {idx}");
    Debug.Log($"Número de nivel:    {num}");
    Debug.Log($"Nombre:             {nombre}");
    Debug.Log($"Total niveles:      {total}");
    Debug.Log($"Primer nivel:       0");
    Debug.Log($"Último nivel:       {total - 1}");
    Debug.Log("????????????????????????????????????");
}

// Salida esperada:
// ????????????????????????????????????
// Índice interno:     4
// Número de nivel:    5
// Nombre:             Delta
// Total niveles:      35
// Primer nivel:       0
// Último nivel:       34
// ????????????????????????????????????
```

---

## ? RESUMEN

```
???????????????????????????????????????
?  RECUERDA SIEMPRE:                  ?
?                                     ?
?  • Los índices van de 0 a 34       ?
?  • Los niveles van de 1 a 35       ?
?  • LoadLevel(0) es el nivel 1      ?
?  • LoadLevel(4) es el nivel 5      ?
?  • LoadLevel(34) es el nivel 35    ?
???????????????????????????????????????
```

---

**Mantén este archivo abierto como referencia rápida!** ??
