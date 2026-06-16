# 合成大西瓜小游戏开发文档

版本：0.1  
项目路径：`E:\unity\MergeWatermelon`  
Unity 版本：`6000.0.51f1`  
项目类型：Unity 2D / URP 2D / 竖屏休闲物理合成游戏

## 1. 项目目标

制作一款类似经典“合成大西瓜”的 2D 小游戏。玩家控制水果从顶部落下，相同等级的水果碰撞后合成为更高等级水果，持续获得分数；当水果堆叠超过警戒线并保持一段时间后游戏结束。

本项目的协作目标是：

- 由 Codex 生成主要代码、配置结构、基础美术资源和开发说明。
- 用户只需要在 Unity 中完成拖 UI、挂脚本、绑定引用、点击运行测试等轻量操作。
- 第一版优先做出完整可玩的核心循环，再逐步增强美术、音效、特效和手感。

## 2. 当前项目基线

当前工程是一个干净的 Unity 6 2D URP 模板项目。

- 当前场景：`Assets/Scenes/SampleScene.unity`
- 当前场景对象：
  - `Main Camera`
  - `Global Light 2D`
- 当前自定义脚本：无
- 当前自定义美术：无
- 当前输入系统：Unity 模板默认 `InputSystem_Actions.inputactions`
- 当前渲染管线：URP 2D Renderer

这意味着后续可以按完整小游戏结构从零搭建，不需要兼容历史代码。

## 3. 游戏定位

### 3.1 核心体验

- 单局 1 到 5 分钟。
- 操作极简：鼠标或手指左右移动落点，点击或松手释放水果。
- 反馈明确：碰撞、合成、得分、连锁合成、失败线。
- 视觉风格轻松可爱，水果轮廓清晰，等级差异明显。

### 3.2 目标平台

第一版按以下优先级制作：

1. Unity Editor / Windows Standalone 测试
2. WebGL 或 PC 小窗口发布
3. 手机竖屏适配

第一版建议使用竖屏画布比例：

- 设计分辨率：`1080 x 1920`
- Canvas 模式：`Screen Space - Overlay`
- Camera：正交相机，竖屏可视区域覆盖游戏容器

## 4. 核心玩法规则

### 4.1 基本流程

1. 游戏开始后生成一个待投放水果。
2. 玩家控制水果在顶部横向移动。
3. 玩家点击或按键释放水果。
4. 水果受 2D 物理影响下落、滚动、碰撞。
5. 两个相同等级水果碰撞后合成下一等级水果。
6. 合成获得分数，并播放合成特效。
7. 顶部继续生成下一个水果。
8. 当水果堆叠超过失败线并持续一段时间，游戏结束。
9. 游戏结束后显示得分、最高分、重新开始按钮。

### 4.2 水果等级

第一版规划 11 个等级：

| 等级 | 名称 | 建议半径 | 分数 |
| --- | --- | ---: | ---: |
| 0 | 樱桃 | 0.28 | 1 |
| 1 | 草莓 | 0.34 | 3 |
| 2 | 葡萄 | 0.42 | 6 |
| 3 | 橘子 | 0.52 | 10 |
| 4 | 柠檬 | 0.62 | 15 |
| 5 | 猕猴桃 | 0.74 | 21 |
| 6 | 桃子 | 0.88 | 28 |
| 7 | 苹果 | 1.04 | 36 |
| 8 | 菠萝 | 1.22 | 45 |
| 9 | 哈密瓜 | 1.42 | 55 |
| 10 | 西瓜 | 1.66 | 66 |

说明：

- 初始投放只随机等级 `0` 到 `4`。
- 等级 `10` 是最高级，两个西瓜碰撞不再升级，可只产生特效和额外分数。
- 半径、分数、贴图都应由数据配置控制，避免写死在逻辑里。

### 4.3 合成规则

合成触发条件：

- 两个水果都有 `Fruit` 脚本。
- 两个水果等级相同。
- 两个水果都未处于合成锁定状态。
- 游戏状态为 `Playing`。

合成位置：

- 新水果生成在两个水果位置的中点。

合成处理：

1. 锁定两个旧水果，防止同一帧重复合成。
2. 销毁旧水果。
3. 在中点生成下一等级水果。
4. 给新水果轻微向上的冲量，让合成有弹性。
5. 增加分数。
6. 播放粒子、缩放、音效。

### 4.4 失败规则

失败线位于容器顶部附近，例如世界坐标 `y = 3.6`。

规则：

- 水果进入静止或半静止状态后，如果其顶部超过失败线，开始计时。
- 如果持续超过失败线 `2.0` 秒，判定游戏结束。
- 正在下落或刚合成弹起的水果可以有短暂宽限，避免误判。

第一版可以简化为：

- 任意水果中心点超过失败线并持续 `2.0` 秒即失败。

## 5. 场景结构设计

建议将正式场景命名为：

`Assets/Scenes/MainScene.unity`

第一版场景层级建议：

```text
MainScene
├── Main Camera
├── Global Light 2D
├── GameRoot
│   ├── GameManager
│   ├── FruitSpawner
│   ├── MergeController
│   ├── Board
│   │   ├── LeftWall
│   │   ├── RightWall
│   │   ├── BottomWall
│   │   └── DangerLine
│   ├── FruitContainer
│   └── EffectsContainer
└── Canvas
    ├── TopHud
    │   ├── ScoreText
    │   ├── BestScoreText
    │   └── NextFruitPreview
    ├── ControlHint
    ├── PauseButton
    └── GameOverPanel
        ├── FinalScoreText
        ├── BestScoreText
        └── RestartButton
```

### 5.1 物理边界

`Board` 下使用 2D Collider 搭出容器：

- `LeftWall`：BoxCollider2D
- `RightWall`：BoxCollider2D
- `BottomWall`：BoxCollider2D

建议初始世界坐标：

| 对象 | Position | Scale |
| --- | --- | --- |
| LeftWall | `(-3.2, -0.6, 0)` | `(0.25, 9.2, 1)` |
| RightWall | `(3.2, -0.6, 0)` | `(0.25, 9.2, 1)` |
| BottomWall | `(0, -5.0, 0)` | `(6.7, 0.25, 1)` |
| DangerLine | `(0, 3.55, 0)` | `(6.0, 0.04, 1)` |

实际数值可在测试手感时微调。

## 6. 项目目录规划

后续建议新增以下目录：

```text
Assets
├── Art
│   ├── Backgrounds
│   ├── Fruits
│   ├── UI
│   └── Effects
├── Audio
│   ├── SFX
│   └── Music
├── Materials
├── Prefabs
│   ├── Fruits
│   ├── UI
│   └── Effects
├── Scenes
├── Scripts
│   ├── Config
│   ├── Core
│   ├── Gameplay
│   ├── UI
│   └── Utilities
└── ScriptableObjects
    └── Fruit
```

## 7. 脚本设计

### 7.1 核心脚本列表

| 脚本 | 路径 | 职责 |
| --- | --- | --- |
| `GameManager.cs` | `Assets/Scripts/Core` | 管理游戏状态、分数、开始、结束、重开 |
| `Fruit.cs` | `Assets/Scripts/Gameplay` | 单个水果的等级、碰撞、合成状态、物理引用 |
| `FruitSpawner.cs` | `Assets/Scripts/Gameplay` | 控制顶部待投放水果、输入移动、释放水果、下一个水果 |
| `MergeController.cs` | `Assets/Scripts/Gameplay` | 统一处理水果合成，避免重复触发 |
| `FruitConfig.cs` | `Assets/Scripts/Config` | ScriptableObject，保存所有水果等级配置 |
| `FruitDefinition.cs` | `Assets/Scripts/Config` | 单个水果等级的数据结构 |
| `GameUI.cs` | `Assets/Scripts/UI` | 更新分数、最高分、下一水果、游戏结束面板 |
| `DangerLine.cs` | `Assets/Scripts/Gameplay` | 检测失败线和失败倒计时 |
| `SimpleAudioPlayer.cs` | `Assets/Scripts/Utilities` | 播放按钮、投放、合成、失败音效 |
| `CameraFitter.cs` | `Assets/Scripts/Utilities` | 根据竖屏比例调整正交相机尺寸，可选 |

### 7.2 GameManager

职责：

- 保存当前状态：`Ready`、`Playing`、`GameOver`
- 保存当前分数和最高分
- 启动游戏
- 结束游戏
- 重开当前场景
- 向 UI 广播分数变化

公开字段建议：

```csharp
public FruitSpawner fruitSpawner;
public GameUI gameUI;
public DangerLine dangerLine;
public int score;
public int bestScore;
```

建议事件：

```csharp
public event Action<int> ScoreChanged;
public event Action<int, int> GameEnded;
```

### 7.3 Fruit

职责：

- 记录水果等级。
- 持有 `Rigidbody2D`、`CircleCollider2D`、`SpriteRenderer`。
- 在碰撞时通知 `MergeController`。
- 提供合成锁，防止重复合成。

关键字段：

```csharp
public int Level { get; private set; }
public bool IsMerging { get; private set; }
public Rigidbody2D Body { get; private set; }
```

### 7.4 FruitSpawner

职责：

- 在顶部生成待投放水果。
- 读取鼠标或触摸位置。
- 限制待投放水果在容器左右边界内移动。
- 玩家点击后释放水果。
- 生成下一颗水果预览数据。
- 投放后进入短冷却，避免连续误触。

公开字段建议：

```csharp
public FruitConfig fruitConfig;
public Transform spawnRoot;
public Transform fruitContainer;
public float spawnY = 4.25f;
public float minX = -2.7f;
public float maxX = 2.7f;
public float dropCooldown = 0.45f;
public int maxInitialLevel = 4;
```

### 7.5 MergeController

职责：

- 接收两个水果的合成请求。
- 校验是否可以合成。
- 创建下一等级水果。
- 增加分数。
- 播放合成特效。
- 处理最高等级水果的特殊情况。

需要注意：

- 合成请求可能由两个水果同时触发，必须有锁。
- 旧水果销毁前应先读取位置和等级。
- 新水果建议继承两个旧水果速度的平均值，再加一点向上冲量。

### 7.6 FruitConfig

使用 ScriptableObject 管理水果数据，方便 Inspector 配置。

建议字段：

```csharp
[CreateAssetMenu(menuName = "Merge Watermelon/Fruit Config")]
public class FruitConfig : ScriptableObject
{
    public Fruit fruitPrefab;
    public List<FruitDefinition> fruits;
}
```

### 7.7 FruitDefinition

建议字段：

```csharp
[Serializable]
public class FruitDefinition
{
    public string displayName;
    public Sprite sprite;
    public Color tint = Color.white;
    public float radius = 0.5f;
    public float mass = 1f;
    public int score = 1;
}
```

## 8. Prefab 设计

### 8.1 通用水果 Prefab

路径：

`Assets/Prefabs/Fruits/Fruit.prefab`

组件：

- `Transform`
- `SpriteRenderer`
- `Rigidbody2D`
- `CircleCollider2D`
- `Fruit`

Rigidbody2D 建议：

- Body Type：Dynamic
- Gravity Scale：`1`
- Collision Detection：Continuous
- Interpolate：Interpolate
- Linear Drag：`0.05`
- Angular Drag：`0.05`

CircleCollider2D：

- Radius 由 `FruitDefinition.radius` 初始化
- Physics Material 2D 可设置轻微弹性和摩擦

### 8.2 边界 Prefab

可以先不做 Prefab，直接在场景中创建 BoxCollider2D。

如果做 Prefab：

`Assets/Prefabs/Board/Board.prefab`

## 9. UI 设计

### 9.1 HUD

顶部 HUD 显示：

- 当前分数
- 最高分
- 下一颗水果预览
- 暂停或重开按钮

### 9.2 游戏结束面板

显示：

- 本局分数
- 最高分
- 重新开始按钮

### 9.3 UI 脚本绑定

`GameUI` 建议绑定：

```csharp
public TMP_Text scoreText;
public TMP_Text bestScoreText;
public TMP_Text finalScoreText;
public Image nextFruitImage;
public GameObject gameOverPanel;
public Button restartButton;
```

说明：

- 建议使用 TextMeshPro。
- 如果第一版想更简单，也可以使用 Unity UI 的普通 `Text`，但 TextMeshPro 显示效果更好。

## 10. 美术资源规划

### 10.1 风格

第一版美术建议：

- 2D 卡通水果
- 透明背景 PNG
- 轮廓清晰，方便小尺寸识别
- 色彩明亮，但不同等级区分明显
- 水果尽量接近圆形，方便 CircleCollider2D 表现

### 10.2 需要生成的图片资源

水果贴图：

```text
Assets/Art/Fruits/fruit_00_cherry.png
Assets/Art/Fruits/fruit_01_strawberry.png
Assets/Art/Fruits/fruit_02_grape.png
Assets/Art/Fruits/fruit_03_orange.png
Assets/Art/Fruits/fruit_04_lemon.png
Assets/Art/Fruits/fruit_05_kiwi.png
Assets/Art/Fruits/fruit_06_peach.png
Assets/Art/Fruits/fruit_07_apple.png
Assets/Art/Fruits/fruit_08_pineapple.png
Assets/Art/Fruits/fruit_09_melon.png
Assets/Art/Fruits/fruit_10_watermelon.png
```

UI 和背景：

```text
Assets/Art/Backgrounds/bg_game.png
Assets/Art/UI/panel_gameover.png
Assets/Art/UI/icon_restart.png
Assets/Art/UI/icon_pause.png
Assets/Art/Effects/merge_pop.png
```

### 10.3 图片导入设置建议

水果 PNG：

- Texture Type：Sprite (2D and UI)
- Sprite Mode：Single
- Pixels Per Unit：`256`
- Mesh Type：Full Rect
- Compression：None 或 High Quality
- Filter Mode：Bilinear

UI PNG：

- Texture Type：Sprite (2D and UI)
- Pixels Per Unit：`100`

## 11. 音效规划

第一版可以先不做音效，但预留脚本字段。

后续音效：

- 投放水果：`drop.wav`
- 合成成功：`merge.wav`
- 按钮点击：`click.wav`
- 游戏结束：`game_over.wav`
- 背景音乐：轻松循环音乐

## 12. 用户需要手动完成的 Unity 操作

后续我生成代码和资源后，用户主要需要做这些操作。

### 12.1 导入和刷新

1. 回到 Unity Editor。
2. 等待 Unity 自动刷新脚本。
3. 如果有编译报错，复制 Console 报错给 Codex 修复。

### 12.2 创建 FruitConfig

1. 在 `Assets/ScriptableObjects/Fruit` 下右键。
2. 选择 `Create > Merge Watermelon > Fruit Config`。
3. 命名为 `FruitConfig.asset`。
4. 将 `Fruit.prefab` 拖到 `fruitPrefab` 字段。
5. 按等级添加 11 个 `FruitDefinition`。
6. 将对应水果 Sprite 拖入每个定义。

### 12.3 创建 Fruit Prefab

1. 创建空物体，命名 `Fruit`。
2. 添加 `SpriteRenderer`。
3. 添加 `Rigidbody2D`。
4. 添加 `CircleCollider2D`。
5. 添加 `Fruit` 脚本。
6. 拖入 `Assets/Prefabs/Fruits` 变成 Prefab。
7. 删除场景中的临时对象。

### 12.4 搭建 MainScene

1. 复制 `SampleScene` 或新建 `MainScene`。
2. 创建 `GameRoot`。
3. 创建并摆放 `Board`、左右墙、底部墙、失败线。
4. 创建 `FruitContainer` 和 `EffectsContainer`。
5. 在 `GameRoot` 下添加 `GameManager`、`FruitSpawner`、`MergeController`、`DangerLine`。
6. 创建 Canvas UI，并挂 `GameUI`。
7. 将脚本字段全部拖拽绑定。
8. 点击 Play 测试。

### 12.5 构建设置

1. 打开 `File > Build Profiles` 或 `Build Settings`。
2. 添加 `Assets/Scenes/MainScene.unity`。
3. 将 `MainScene` 放在第一个。
4. 移除或禁用 `SampleScene`。

## 13. 推荐开发里程碑

### M1：核心代码闭环

目标：

- 可以投放水果。
- 水果可以物理碰撞。
- 同级水果可以合成。
- 分数可以增加。
- 可以游戏结束和重新开始。

验收：

- Play 后可连续投放。
- 合成不会重复触发。
- 分数显示正确。
- 失败后无法继续投放。

### M2：基础美术和 UI

目标：

- 11 个水果 Sprite 全部接入。
- 背景、容器、按钮、分数 UI 基本完成。
- 下一颗水果预览可用。

验收：

- 所有水果等级视觉可区分。
- UI 不遮挡游戏区域。
- 竖屏画面比例合理。

### M3：手感调优

目标：

- 调整水果半径、质量、弹性和摩擦。
- 调整生成频率和失败判定。
- 优化合成冲量和连锁合成体验。

验收：

- 水果不容易异常穿透。
- 不会过早或过晚失败。
- 合成反馈清楚。

### M4：特效和音效

目标：

- 合成粒子或缩放动画。
- 投放、合成、失败音效。
- 简单背景音乐。

验收：

- 反馈有趣但不影响性能。
- 音量适中。

### M5：发布准备

目标：

- 适配目标分辨率。
- 清理无用资源。
- 设置图标、包名、版本号。
- 构建 Windows 或 WebGL 包。

## 14. 测试清单

### 14.1 功能测试

- 点击 Play 后进入游戏。
- 水果跟随鼠标或触摸横向移动。
- 点击后水果下落。
- 投放冷却生效。
- 相同等级水果碰撞后合成。
- 不同等级水果不会合成。
- 最高等级水果不会越界升级。
- 分数增加正确。
- 下一水果预览正确刷新。
- 游戏结束面板显示。
- 重新开始按钮可用。

### 14.2 物理测试

- 水果不会穿过左右墙。
- 水果不会穿过底部。
- 连续合成不会报错。
- 大水果不会把小水果挤出容器。
- 合成瞬间不会产生多个重复水果。

### 14.3 UI 测试

- 分数文本不被遮挡。
- 游戏结束面板居中。
- 按钮可点击。
- 竖屏和较窄窗口下布局可接受。

## 15. 风险和处理方案

### 15.1 重复合成

风险：

- 两个水果在同一帧互相触发碰撞，导致生成多个新水果。

方案：

- `Fruit` 增加 `IsMerging`。
- `MergeController` 在合成前统一锁定两个水果。

### 15.2 物理穿透

风险：

- 水果速度高或帧率波动时穿墙。

方案：

- Rigidbody2D 使用 Continuous。
- 控制合成冲量不要过大。
- 墙体厚度不要太薄。

### 15.3 失败判定误触

风险：

- 新生成水果或合成弹起瞬间越过失败线，过早结束。

方案：

- 使用持续计时。
- 对刚生成或刚合成水果设置短暂豁免时间。

### 15.4 美术和碰撞不匹配

风险：

- 水果图片非圆形，CircleCollider2D 看起来不贴合。

方案：

- 第一版水果尽量设计为圆形。
- 后续可为特殊水果使用 PolygonCollider2D，但不建议第一版引入复杂度。

## 16. 后续可扩展功能

- 连击系统：短时间内连续合成获得额外分数。
- 震屏和粒子增强。
- 排行榜。
- 每日挑战。
- 道具：摇晃、消除、升级、炸弹。
- 皮肤系统：水果、动物、星球等主题。
- 移动端广告和激励复活。

## 17. 下一步执行计划

推荐下一步由 Codex 生成：

1. `Assets/Scripts` 下的完整核心 C# 脚本。
2. `Assets/Art/Fruits` 下的第一版水果 PNG。
3. `Assets/Materials` 下的物理材质。
4. 一个手动搭建场景的清单，或进一步生成 Unity Editor 自动搭建脚本。

如果希望尽量减少手动拖拽，后续可以额外生成一个 Editor 工具：

`Tools > Merge Watermelon > Build Main Scene`

它可以自动创建 `MainScene`、边界、GameRoot、Canvas、Prefab 和大部分引用。这样用户只需要打开菜单、检查场景、点击 Play。
