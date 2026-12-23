# Hướng dẫn làm việc với PersonalTravelPlan

## Yêu cầu và quy ước

- Đọc yêu cầu liên quan trong `FinalProject/requirements/` và áp dụng tài liệu coding convention, coding best practices trong `FinalProject/coding-convention&coding-bestpractice/` trước khi sửa code.
- Xác minh hành vi hiện tại từ source và test. Giữ kiến trúc ba lớp Controller → Service → Repository và bám đúng phạm vi tính năng đang làm.
- Viết tên, code và comment trong source bằng tiếng Anh. Trao đổi và giải thích cho người dùng bằng tiếng Việt.
- Giữ nguồn binding rõ ràng trong chữ ký controller. Dùng `[FromBody]` cho dữ liệu từ body và `[FromQuery]` cho dữ liệu từ query string khi thích hợp.

## Thiết kế và triển khai

- Ưu tiên cách triển khai đơn giản, dễ đọc và dễ sửa, đồng thời đáp ứng các yêu cầu và xử lý đúng các trường hợp cần hỗ trợ. Chọn tên rõ nghĩa, giữ mỗi hàm có trách nhiệm rõ ràng và dùng lại logic phù hợp đã có trong repo.
- Chỉ thêm helper, abstraction hoặc design pattern khi nó giải quyết một vấn đề cụ thể. Giữ diff tập trung vào tính năng được yêu cầu.
- Trước khi tự xây một cơ chế, kiểm tra repo, tính năng sẵn có của framework, thư viện và công cụ phù hợp. Có thể đọc tài liệu chính thức và source công khai trên internet để đánh giá. Nếu có giải pháp sẵn đáng dùng, trình bày lựa chọn, lợi ích và đánh đổi rồi hỏi người dùng trước khi triển khai.
- Chia việc thành các nhóm chức năng nhỏ, có điểm dừng rõ và đủ hoàn chỉnh để build, kiểm thử và review độc lập. Khi được yêu cầu lập kế hoạch hoặc audit, chỉ làm trong phạm vi đó. Sau khi bàn giao một nhóm, chờ người dùng duyệt trước khi chuyển sang nhóm tiếp theo.

## Kiểm thử và bàn giao

- Build và kiểm thử hành vi bị ảnh hưởng khi môi trường cho phép. Với thay đổi API, cập nhật hoặc chỉ rõ các request `.http` để người dùng tự thử.
- Báo ngắn gọn file và luồng cần đọc, quyết định thiết kế quan trọng, kết quả build/test đã thực sự chạy và phần còn chưa xác minh.
- Tự quản lý GitHub. Mỗi nhóm thay đổi có nhánh và commit tập trung, được push và mở PR riêng để review. Cập nhật PR hiện có cho phản hồi thuộc cùng phạm vi. Gửi link PR để người dùng tập trung duyệt code và hành vi.
- Giữ tài liệu mentor trong `FinalProject/` và cấu hình local chứa thông tin nhạy cảm ngoài các commit.
