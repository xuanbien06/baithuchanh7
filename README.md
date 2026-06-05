## Trả lời câu hỏi lý thuyết - Bài 7 (Middleware)

**1. Middleware trong ASP.NET Core dùng để làm gì?**
Middleware là các đoạn code (hoặc module) được xếp nối tiếp nhau thành một đường ống (pipeline). Nó được dùng để can thiệp, kiểm tra, hoặc biến đổi các Request (yêu cầu gửi lên) và Response (phản hồi trả về). Các tác vụ phổ biến bao gồm: xác thực người dùng (Authentication), kiểm tra quyền (Authorization), ghi log (Logging), xử lý lỗi cục bộ, hoặc chặn các request không hợp lệ.

**2. Middleware khác Controller ở điểm nào?**
* **Middleware:** Hoạt động ở mức hệ thống bao quát, nằm trên đường đi của luồng request. Nó xử lý các vấn đề chung (cross-cutting concerns) áp dụng cho nhiều hoặc toàn bộ các request (ví dụ: request nào cũng phải ghi log).
* **Controller:** Là điểm đến cuối cùng của luồng xử lý (nếu không bị middleware chặn). Nó tập trung vào xử lý logic nghiệp vụ cụ thể của từng tính năng (ví dụ: thêm sách, sửa sách) dựa trên dữ liệu từ Model và trả về giao diện View.

**3. Dòng lệnh `await _next(context);` có ý nghĩa gì?**
Dòng lệnh này có ý nghĩa "cấp phép" cho Request hiện tại được đi tiếp sang Middleware tiếp theo trong pipeline (hoặc đi vào Controller nếu đây là Middleware cuối cùng). Nó chia Middleware làm 2 nửa: Code viết trước dòng này sẽ chạy khi Request đi vào, và code viết sau dòng này sẽ chạy khi Response quay trở ra.

**4. Vì sao khi middleware trả về `return;` thì request không đi tiếp vào Controller?**
Trong cơ chế pipeline, nếu một Middleware không gọi `_next(context)` mà xử lý luôn Response (ví dụ gán Status Code lỗi và gọi `return;`), hiện tượng này gọi là **"đoản mạch" (Short-circuiting)**. Đường ống bị ngắt tại đó, request buộc phải quay đầu trở lại client (trình duyệt) dưới dạng response, do đó nó không bao giờ có thể chạm tới được Controller nằm ở phía sau.

**5. Nếu đặt middleware sau `app.MapControllerRoute(...)` thì có thể xảy ra vấn đề gì?**
Lệnh `app.MapControllerRoute` định tuyến request tới Controller và thường đóng vai trò là "Terminal Middleware" (Middleware điểm cuối). Nếu Controller nhận diện được URL và trả về kết quả, nó sẽ đoản mạch và quay đầu luồng chạy. Khi đó, bất kỳ Middleware nào được khai báo sau `app.MapControllerRoute` sẽ **không bao giờ được thực thi**.

**6. Nếu cần sử dụng thêm middleware khác thì viết tiếp thế nào?**
Ta chỉ cần đăng ký tiếp nó trong file `Program.cs` bằng cú pháp `app.UseMiddleware<TenMiddlewareCuaBan>();`. 
*Lưu ý:* Thứ tự khai báo các lệnh `app.Use...` từ trên xuống dưới trong `Program.cs` chính là thứ tự mà Request sẽ phải đi qua. Do đó, cần sắp xếp thứ tự các Middleware một cách hợp lý (ví dụ: Middleware xử lý lỗi phải đặt lên đầu, Middleware xác thực phải đặt trước Middleware phân quyền).
