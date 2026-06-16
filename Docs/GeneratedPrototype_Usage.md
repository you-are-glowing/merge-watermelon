# 第一版原型使用说明

本轮已生成核心脚本、水果图片和 Unity Editor 自动搭建工具。

## 1. 在 Unity 中生成可玩场景

1. 回到 Unity Editor，等待脚本编译完成。
2. 点击菜单：`Tools > Merge Watermelon > Build Playable Prototype`
3. 等待工具生成资源和场景。
4. 打开 `Assets/Scenes/MainScene.unity`。
5. 点击 Play。

## 2. 操作方式

- 鼠标左右移动：控制顶部水果落点。
- 鼠标左键点击：释放当前水果。
- 相同水果碰撞：合成为下一级水果。
- 水果超过红色警戒线并持续约 2 秒：游戏结束。
- 游戏结束面板点击 `Restart`：重开。

## 3. 已生成内容

代码：

```text
Assets/Scripts/Config
Assets/Scripts/Core
Assets/Scripts/Gameplay
Assets/Scripts/UI
Assets/Scripts/Utilities
Assets/Scripts/Editor/MergeWatermelonBuilder.cs
```

美术：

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
Assets/Art/Fruits/generated_fruit_spritesheet_chromakey.png
Assets/Art/Backgrounds/bg_game_generated.png
Assets/Art/UI/square_soft.png
```

自动生成工具会继续创建：

```text
Assets/Scenes/MainScene.unity
Assets/ScriptableObjects/Fruit/FruitConfig.asset
Assets/Prefabs/Fruits/Fruit.prefab
Assets/Prefabs/Effects/MergePopEffect.prefab
Assets/Materials/FruitPhysics.physicsMaterial2D
```

## 4. 如果出现编译报错

复制 Unity Console 中第一条红色错误给 Codex。优先复制包含文件名、行号和错误码的那一行。

常见报错来源：

- Unity 版本中的 2D 物理 API 名称变化。
- URP 2D Light API 名称变化。
- UI/EventSystem 模块尚未刷新完成。

## 5. 后续调优入口

运行后可以优先调这些参数：

- `FruitSpawner`：`spawnY`、`minX`、`maxX`、`dropCooldown`
- `MainScene/Board`：当前容器是紧凑版，左右墙在 `x = ±2.55`，底板 `y = -4`，失败线 `y = 2.45`。
- `DangerLine`：`triggerSeconds`
- `FruitConfig`：每个水果的 `radius`、`colliderRadiusScale`、`colliderOffsetRatio`、`mass`、`score`。`radius` 表示果肉主体半径；`colliderRadiusScale` 表示果肉主体在贴图外框中的比例，叶子和柄不参与碰撞。
- `FruitPhysics`：`friction`、`bounciness`
- `Fruit.cs`：`DefaultBodyRadiusScale` 是没有配置单独主体比例时的默认值；`MaxColliderLocalRadius = 0.52` 会限制大水果的本地碰撞圆半径，减少空气墙。
