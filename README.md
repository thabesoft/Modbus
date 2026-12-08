# Modbus

## 功能码

| 功能码 | 名称 | 说明 |
| :-: | :-: | :-: |
| 0x01 | Read Coils | 读线圈 |
| 0x02 | Read Discrete Inputs | 读离散输入 |
| 0x03 | Read Holding Registers | 读保持寄存器 |
| 0x04 | Read Input Registers | 读输入寄存器 |
| 0x05 | Write Single Coil | 写单个线圈 |
| 0x06 | Write Single Register | 写单个寄存器 |
| 0x07 | Read Exception Status | 读异常状态（串行链路常用） |
| 0x08 | Diagnostics | 诊断 |
| 0x0B | Get Comm Event Counter | 获取通信事件计数器 |
| 0x0C | Get Comm Event Log | 获取通信事件日志 |
| 0x0F | Write Multiple Coils | 写多个线圈 |
| 0x10 | Write Multiple Registers | 写多个寄存器 |
| 0x11 | Report Server ID | 报告从站标识 |
| 0x14 | Read File Record | 读文件记录 |
| 0x15 | Write File Record | 写文件记录 |
| 0x16 | Mask Write Register | 掩码写寄存器 |
| 0x17 | Read/Write Multiple Registers | 读写多个寄存器 |
| 0x18 | Read FIFO Queue | 读 FIFO 队列 |

## 异常码

| 异常码 | 名称 | 说明 |
| ---- | ---- | ---- |
| 0x01 | Illegal Function | 非法功能码，从站不支持该功能 |
| 0x02 | Illegal Data Address | 非法数据地址，地址超出范围 |
| 0x03 | Illegal Data Value | 非法数据值，请求内数值不合法 |
| 0x04 | Slave Device Failure | 从站设备故障，执行时出错 |
| 0x05 | Acknowledge | 确认，需要较长时间处理（后台执行） |
| 0x06 | Slave Device Busy | 从站忙，请稍后重试 |
| 0x07 | Negative Acknowledge | 否定确认，从站无法执行程序 |
| 0x08 | Memory Parity Error | 内存奇偶校验错误 |
| 0x0A | Gateway Path Unavailable | 网关路径不可达 |
| 0x0B | Gateway Target Device Failed To Respond | 网关目标设备无响应 |

## 协议组成

### TcpAdu - Tcp报文
| 字段 | 长度 | 说明 |
| ---- | ---- | ---- |
| 事务Id | 2(Bytes) | 请求标识，应答原样带回，用于匹配请求与响应 |
| 协议 Id | 2(Bytes) | Modbus TCP 固定为 `0x0000` |
| 长度 | 2(Bytes) | 后续字节长度：从站Id + PDU 的总字节数 |
| 从站 Id | 1(Bytes) | 从站单元标识 |
| PDU | N(Bytes) | Modbus 协议数据单元 |

---

### PDU - 协议数据单元

#### 异常响应

| 字段 | 长度 | 说明 |
| ---- | ---- | ---- |
| 功能码（+0x80） | 1(Bytes) | 原功能码最高位置 1 |
| 异常码 | 1(Bytes) | Modbus 异常代码 |

---

#### 读取请求（01 / 02 / 03 / 04）

| 字段 | 长度 | 说明 |
| ---- | ---- | ---- |
| 功能码 | 1(Bytes) | 0x01 读线圈<br>0x02 读离散输入<br>0x03 读保持寄存器<br>0x04 读输入寄存器 |
| 起始地址 | 2(Bytes) | 目标起始地址 |
| 数量 | 2(Bytes) | 读取点数 / 寄存器数量 |

---

#### 读取响应

| 字段 | 长度 | 说明 |
| ---- | ---- | ---- |
| 功能码 | 1(Bytes) | 0x01 读线圈<br>0x02 读离散输入<br>0x03 读保持寄存器<br>0x04 读输入寄存器 |
| 字节计数 | 1(Bytes) | 后续数据字节长度 |
| 数据 | N(Bytes) | 位包 / 寄存器原始数据 |

---

#### 写入单值请求

| 字段 | 长度 | 说明 |
| ---- | ---- | ---- |
| 功能码 | 1(Bytes) | 0x05 写单个线圈<br>0x06 写单个寄存器 |
| 地址 | 2(Bytes) | 线圈 / 寄存器地址 |
| 写入值 | 2(Bytes) | 线圈：0xFF00 开 / 0x0000 关；寄存器：目标值 |

---

#### 写入单值响应

| 字段 | 长度 | 说明 |
| ---- | ---- | ---- |
| 功能码 | 1(Bytes) | 0x05 写单个线圈<br>0x06 写单个寄存器 |
| 地址 | 2(Bytes) | 回显请求地址 |
| 写入的值 | 2(Bytes) | 回显请求写入值 |

---

#### 写入多值

| 字段 | 长度 | 说明 |
| ---- | ---- | ---- |
| 功能码 | 1(Bytes) | 0x0F 写多个线圈<br>0x10 写多个寄存器 |
| 起始地址 | 2(Bytes) | 起始线圈 / 寄存器地址 |
| 数量 | 2(Bytes) | 线圈数量 / 寄存器数量 |
| 字节计数 | 1(Bytes) | 后面数据段字节数 |
| 数据 | N(Bytes) | 线圈位包 / 寄存器批量数据 |

---

#### 写入多值响应

| 字段 | 长度 | 说明 |
| ---- | ---- | ---- |
| 功能码 | 1(Bytes) | 0x0F 写多个线圈<br>0x10 写多个寄存器 |
| 起始地址 | 2(Bytes) | 回显请求起始地址 |
| 写入数据数量 | 2(Bytes) | 回显请求数量 |