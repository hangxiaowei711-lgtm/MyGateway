package middleware

import (
	"log"
	"net/http"

	"github.com/gin-gonic/gin"
)

// Recovery 异常恢复中间件规范
func Recovery() gin.HandlerFunc {
	return func(c *gin.Context) {
		defer func() {
			if err := recover(); err != nil {
				log.Printf("[Panic Recovered] %v", err)
				
				// 规范：遇到未捕获的严重错误时，统一返回 500
				c.JSON(http.StatusInternalServerError, gin.H{
					"error":   "internal_error",
					"message": "Gateway internal server error",
				})
				c.Abort()
			}
		}()
		c.Next()
	}
}
