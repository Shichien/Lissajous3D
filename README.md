# RLC-Lissajous3D

一个可直接运行的 Unity 演示项目，用于展示蔡氏电路三维李萨如轨迹和二维 XY 示波器联动。

## 环境要求

- Unity 2022.3.17f1c1
- Python
- `numpy`
- `scipy`

安装依赖：

```bash
python -m pip install numpy scipy
```

## 快速开始

1. 用 Unity Hub 打开项目根目录
2. 打开 `Assets/Scenes/Lissajous3D.unity`
3. 进入 Play

## 主要目录

- `Assets/Scenes/Lissajous3D.unity`
- `Assets/Scripts`
- `Assets/StreamingAssets/PythonScripts/ChuaSimulator.py`

## 交互

- 鼠标拖动：旋转视角
- 鼠标滚轮：缩放
- `W A S D`：平移
- `Space`：上升
- `Shift`：下降
- `Left/Right`：小步调整阻值
- `PageUp/PageDown`：大步调整阻值
- `R`：重新计算

## GitHub 发布

推荐仓库名：

- `rlc-lissajous-3d`

首次推送：

```bash
git branch -M main
git remote add origin <your-github-repo-url>
git push -u origin main
```

## 打包

1. 打开 `File > Build Settings`
2. 确认 `Assets/Scenes/Lissajous3D.unity` 已加入 `Scenes In Build`
3. 选择目标平台并执行 `Build`

注意：

- 运行和打包都依赖 `StreamingAssets/PythonScripts/ChuaSimulator.py`
- 目标机器需要可用的 Python 环境

## 截图

![Screenshot 1](Assets/Documentation/Screenshots/1.png)
![Screenshot 2](Assets/Documentation/Screenshots/2.png)
![Screenshot 3](Assets/Documentation/Screenshots/3.png)
