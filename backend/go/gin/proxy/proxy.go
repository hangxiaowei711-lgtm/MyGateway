package proxy

import (
	"github.com/gin-gonic/gin"
	"mygateway/gin/config"
)

// ReverseProxy 返回一个 Gin Handler，用于处理动态代理转发
func ReverseProxy(routes []config.Route) gin.HandlerFunc {
	return func(c *gin.Context) {
		// 规范要求：
		// 1. 路由匹配：根据 c.Request.URL.Path 在 routes 配置中查找对应的目标服务 (ServiceID)
		//    (如果没有匹配，返回 404 route_not_found)
		// 2. 服务发现：通过 ServiceID 访问注册中心（如 Consul/Nacos）或本地配置，获取该服务的实例列表 ([]Instance)
		//    (如果服务不存在或无实例，返回 503 service_unavailable)
		// 3. 负载均衡：使用轮询 (Round-Robin) 或随机策略从实例列表中选取一个目标实例 URL
		// 4. 代理转发：使用 httputil.NewSingleHostReverseProxy 将请求转发到目标实例
		// 5. 错误处理：
		//    - 上游连接失败返回 502 bad_gateway
		//    - 上游超时返回 504 gateway_timeout
		
		/* 示例骨架 (注释说明):
		
		// 假设找到了匹配的路由
		matchedRoute := findRoute(c.Request.URL.Path, routes)
		if matchedRoute == nil {
			c.JSON(404, gin.H{"error": "route_not_found"})
			c.Abort()
			return
		}
		
		// 假设通过服务发现获取了实例 IP
		targetURL := discovery.GetNextInstance(matchedRoute.ServiceID) 
		if targetURL == "" {
			c.JSON(503, gin.H{"error": "service_unavailable"})
			c.Abort()
			return
		}

		// 创建标准库反向代理对象
		proxy := httputil.NewSingleHostReverseProxy(parsedURL)
		
		// 覆盖 Director 或 ErrorHandler 以实现网关特有的 header 添加、超时控制和错误拦截
		
		// 执行代理
		proxy.ServeHTTP(c.Writer, c.Request)
		*/
	}
}
