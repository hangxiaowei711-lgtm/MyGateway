package main

import (
	"fmt"
	"log"

	"github.com/gin-gonic/gin"
	
	"mygateway/gin/config"
	"mygateway/gin/middleware"
	"mygateway/gin/proxy"
)

func main() {
	// 1. 加载配置
	cfg, err := config.LoadConfig()
	if err != nil {
		log.Fatalf("Failed to load config: %v", err)
	}

	// 2. 初始化 Gin 引擎 (不使用默认的 logger 和 recovery)
	r := gin.New()

	// 3. 注册全局中间件（网关核心链路规范）
	r.Use(middleware.Recovery()) // 异常恢复要在最外层
	r.Use(middleware.Logger())   // 记录所有请求的访问日志
	r.Use(middleware.RateLimit()) // 流量控制
	r.Use(middleware.Auth())      // 统一鉴权

	// 4. 注册管理端点
	r.GET("/health", func(c *gin.Context) {
		c.JSON(200, gin.H{"status": "ok"})
	})
	
	// 5. 注册代理路由（全匹配）
	// 将所有 /api/* 的请求交给 Proxy 组件处理
	r.Any("/api/*filepath", proxy.ReverseProxy(cfg.Routes))

	// 6. 启动服务
	addr := fmt.Sprintf("%s:%d", cfg.Server.Host, cfg.Server.Port)
	log.Printf("Gateway (Gin Version) is running at %s", addr)
	if err := r.Run(addr); err != nil {
		log.Fatalf("Server exited with error: %v", err)
	}
}
