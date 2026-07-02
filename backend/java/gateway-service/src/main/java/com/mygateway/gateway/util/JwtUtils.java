package com.mygateway.gateway.util;

/**
 * JWT Token 工具类骨架
 */
public class JwtUtils {

    // private static final String SECRET_KEY = "your-secret-key";

    /**
     * 生成Token
     */
    public static String generateToken(String userId) {
        // TODO: 引入 jjwt 或其他库实现 Token 生成
        return "mock-token-for-" + userId;
    }

    /**
     * 校验并解析Token
     */
    public static boolean validateToken(String token) {
        // TODO: 实现Token校验和解析
        return token != null && !token.isEmpty();
    }
}
