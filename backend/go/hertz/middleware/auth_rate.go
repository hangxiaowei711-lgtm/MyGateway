package middleware

import (
	"context"
	"github.com/cloudwego/hertz/pkg/app"
)

// Auth 鉴权中间件规范 (Hertz 版本 - 占位)
func Auth() app.HandlerFunc {
	return func(ctx context.Context, c *app.RequestContext) {
		// 规范要求：同 Gin 版本
		// 在 Hertz 中获取 Header：c.Request.Header.Get("Authorization")
		// 拦截请求：c.AbortWithStatusJSON(401, ...)
		// 传递信息：c.Set("user_id", "123") 并在转发时使用 RequestContext 处理
		c.Next(ctx)
	}
}

// RateLimit 限流中间件规范 (Hertz 版本 - 占位)
func RateLimit() app.HandlerFunc {
	return func(ctx context.Context, c *app.RequestContext) {
		// 规范要求：基于路由或 IP 进行请求频率控制
		// Hertz 生态有现成的 bbr 熔断和各种 rate limit 中间件可以使用
		c.Next(ctx)
	}
}
