# myTetris - Documentação Técnica

## 📋 Visão Geral do Projeto

**myTetris** é uma implementação do clássico jogo Tetris em Unity, desenvolvido com C#, ShaderLab e HLSL. O projeto apresenta mecânicas completas de gameplay incluindo rotação de peças, detecção de colisões, sistema de pontuação e visualização de peças fantasma.

---

## 📦 Estrutura do Projeto

### Linguagens Utilizadas
- **ShaderLab**: 68.3% - Shaders gráficos e efeitos visuais
- **C#**: 17.6% - Lógica principal do jogo
- **HLSL**: 14.1% - Vertex/Fragment shaders de baixo nível

### Diretórios Principais
```
Assets/
├── Scripts/              # Código-fonte C#
│   ├── Board.cs         # Gerenciamento do tabuleiro
│   ├── Piece.cs         # Lógica das peças Tetris
│   ├── Ghost.cs         # Visualização de posição fantasma
│   ├── ScoreManager.cs  # Sistema de pontuação
│   └── Data.cs          # Dados estáticos (células, rotação)
└── [Outros Assets]      # Materiais, texturas, cenas
```

---

## 🎮 Classes Principais

### `Board.cs`
**Responsabilidade**: Gerenciar o estado do tabuleiro e validação de posições

#### Propriedades
| Propriedade | Tipo | Descrição |
|-------------|------|-----------|
| `tilemap` | `Tilemap` | Referência ao Tilemap onde as peças são renderizadas |
| `currentPiece` | `Piece` | Peça atualmente em movimento |
| `tetrominoes` | `TetrominoData[]` | Array com dados de todos os tipos de Tetromino |
| `boardSize` | `Vector2Int` | Dimensões do tabuleiro (largura, altura) |
| `Bounds` | `RectInt` | Limites do tabuleiro (read-only) |

#### Métodos Principais

```csharp
/**
 * Gera uma nova peça no tabuleiro a partir do índice nextPieceIndex.
 * Se a posição de spawn não for válida, o jogo termina (Game Over).
 * 
 * @return void
 */
public void GeneratePiece()

/**
 * Atualiza a próxima peça a ser gerada.
 * Remove visualmente a peça anterior e renderiza a nova aleatoriamente.
 * 
 * @return void
 */
public void UpdateNextPiece()

/**
 * Define (renderiza) uma peça no Tilemap do tabuleiro.
 * 
 * @param piece - A peça a ser renderizada
 * @return void
 */
public void Set(Piece piece)

/**
 * Remove uma peça do Tilemap, limpando suas células.
 * 
 * @param piece - A peça a ser removida
 * @return void
 */
public void Clear(Piece piece)

/**
 * Valida se a posição é válida para a peça.
 * Verifica limites do tabuleiro e colisões com peças já colocadas.
 * 
 * @param piece - Peça a validar
 * @param position - Posição a testar (Vector3Int)
 * @return boolean - true se posição válida, false caso contrário
 */
public bool IsValidPosition(Piece piece, Vector3Int position)

/**
 * Obtém a geometria de um Tetromino específico pelo seu tipo.
 * 
 * @param tetromino - Tipo do Tetromino (enum)
 * @return Vector2Int[] - Array de coordenadas das células
 */
public Vector2Int[] GetCells(Tetromino tetromino)
```

---

### `Piece.cs`
**Responsabilidade**: Gerenciar movimento, rotação e travamento de peças individuais

#### Propriedades
| Propriedade | Tipo | Descrição |
|-------------|------|-----------|
| `board` | `Board` | Referência ao tabuleiro (read-only) |
| `data` | `TetrominoData` | Dados do tipo de Tetromino (read-only) |
| `cells` | `Vector3Int[]` | Posições relativas das 4 células (read-only) |
| `position` | `Vector3Int` | Posição absoluta da peça (read-only) |
| `rotationIndex` | `int` | Índice de rotação atual (0-3) (read-only) |
| `stepDelay` | `float` | Intervalo de descida automática (padrão: 1.0s) |
| `moveDelay` | `float` | Intervalo de resposta de movimento (padrão: 0.15s) |
| `lockDelay` | `float` | Tempo antes de travar a peça (padrão: 0.25s) |

#### Métodos Principais

```csharp
/**
 * Inicializa uma peça com dados específicos e posição.
 * Deve ser chamado antes de usar a peça.
 * 
 * @param board - Referência ao tabuleiro
 * @param position - Posição inicial (Vector3Int)
 * @param data - Dados do Tetromino
 * @return void
 */
public void Initialize(Board board, Vector3Int position, TetrominoData data)

/**
 * Move a peça em uma direção se a posição for válida.
 * Reseta o lockTime para evitar travamento prematuro.
 * 
 * @param translation - Direção do movimento (Vector2Int)
 * @return void
 * @internal Chamado por: Step(), e manipuladores de entrada
 */
private void Move(Vector2Int translation)

/**
 * Rotaciona a peça em uma direção com testes de wall kick.
 * 
 * @param direction - Direção: 1 para horário, -1 para anti-horário
 * @return void
 * @internal Utiliza ApplyRotationMatrix() e TestWallKicks()
 */
private void Rotate(int direction)

/**
 * Dropa a peça instantaneamente até o fundo ou até uma colisão.
 * Ignora delays de movimento e travamento.
 * 
 * @return void
 */
private void HardDrop()

/**
 * Trava a peça na posição atual e gera uma nova peça.
 * 
 * @return void
 */
private void Lock()

/**
 * Descida de um passo (chamado a cada stepDelay).
 * Tenta mover para baixo e trava se não conseguir.
 * 
 * @return void
 * @internal Chamado automaticamente pelo timer stepTime
 */
private void Step()
```

#### Controles de Entrada
| Tecla | Ação |
|-------|------|
| `A` | Mover esquerda |
| `D` | Mover direita |
| `S` | Descida rápida (soft drop) |
| `Q` | Rotação anti-horária |
| `E` | Rotação horária |
| `ESPAÇO` | Hard drop (descida instantânea) |

---

### `Ghost.cs`
**Responsabilidade**: Renderizar a posição fantasma da peça (preview de onde ela cairá)

#### Propriedades
| Propriedade | Tipo | Descrição |
|-------------|------|-----------|
| `tile` | `Tile` | Tile visual para renderizar o fantasma |
| `board` | `Board` | Referência ao tabuleiro |
| `piece` | `Piece` | Referência à peça atual |
| `tilemap` | `Tilemap` | Tilemap exclusivo para o fantasma (read-only) |
| `cells` | `Vector3Int[]` | Células do fantasma (read-only) |
| `position` | `Vector3Int` | Posição do fantasma (read-only) |

#### Métodos Principais

```csharp
/**
 * Limpa todas as células do fantasma do Tilemap.
 * 
 * @return void
 */
public void ClearGhost()

/**
 * Copia as células da peça atual para o fantasma.
 * 
 * @return void
 */
public void CopyGhost()

/**
 * Calcula a posição final da peça se fazer hard drop.
 * Simula a queda até encontrar uma colisão.
 * 
 * @return void
 */
public void DropGhost()

/**
 * Renderiza o fantasma no Tilemap na posição calculada.
 * 
 * @return void
 */
public void SetGhost()
```

---

### `ScoreManager.cs`
**Responsabilidade**: Gerenciar pontuação, recordes e persistência de dados

#### Propriedades
| Propriedade | Tipo | Descrição |
|-------------|------|-----------|
| `instance` | `ScoreManager` | Singleton estático da classe |
| `scoreText` | `TextMeshProUGUI` | Componente UI da pontuação atual |
| `highScoreText` | `TextMeshProUGUI` | Componente UI do recorde |

#### Métodos Principais

```csharp
/**
 * Adiciona pontos ao score baseado no número de linhas completas.
 * Atualiza UI e salva recorde em PlayerPrefs se necessário.
 * 
 * Tabela de Pontuação:
 * - 1 linha: 50 pontos
 * - 2 linhas: 100 pontos
 * - 3 linhas: 250 pontos
 * - 4 linhas (Tetris): 500 pontos
 * - +4 linhas: 200 pontos × número de linhas
 * 
 * @param lines - Número de linhas completas
 * @return void
 */
public void AddScore(int lines)
```

---

### `Data.cs`
**Responsabilidade**: Armazenar dados estáticos (Tetrominoes, matrizes de rotação, wall kicks)

#### Propriedades Estáticas

```csharp
/**
 * Cosseno de 90 graus para matriz de rotação.
 */
public static readonly float cos

/**
 * Seno de 90 graus para matriz de rotação.
 */
public static readonly float sin

/**
 * Matriz de rotação 2x2 em formato de array [cos, sin, -sin, cos].
 */
public static readonly float[] RotationMatrix

/**
 * Dicionário contendo as células de cada tipo de Tetromino.
 * Mapeiam coordenadas relativas para cada um dos 7 tipos.
 * 
 * Tipos: I, J, L, O, S, T, Z
 */
public static readonly Dictionary<Tetromino, Vector2Int[]> Cells

/**
 * Matriz de wall kicks para a peça I.
 * Define tentativas de ajuste de posição quando há colisão em rotação.
 * Formato: [estado_rotação][tentativa] = (dx, dy)
 */
private static readonly Vector2Int[,] WallKicksI
```

---

## 🔄 Fluxo de Jogo

```
┌─────────────────────────────────────┐
│  Inicialização (Start)              │
│  - Carrega Tetrominoes              │
│  - Gera primeira peça               │
│  - Renderiza próxima peça           │
└────────────────┬────────────────────┘
                 │
         ┌───────▼──────────┐
         │  Loop Principa   │
         │  (Update)        │
         └───────┬──────────┘
                 │
    ┌────────────┼────────────┐
    │            │            │
    ▼            ▼            ▼
Entrada     Movimento      Ghost
  de        de Peça        Update
Teclado                      │
    │            │            │
    └────────────┼────────────┘
                 │
         ┌───────▼──────────┐
         │ Validar Posição  │
         │ IsValidPosition()│
         └───────┬──────────┘
                 │
         ┌───────▼──────────┐
         │  Peça Travada?   │
         └───────┬──────────┘
             Sim │ Não
                 │ ▼
            ┌────┴──────────┐
            │ GeneratePiece()│
            │ UpdateScore()  │
            │ CheckLines()   │
            └────────────────┘
```

---

## 🎨 Tipos de Dados Importantes

### Enum: `Tetromino`
```csharp
public enum Tetromino
{
    I,  // Linha (cyan)
    J,  // J invertido (blue)
    L,  // L (orange)
    O,  // Quadrado (yellow)
    S,  // S (green)
    T,  // T (purple)
    Z   // Z (red)
}
```

### Struct: `TetrominoData`
```csharp
public struct TetrominoData
{
    public Tetromino type;        // Tipo de Tetromino
    public Vector2Int[] cells;    // Células da peça
    public Tile tile;             // Tile visual
}
```

---

## 🔧 Configuração e Personalização

### Ajuste de Dificuldade
Modifique as propriedades públicas da classe `Piece` para alterar a velocidade:

```csharp
public float stepDelay = 1f;      // Reduzir para acelerar descida automática
public float moveDelay = 0.15f;   // Reduzir para movimento mais responsivo
public float lockDelay = 0.25f;   // Aumentar para dar mais tempo antes de travar
```

### Configuração do Tabuleiro
No Editor Unity, ajuste em `Board`:
- **boardSize**: Dimensões do tabuleiro (padrão: 10×20)
- **Tetrominoes**: Array com os dados de cada Tetromino
- **spawn/nxtPieceSpawnPosition**: Posições de aparecimento

---

## 🐛 Tratamento de Erros

### Mensagens de Debug
- `"Tilemap not found in children."` - Tilemap não encontrado na hierarquia
- `"Game Over"` - Nova peça não cabe na posição de spawn
- `"Cleared piece from board"` - Peça removida do tabuleiro

---

## 💾 Persistência de Dados

### PlayerPrefs
- **"HighScore"**: Armazena o recorde do jogador localmente
  ```csharp
  PlayerPrefs.SetInt("HighScore", highScore);
  PlayerPrefs.GetInt("HighScore", 0);  // Padrão: 0
  ```

---

## 🎯 Versão Mínima Requerida
- **Unity**: 2022.3+
- **TextMesh Pro**: Incluído no projeto

---

## 📝 Notas de Desenvolvimento

### Padrões Utilizados
1. **Singleton Pattern**: `ScoreManager` usa instância estática
2. **Component Pattern**: Aproveitamento de `MonoBehaviour` do Unity
3. **MVC-like**: Separação entre dados (`Data`), lógica (`Board`, `Piece`) e visualização

### Pontos de Melhoria Futuros
- Implementar sons e efeitos visuais
- Sistema de níveis com progressão de dificuldade
- Animações de eliminação de linhas
- Modo multiplayer/competitivo
- Sistema de temas/skins de peças
- Replay/demonstração automática

---

## 📄 Licença
Projeto acadêmico/pessoal. Consulte o repositório para detalhes.

---

**Última atualização**: Dezembro 2025  
**Desenvolvedor**: thinito
