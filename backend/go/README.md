# MyGateway - Go 版本实现

本项目是 MyGateway 的 Go 语言实现版本，旨在展示如何使用 Go 生态中最热门的 Web 框架来构建微服务网关。

由于我们在这一版关注生态框架的对比与网关链路骨架，因此跳过了 Native 版本的实现，转而提供了基于 **Gin** 和 **Hertz** 两个著名框架的实现基座。

## 目录结构

```text
backend/go
├── gin             # 基于 Gin 框架实现的网关骨架
│   ├── config      # 统一定义配置语义
│   ├── middleware  # 核心中间件规范 (Logger, Recovery, Auth, RateLimit)
│   ├── proxy       # 结合标准库 httputil.ReverseProxy 实现的反向代理
│   ├── go.mod      
│   └── main.go     # 入口文件
└── hertz           # 基于 Hertz 框架实现的网关骨架
    ├── config      # 配置同上
    ├── middleware  # Hertz 的中间件规范
    ├── proxy       # 基于 hertz-contrib/reverseproxy 实现的反向代理
    ├── go.mod      
    └── main.go     # 入口文件
```

## 设计与规范说明

两套框架都采用了完全一致的分层骨架，以**中间件驱动**的方式实现了网关的核心链路规范。

1. **异常恢复 (Recovery)**: 在最外层捕获任何未处理的 panic，防止网关进程崩溃，并统一返回 500 状态码。
2. **访问日志 (Logger)**: 在真正处理请求前后记录时间差，提取方法、路径、状态码和耗时。
3. **限流熔断 (RateLimit)**: 对恶意流量进行拦截并返回 429。
4. **身份鉴权 (Auth)**: 从请求头中提取 Token，校验后中止请求 (401) 或将用户信息继续向下游传递。
5. **反向代理 (Proxy)**:
   - 解析目标路由。
   - 触发服务发现获取目标实例列表。
   - 执行负载均衡算法。
   - 使用框架或标准库的 Proxy 组件进行流量转发。

*(注：当前版本侧重于架构规范与骨架搭建，业务层面的 Token 解析、分布式限流器及服务发现组件的对接已通过注释占位详细说明。)*

## 框架对比 (Gin vs Hertz)

### 1. Gin
- **特点**: Go 语言中最流行、生态最成熟的 HTTP 框架。
- **中间件机制**: 基于 `gin.Context` 和 `c.Next()` 的洋葱模型，非常经典且易于理解。
- **代理能力**: Gin 本身不直接提供 Reverse Proxy，通常结合标准库的 `httputil.NewSingleHostReverseProxy` 一起使用。

### 2. Hertz (CloudWeGo)
- **特点**: 由字节跳动开源，专为高并发微服务场景打造，底层网络基于 netpoll，性能极高。
- **中间件机制**: 同样采用类似 Gin 的洋葱模型 (`app.RequestContext`)，迁移成本低。
- **代理能力**: Hertz 生态提供了专门的 `github.com/hertz-contrib/reverseproxy` 包，为网关反向代理场景进行了深度性能优化，非常适合打造企业级微服务网关。

## 如何运行

进入对应的目录，下载依赖后运行：

```bash
# 运行 Gin 版本
cd gin
go mod tidy
go run main.go

# 运行 Hertz 版本
cd hertz
go mod tidy
go run main.go
```
