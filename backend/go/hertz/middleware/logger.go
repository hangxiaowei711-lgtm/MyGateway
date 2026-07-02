package middleware

import (
	"context"
	"log"
	"time"

	"github.com/cloudwego/hertz/pkg/app"
)

// Logger 结构化访问日志中间件规范 (Hertz 版本)
func Logger() app.HandlerFunc {
	return func(ctx context.Context, c *app.RequestContext) {
		start := time.Now()
		
		// 处理请求
		c.Next(ctx)

		duration := time.Since(start).Milliseconds()

		// Hertz 的请求和响应信息通过 RequestContext 获取
		log.Printf("[Gateway Log Hertz] method=%s path=%s status=%d duration_ms=%d client_ip=%s",
			c.Request.Method(),
			c.Request.Path(),
			c.Response.StatusCode(),
			duration,
			c.ClientIP(),
		)
	}
}
