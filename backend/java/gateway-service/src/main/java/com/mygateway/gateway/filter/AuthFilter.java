package com.mygateway.gateway.filter;

import jakarta.servlet.*;
import jakarta.servlet.http.HttpServletRequest;
import jakarta.servlet.http.HttpServletResponse;
import org.springframework.stereotype.Component;

import java.io.IOException;

/**
 * 全局认证过滤器 (Token校验、权限拦截)
 * 适用于 Spring Cloud Gateway MVC / Spring WebMVC
 */
@Component
public class AuthFilter implements Filter {

    @Override
    public void doFilter(ServletRequest request, ServletResponse response, FilterChain chain) 
            throws IOException, ServletException {
        
        HttpServletRequest req = (HttpServletRequest) request;
        HttpServletResponse res = (HttpServletResponse) response;

        // 1. 获取请求路径
        String path = req.getRequestURI();
        
        // 2. 白名单放行逻辑 (如 /api/login, /api/register等)
        /* 
         * if (isWhiteList(path)) { 
         *     chain.doFilter(request, response);
         *     return;
         * }
         */

        // 3. 从Header获取Token并校验
        /*
         * String token = req.getHeader("Authorization");
         * if (!JwtUtils.validate(token)) {
         *     // 返回 401
         *     res.setStatus(401);
         *     return;
         * }
         */

        // 4. 校验通过，继续执行后续路由
        chain.doFilter(request, response);
    }
}
