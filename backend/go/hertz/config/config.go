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
	Path      string `json:"path"`      
	ServiceID string `json:"serviceId"` 
	Timeout   string `json:"timeout"`   
}

// LoadConfig 模拟加载配置
func LoadConfig() (*Config, error) {
	cfg := &Config{}
	cfg.Server.Host = "0.0.0.0"
	cfg.Server.Port = 8081
	cfg.Routes = append(cfg.Routes, Route{
		ID:        "user-route-hz",
		Path:      "/api/users",
		ServiceID: "user-service",
		Timeout:   "3s",
	})
	return cfg, nil
}
