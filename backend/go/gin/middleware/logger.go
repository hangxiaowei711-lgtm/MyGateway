package middleware

import (
	"log"
	"time"

	"github.com/gin-gonic/gin"
)

// Logger 结构化访问日志中间件规范
func Logger() gin.HandlerFunc {
	return func(c *gin.Context) {
		start := time.Now()
		
		// 处理请求
		c.Next()

		duration := time.Since(start).Milliseconds()

		// 规范：网关必须记录 method, path, status, duration 等信息
		// 实际项目中推荐使用 zap 或 logrus 等结构化日志库，并支持配置采样率。
		log.Printf("[Gateway Log] method=%s path=%s status=%d duration_ms=%d client_ip=%s",
			c.Request.Method,
			c.Request.URL.Path,
			c.Writer.Status(),
			duration,
			c.ClientIP(),
		)
	}
}
