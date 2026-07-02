package main

import (
	"fmt"
	"log"

	"github.com/cloudwego/hertz/pkg/app"
	"github.com/cloudwego/hertz/pkg/app/server"
	"github.com/cloudwego/hertz/pkg/protocol/consts"
	"context"

	"mygateway/hertz/config"
	"mygateway/hertz/middleware"
	"mygateway/hertz/proxy"
)

func main() {
	// 1. 加载配置
	cfg, err := config.LoadConfig()
	if err != nil {
		log.Fatalf("Failed to load config: %v", err)
	}

	// 2. 初始化 Hertz Server
	addr := fmt.Sprintf("%s:%d", cfg.Server.Host, cfg.Server.Port)
	h := server.Default(server.WithHostPorts(addr))

	// 3. 注册全局中间件（网关核心链路规范）
	h.Use(middleware.Recovery()) // 异常恢复
	h.Use(middleware.Logger())   // 访问日志
	h.Use(middleware.RateLimit()) // 限流
	h.Use(middleware.Auth())      // 鉴权

	// 4. 注册管理端点
	h.GET("/health", func(ctx context.Context, c *app.RequestContext) {
		c.JSON(consts.StatusOK, map[string]string{"status": "ok"})
	})
	
	// 5. 注册代理路由（全匹配）
	h.Any("/api/*path", proxy.ReverseProxy(cfg.Routes))

	// 6. 启动服务
	log.Printf("Gateway (Hertz Version) is running at %s", addr)
	h.Spin()
}
