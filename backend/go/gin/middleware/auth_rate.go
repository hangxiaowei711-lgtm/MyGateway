package middleware

import (
	"github.com/gin-gonic/gin"
)

// Auth 鉴权中间件规范 (占位)
func Auth() gin.HandlerFunc {
	return func(c *gin.Context) {
		// 规范要求：
		// 1. 提取 Token：从 Authorization 头提取 JWT 或 API Key
		// 2. 校验：验证签名与有效期
		// 3. 拦截：如果失败，调用 c.AbortWithStatusJSON(401, ...) 截断请求
		// 4. 信息传递：将解析后的 userID 存入 c.Set()，并在反向代理时写入上游请求头
		c.Next()
	}
}

// RateLimit 限流中间件规范 (占位)
func RateLimit() gin.HandlerFunc {
	return func(c *gin.Context) {
		// 规范要求：
		// 1. 维度：支持按 IP、路由 ID、或 Header 中的信息进行限流
		// 2. 算法：常用令牌桶或漏桶算法，或结合 Redis 的滑动窗口实现分布式限流
		// 3. 拦截：如果超过阈值，返回 429 Too Many Requests
		// 4. 指标：限流拒绝的请求应当记录到 Metrics 中
		c.Next()
	}
}
