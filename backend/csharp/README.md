# MyGateway C# 实现

C# 版本按照微服务网关规范提供两个实现：native 和 framework。

## 目录结构

```text
csharp
├── native
│   ├── MyGateway.Native.Core          # 核心领域接口 (路由、发现、负载均衡抽象)
│   ├── MyGateway.Native.Infrastructure # 基础设施实现 (HttpClient代理、静态发现实现)
│   ├── MyGateway.Native.Host          # 运行宿主 (中间件组装)
│   └── MyGateway.Native.Tests         # 测试工程
├── framework
│   ├── MyGateway.Yarp.Extensions      # YARP 功能扩展层
│   └── MyGateway.Yarp.Host            # YARP 运行宿主
└── MyGateway.CSharp.slnx
```

## 实现版本

| 版本 | 工程 | 说明 |
|---|---|---|
| native | `native\MyGateway.Native.Host` | 使用 ASP.NET Core Minimal API，采用 Core/Infrastructure 模块化架构，手动实现服务发现、轮询负载均衡和代理核心引擎 |
| framework | `framework\MyGateway.Yarp.Host` | 基于微软官方 YARP 构建生产级扩展骨架，实现动态路由、服务发现与反向代理 |

## 启动

native 版本：

```powershell
dotnet run --project native\MyGateway.Native.Host
```

framework 版本：

```powershell
dotnet run --project framework\MyGateway.Yarp.Host
```

## 测试

```powershell
dotnet test MyGateway.CSharp.slnx
```

## 学习重点

- native 版本适合理解微服务网关底层机制：路由匹配、服务发现、实例选择、错误响应和代理转发。
- framework 版本适合理解 .NET 生态工程实践：YARP 配置模型、cluster/destination、负载均衡策略和中间件集成。

