<div align="center">

<br/>

# X1nput Enhanced

**为 PC 单机游戏带来可精细调校的 Xbox 扳机震动体验。**

Windows 10 / 11 (x64) &nbsp;·&nbsp; .NET Framework 4.8 &nbsp;·&nbsp; MIT License &nbsp;·&nbsp; 基于 [araghon007/X1nput](https://github.com/araghon007/X1nput)

<p>
  <a href="README.md">English</a> &nbsp;·&nbsp; <b>简体中文</b>
  &nbsp;&nbsp;&nbsp;|&nbsp;&nbsp;&nbsp;
  <a href="../../releases/latest">下载最新版</a> &nbsp;·&nbsp; <a href="#快速开始">快速开始</a> &nbsp;·&nbsp; <a href="#从源码编译">从源码编译</a>
</p>

<br/>

<img src="docs/zh-triggers.png" alt="X1nput Enhanced — 实时扳机响应曲线与多方案调校" width="920"/>

<br/>

</div>

## 简介

大多数 PC 移植游戏只驱动 Xbox 手柄的左右握把马达，扳机键内部独立的**脉冲扳机马达**处于闲置状态。

**X1nput Enhanced** 保留了成熟稳定的 **X1nput v3.2** 底层核心，重新设计了清晰、克制的桌面调校界面，让你直观掌控每一次扣下扳机的震动反馈。

<br/>

### 核心体验

- **实时扳机响应曲线**  
  拖动对数手感滑块时，实时展示扳机按压行程与马达输出强度的对应曲线，直观调出清脆的手枪点射后坐力，或由轻到重的弓弦、刹车渐进震感。

- **独立多方案管理**  
  开箱内置均衡的 `Default` 默认方案，可按不同游戏保存和切换专属预设。切换方案仅更新震动参数，不会覆盖你的手柄硬件设置。

- **单窗口极简交互**  
  将**游戏注入**、**扳机调校**与**手柄检测**整合在同一可自由缩放的窗口中，支持顶部一键 **中文 / EN** 实时双语切换，并用柔和的内联状态条替代频繁弹窗。

- **底层稳定性加固**  
  修复原版「重载配置」线程竞态、防止强度超过 `1.0` 引发底层数值溢出、补全句柄与内存释放、修复握把强度无法输入小数的问题，并完整支持中文方案名。

<br/>

## 界面预览

<table>
  <tr>
    <td align="center" width="50%">
      <img src="docs/zh-injection.png" alt="X1nput Enhanced — 游戏注入视图"/>
      <br/>
      <sub><b>游戏注入</b> — 启动自动扫描进程，一键注入、卸载与热重载</sub>
    </td>
    <td align="center" width="50%">
      <img src="docs/zh-devices.png" alt="X1nput Enhanced — 手柄检测视图"/>
      <br/>
      <sub><b>手柄检测</b> — 查看已连接 Xbox 手柄并发送脉冲测试震动</sub>
    </td>
  </tr>
</table>

<br/>

## 快速开始

1. **有线或 2.4G 接收器连接手柄**  
   使用带有物理扳机马达的 Xbox 原装手柄或官方授权手柄。请勿使用蓝牙连接（Windows 蓝牙协议容易丢失扳机马达震动信号）。
2. **解压到纯英文路径**  
   将 `X1nput-v3.2.1-x64.zip` 解压到不含中文字符的文件夹（例如 `C:\Tools\X1nput`）。
3. **关闭 Steam 输入**  
   在 Steam 库中右键游戏 → **属性 → 控制器** → 选择 **禁用 Steam 输入**，让游戏直接调用原生 XInput 接口。
4. **启动游戏并注入**  
   打开游戏进入主菜单，右键 `X1nputConfigurator.exe` 选择 **以管理员身份运行**，在「游戏注入」页选中游戏进程，点击 **注入游戏**。

游戏中需要微调手感时，切到 **扳机调校** 页修改滑块并点击 **保存方案**，再回 **游戏注入** 页点击 **重载配置** 即可热更新生效，无需重启游戏。

<br/>

## 调校参考

| 游戏类型 | 左扳机（`LT`） | 右扳机（`RT`） | 握把马达 | 手感特点 |
| --- | --- | --- | --- | --- |
| **第三人称射击 / 潜行** | `0.40` · 曲线 `25.0` · 双马达平均 | `1.00` · 曲线 `5.0` · 取较大值 | `0.85` / `0.85` | 点射起震干脆，长按举枪不麻手，突出右手开火主次 |
| **开放世界动作 / 骑射** | `0.60` · 曲线 `20.0` · 双马达平均 | `1.00` · 曲线 `8.0` · 取较大值 | `1.00` / `1.00` | 兼顾枪械扣击爆发力与环境氛围震感 |
| **赛车 / 竞速驾驶** | `0.80` · 曲线 `12.0` · 左马达 | `0.90` · 曲线 `12.0` · 右马达 | `1.00` / `1.00` | 油门与刹车随按压深度线性递增，层次清晰 |

<br/>

## 安全与透明说明

- **仅限单人模式** — 本工具通过向运行中的游戏进程加载 `X1nput64.dll` / `X1nput.dll` 实现扳机映射，**严禁在任何带有反作弊系统的多人联机模式中使用**。
- **不改动游戏文件** — 注入仅对当次运行生效，点击「卸载」或退出游戏即完全恢复原状。
- **关于杀毒软件提示** — 进程注入（`CreateRemoteThread`）可能触发 Windows Defender 或安全软件的启发式误报。本项目全部源码公开，可直接使用下方命令在本地编译核验。

<br/>

## 从源码编译

无需安装 Visual Studio，使用 Windows 10 / 11 系统自带的 64 位 `.NET Framework 4.8` 编译工具即可直接构建：

```powershell
& "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe" `
  "X1nputConfigurator\X1nputConfigurator.csproj" `
  /p:Configuration=Release /t:Rebuild
```

将生成的 `X1nputConfigurator\bin\Release\X1nputConfigurator.exe` 与 `X1nput.dll`、`X1nput64.dll`、`X1nputConfigurator.exe.config` 及 `X1nput.ini` 放在同一纯英文目录下即可运行。

<br/>

## 致谢与协议

- 底层核心驱动与原始设计来自 [araghon007/X1nput](https://github.com/araghon007/X1nput)（v3.2）。
- 本项目基于 [MIT License](LICENSE) 开源发布。
