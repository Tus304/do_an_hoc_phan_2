// Logic điều khiển Slider Banner
document.addEventListener("DOMContentLoaded", function () {
    let slideIndex = 1;
    let slideTimer;
    // Lấy tất cả các slide (các phần tử có class 'slide')
    const slides = document.getElementsByClassName("slide");

    // Kiểm tra xem có slide nào không
    if (slides.length > 0) {
        // Khởi tạo slide đầu tiên
        showSlides(slideIndex);
        // Bắt đầu tự động chuyển slide
        startAutoSlide();
    }

    // Hàm này được gọi khi người dùng click nút mũi tên
    // Nó được gán vào window để đảm bảo có thể truy cập được từ thẻ onclick="..." trong HTML
    window.changeSlide = function (n) {
        // Dừng và đặt lại timer khi người dùng can thiệp
        stopAutoSlide();
        slideIndex += n;
        showSlides(slideIndex);
        startAutoSlide(); // Thiết lập lại tự động chuyển
    }

    // Hàm hiển thị slide hiện tại
    function showSlides(n) {
        if (slides.length === 0) return;

        // Xử lý vòng lặp (nếu đi quá giới hạn, quay lại đầu hoặc cuối)
        if (n > slides.length) { slideIndex = 1 }
        if (n < 1) { slideIndex = slides.length }

        // Loại bỏ class 'active' khỏi tất cả slide
        for (let i = 0; i < slides.length; i++) {
            slides[i].classList.remove('active');
        }

        // Thêm class 'active' cho slide hiện tại
        slides[slideIndex - 1].classList.add('active');
    }

    // Hàm chuyển slide tự động
    function autoSlide() {
        slideIndex++;
        showSlides(slideIndex);
    }

    // Bắt đầu timer tự động
    function startAutoSlide() {
        // Xóa timer cũ (nếu có) và thiết lập timer mới
        clearTimeout(slideTimer);
        // Tự động chuyển sau 5 giây (5000ms)
        slideTimer = setTimeout(function () {
            autoSlide();
            startAutoSlide(); // Thiết lập lại timer cho lần chuyển tiếp theo
        }, 3000);
    }

    // Dừng timer tự động
    function stopAutoSlide() {
        clearTimeout(slideTimer);
    }
});