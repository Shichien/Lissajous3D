# RLC-Lissajous3D

这是一个可独立分发的 Unity 项目，从 `F:\Project\Unity\RLC` 中抽取并整理了蔡氏电路三维李萨如模块，不依赖原始 `RLC` 工程运行。

推荐 GitHub 仓库名：

- `rlc-lissajous-3d`
- `chua-lissajous-unity`
- `unity-chua-lissajous-demo`

## 项目目标

- 独立展示蔡氏电路三维李萨如轨迹
- 同时提供二维 XY 示波器联动视图
- 保留原始 Python 求解器核心逻辑
- 适合作为 GitHub 仓库直接分发

## 抽取来源

- Unity 侧主链路来自 `Assets\Script\非线性实验脚本\蔡氏电路实验脚本\PythonSimulationController.cs`
- 三维数据生成来自 `Assets\StreamingAssets\PythonScripts\ChuaSimulator.py`
- 相机环绕控制来自 `Assets\Script\非线性实验脚本\摄像机控制脚本\CameraOrbitController.cs`

## 项目内容

- 一个可直接打开的 Unity 2022.3.17f1c1 项目
- 一个同时显示三维轨迹和二维 XY 示波器的示例场景
- 保留了原始蔡氏电路 Python 求解器
- 去掉了原工程里和旋钮、数显表、实验总场景强耦合的上游控制逻辑，换成独立的阻值输入与面板脚本

## 目录结构

- `Assets/Scenes/Lissajous3D.unity`
  演示场景
- `Assets/Scripts`
  Unity 侧控制、相机、HUD 和二维示波器脚本
- `Assets/StreamingAssets/PythonScripts/ChuaSimulator.py`
  Python 求解器
- `Assets/Documentation/Screenshots`
  项目内截图资源

## 运行要求

- Unity Editor 2022.3.17f1c1
- 本机可用的 `python`
- Python 环境中已安装 `numpy` 和 `scipy`

当前这台机器上已确认 `python`、`numpy`、`scipy` 可用。

## 快速开始

1. 克隆仓库
2. 用 Unity Hub 打开项目根目录
3. 等待 Unity 首次导入完成
4. 打开 `Assets/Scenes/Lissajous3D.unity`
5. 进入 Play 查看三维轨迹和二维 XY 示波器

## GitHub 部署说明

这个项目适合直接推送到 GitHub 仓库，仓库中应保留：

- `Assets`
- `Packages`
- `ProjectSettings`
- `.gitignore`
- `README.md`

仓库中不应提交的内容已经通过 `.gitignore` 排除：

- `Library`
- `Logs`
- `Temp`
- `UserSettings`
- Unity 自动生成的 `.csproj`
- Unity 自动生成的 `.sln`

一个典型的发布流程如下：

1. 在 GitHub 上创建新仓库，推荐仓库名使用 `rlc-lissajous-3d`
2. 本地项目根目录执行：

```bash
git remote add origin <your-github-repo-url>
git branch -M main
git push -u origin main
```

3. 推送后，GitHub 首页会直接展示本 README 和项目截图

## 可运行性说明

- Unity 场景、脚本、`meta` 文件和 `ProjectSettings` 都已经纳入仓库
- Python 求解器位于 `Assets/StreamingAssets/PythonScripts/ChuaSimulator.py`
- 只要目标机器满足 Unity 版本和 Python 依赖要求，就可以直接打开并运行
- 如果目标机器缺少 `numpy` 或 `scipy`，需要先安装依赖

## Python 依赖安装

如果目标机器的 Python 环境还没有安装依赖，可执行：

```bash
pip install numpy scipy
```

如果机器上同时存在多个 Python 版本，建议显式使用：

```bash
python -m pip install numpy scipy
```

## 使用方式

1. 用 Unity Hub 打开 `F:\Project\Unity\RLC-Lissajous3D`
2. 打开场景 `Assets\Scenes\Lissajous3D.unity`
3. 进入 Play
4. 左上角面板里可直接输入阻值并点击 `Apply`

## 打包说明

如果你要把它发给别人直接运行，可以在 Unity 中执行：

1. 打开 `File > Build Settings`
2. 确认 `Assets/Scenes/Lissajous3D.unity` 已加入 Scenes In Build
3. 选择目标平台，例如 Windows
4. 点击 `Build`

打包后请确认：

- 构建产物旁边的 `*_Data/StreamingAssets/PythonScripts/ChuaSimulator.py` 已被带出
- 目标机器可以访问 `python`

如果你希望打包后的程序在没有系统 Python 的机器上也能跑，就需要额外把 Python 运行时一起内置，这属于下一步增强，不在当前仓库默认范围内。

## 交互说明

- 鼠标右键拖动：环绕观察
- 鼠标滚轮：缩放
- `W A S D`：平移观察中心
- `Space`：向上移动
- `Shift`：向下移动
- 左右方向键：以小步长调整阻值
- `PageUp` 和 `PageDown`：以大步长调整阻值
- `R`：按当前阻值重新计算
- `Periodic-8 Preset`：切到原脚本中的周期 8 分支
- `Chaos Preset`：切到通用数值仿真分支

## 说明

- 这个独立工程聚焦李萨如模块本身，没有继续搬运 `RLC` 中的旋钮模型、实验总流程和大场景依赖。
- `Assets\StreamingAssets\PythonScripts\ChuaSimulator.py` 是按原始模块逻辑抽取过来的，保留了原来的周期 8 轨道分支和数值求解路径。
- 二维 XY 示波器显示沿用了原工程 `LineRendererBridge.cs` 的核心映射思路，但改成了更适合独立工程的简化版本。

## 项目截图

![Screenshot 1](Assets/Documentation/Screenshots/1.png)
![Screenshot 2](Assets/Documentation/Screenshots/2.png)
![Screenshot 3](Assets/Documentation/Screenshots/3.png)
