package middleware

import (
	"context"
	"log"

	"github.com/cloudwego/hertz/pkg/app"
	"github.com/cloudwego/hertz/pkg/protocol/consts"
)

// Recovery 异常恢复中间件规范 (Hertz 版本)
func Recovery() app.HandlerFunc {
	return func(ctx context.Context, c *app.RequestContext) {
		defer func() {
			if err := recover(); err != nil {
				log.Printf("[Panic Recovered Hertz] %v", err)
				
				// 规范：返回 500
				c.JSON(consts.StatusInternalServerError, map[string]interface{}{
					"error":   "internal_error",
					"message": "Gateway internal server error",
				})
				c.Abort()
			}
		}()
		c.Next(ctx)
	}
}
