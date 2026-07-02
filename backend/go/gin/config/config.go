package config

// Config 定义了网关的基础配置语义
type Config struct {
	Server struct {
		Host string `json:"host"`
		Port int    `json:"port"`
	} `json:"server"`

	Routes []Route `json:"routes"`
}

// Route 定义了单个路由的匹配和目标规则
type Route struct {
	ID        string `json:"id"`
	Path      string `json:"path"`      // 路由前缀匹配，例如 /api/v1
	ServiceID string `json:"serviceId"` // 目标服务ID
	Timeout   string `json:"timeout"`   // 超时时间，例如 "5s"
}

// LoadConfig 模拟加载配置
func LoadConfig() (*Config, error) {
	// 实际开发中可以使用 viper 解析 yaml/json/toml
	cfg := &Config{}
	cfg.Server.Host = "0.0.0.0"
	cfg.Server.Port = 8080
	cfg.Routes = append(cfg.Routes, Route{
		ID:        "user-route",
		Path:      "/api/users",
		ServiceID: "user-service",
		Timeout:   "3s",
	})
	return cfg, nil
}
