package com.mygateway.gateway.exception;

import com.mygateway.gateway.constant.ErrorCode;
import lombok.Getter;

/**
 * 自定义业务异常
 */
@Getter
public class CustomException extends RuntimeException {
    private final int code;

    public CustomException(ErrorCode errorCode) {
        super(errorCode.getMessage());
        this.code = errorCode.getCode();
    }
    
    public CustomException(int code, String message) {
        super(message);
        this.code = code;
    }
}
