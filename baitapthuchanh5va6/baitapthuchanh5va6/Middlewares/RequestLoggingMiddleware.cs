using Microsoft.AspNetCore.Http;
using System;
using System.Threading.Tasks;

namespace baitapthuchanh5va6.Middlewares
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;

        // Khởi tạo Middleware
        public RequestLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        // Hàm InvokeAsync sẽ tự động chạy mỗi khi có request gửi tới website
        public async Task InvokeAsync(HttpContext context)
        {
            // CHỨC NĂNG 1: Ghi log request (Thời gian, Method, Path)
            var time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            var method = context.Request.Method;
            var path = context.Request.Path.ToString();

            Console.WriteLine($"[{time}] Method: {method} - Path: {path}");

            // CHỨC NĂNG 3: Chặn truy cập URL không hợp lệ
            if (path == "/Book/Detail/0" || path == "/Book/Detail/-1")
            {
                context.Response.StatusCode = 400; // Lỗi 400: Bad Request
                // Trả về dòng chữ thông báo và kết thúc luôn, không cho đi tiếp
                await context.Response.WriteAsync("Book id khong hop le");
                return;
            }

            // Nếu URL hợp lệ, cho phép request đi tiếp vào Controller
            await _next(context);

            // CHỨC NĂNG 2: Ghi log Status Code sau khi Controller xử lý xong và trả về
            Console.WriteLine($"Status Code: {context.Response.StatusCode}");
        }
    }
}