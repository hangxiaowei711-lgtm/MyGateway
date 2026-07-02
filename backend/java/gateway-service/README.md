# MyGateway - Java Spring Cloud Gateway 服务

本文档专为对 Java 不太熟悉的开发者准备，详细介绍了当前 Java 网关项目的结构、如何运行以及核心概念。

## 1. 技术栈简介

* **JDK 21**: Java 的运行环境。JDK 21 是最新的长期支持版（LTS），支持**虚拟线程（Virtual Threads）**，能以极低的内存开销处理大量并发请求，非常适合网关类应用。
* **Spring Boot 3.x**: Java 领域最流行的微服务框架。它内置了 Web 服务器（如 Tomcat/Netty），做到了“开箱即用”，省去了繁琐的配置。
* **Spring Cloud Gateway**: 基于 Spring Boot 开发的 API 网关组件。负责接收客户端的所有请求，并根据配置规则路由到后端的各个微服务中。支持路由转发、权限校验、限流等功能。
* **Maven (Maven Wrapper)**: Java 的包管理和构建工具（相当于前端/Node.js 中的 `npm` + `package.json`）。本项目使用的是 `mvnw`（Maven Wrapper），它会自动下载和使用正确的 Maven 版本，**无需你在系统中全局安装 Maven**。

---

## 2. 目录结构对照与说明

```text
gateway-service/
├── .mvn/                   # Maven Wrapper 的内部配置目录（无需关心）
├── src/                    # 核心代码目录
│   ├── main/               
│   │   ├── java/           # Java 源代码目录 (类似 Node 的 src/)
│   │   │   └── com/mygateway/gateway/
│   │   │       └── GatewayServiceApplication.java # 【主程序入口】类似于 index.js/main.ts
│   │   └── resources/      # 静态资源和配置文件目录
│   │       └── application.yml # 【核心配置】类似 .env 或 config.json，定义端口、路由等
│   └── test/               # 测试代码目录
├── target/                 # 编译后的输出目录 (类似 dist/ 或 build/，由工具自动生成)
├── mvnw                    # Linux/macOS 下的构建执行脚本
├── mvnw.cmd                # Windows 下的构建执行脚本
└── pom.xml                 # 依赖包配置文件 (完全等同于 package.json)
```

---

## 3. 如何运行项目

### 第一步：检查 Java 环境
确保你的终端能识别 Java 21，输入以下命令检查：
```bash
java -version
```
*(注：如果提示找不到命令，且你刚安装了 JDK，请尝试重新打开当前终端窗口，让新的系统环境变量生效)*

### 第二步：启动服务
在当前目录 (`backend/java/gateway-service`) 下，运行以下命令启动服务：

* **Windows 开发者** 请运行：
  ```cmd
  .\mvnw.cmd spring-boot:run
  ```
* **Linux / macOS 开发者** 请运行：
  ```bash
  ./mvnw spring-boot:run
  ```
启动成功后，网关服务将默认运行在 `http://localhost:8080`。

---

## 4. 如何构建（打包）项目

如果需要将项目打包成可以在服务器上直接运行的文件，执行：
* **Windows**: `.\mvnw.cmd clean package`
* **Linux/macOS**: `./mvnw clean package`

编译成功后，会在 `target/` 目录下生成一个类似 `gateway-service-0.0.1-SNAPSHOT.jar` 的文件。
在服务器上，只需要通过一行命令即可启动整个项目（不需要安装除 JDK 之外的任何东西）：
```bash
java -jar target/gateway-service-0.0.1-SNAPSHOT.jar
```

---

## 5. 核心配置说明 (`application.yml`)

项目最常修改的文件就是 `src/main/resources/application.yml`。当前基础配置如下：

```yaml
server:
  port: 8080 # 定义网关服务运行的端口

spring:
  application:
    name: gateway-service # 微服务的名称
  cloud:
    gateway:
      routes: # 这里是路由规则数组
        - id: example_route               # 路由的唯一ID
          uri: https://example.org        # 目标转发地址
          predicates:
            - Path=/example/**            # 匹配规则：当访问 http://localhost:8080/example/... 时，会自动转发到 https://example.org
```

**如果后续有其他的微服务（例如 Go/Node/Python 写的后端 API），只需要在这里增加 `routes` 规则，即可实现统一的 API 路由分发。**
