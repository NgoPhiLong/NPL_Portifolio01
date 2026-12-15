namespace NPL_Portifolio01.Services;

/// <summary>Interface labels (buttons, headings…) in English and Vietnamese. Personal content lives in wwwroot/data/portfolio.json.</summary>
public static class UiText
{
    private static readonly Dictionary<string, (string En, string Vi)> Strings = new()
    {
        ["nav.home"] = ("Home", "Trang chủ"),
        ["nav.about"] = ("About", "Giới thiệu"),
        ["nav.skills"] = ("Skills", "Kỹ năng"),
        ["nav.experience"] = ("Experience", "Kinh nghiệm"),
        ["nav.projects"] = ("Projects", "Dự án"),
        ["nav.contact"] = ("Contact", "Liên hệ"),
        ["nav.primary"] = ("Main navigation", "Điều hướng chính"),
        ["nav.skip"] = ("Skip to content", "Bỏ qua đến nội dung"),
        ["nav.open"] = ("Open menu", "Mở menu"),
        ["nav.close"] = ("Close menu", "Đóng menu"),
        ["lang.switch"] = ("Chuyển sang tiếng Việt", "Switch to English"),
        ["theme.light"] = ("Switch to light theme", "Chuyển sang giao diện sáng"),
        ["theme.dark"] = ("Switch to dark theme", "Chuyển sang giao diện tối"),
        ["social"] = ("Social links", "Mạng xã hội"),

        ["hero.greeting"] = ("Hi there, I'm", "Xin chào, tôi là"),
        ["hero.viewWork"] = ("View projects", "Xem dự án"),
        ["hero.contact"] = ("Get in touch", "Liên hệ"),
        ["hero.cv"] = ("Download CV", "Tải CV"),
        ["hero.scroll"] = ("Scroll down", "Cuộn xuống"),

        ["about.title"] = ("About me", "Về tôi"),
        ["about.subtitle"] = ("Where design data meets automation — and how I help project teams build better.", "Nơi dữ liệu thiết kế gặp tự động hóa — và cách tôi giúp đội ngũ dự án xây dựng tốt hơn."),

        ["skills.title"] = ("Skills & tools", "Kỹ năng & công cụ"),
        ["skills.subtitle"] = ("The BIM platforms, scripting tools and standards I use every day.", "Các nền tảng BIM, công cụ lập trình và tiêu chuẩn tôi sử dụng hằng ngày."),
        ["skills.toolbox"] = ("Also in my toolbox", "Công cụ khác tôi sử dụng"),
        ["skills.level.expert"] = ("Expert", "Chuyên sâu"),
        ["skills.level.advanced"] = ("Advanced", "Nâng cao"),
        ["skills.level.intermediate"] = ("Intermediate", "Khá"),
        ["skills.level.familiar"] = ("Familiar", "Cơ bản"),

        ["experience.title"] = ("Experience & education", "Kinh nghiệm & học vấn"),
        ["experience.subtitle"] = ("Projects, teams and training that shaped how I work.", "Những dự án, đội ngũ và quá trình đào tạo đã định hình cách tôi làm việc."),
        ["experience.work"] = ("Work", "Công việc"),
        ["experience.education"] = ("Education", "Học vấn"),

        ["projects.title"] = ("Selected projects", "Dự án tiêu biểu"),
        ["projects.subtitle"] = ("Coordination work and automation tools from recent projects. Open a card to see the details.", "Công việc điều phối và các công cụ tự động hóa từ những dự án gần đây. Mở từng thẻ để xem chi tiết."),
        ["projects.all"] = ("All", "Tất cả"),
        ["projects.filter"] = ("Filter projects", "Lọc dự án"),
        ["projects.details"] = ("View details", "Xem chi tiết"),
        ["projects.code"] = ("Source code", "Mã nguồn"),
        ["projects.demo"] = ("Live demo", "Bản demo"),
        ["projects.pdf"] = ("View full drawing set (PDF)", "Xem bộ bản vẽ đầy đủ (PDF)"),
        ["projects.gallery"] = ("Drawings", "Bản vẽ"),
        ["projects.highlights"] = ("Highlights", "Điểm nổi bật"),
        ["projects.tech"] = ("Tools & tech", "Công cụ & công nghệ"),
        ["projects.featured"] = ("Featured", "Nổi bật"),
        ["projects.close"] = ("Close", "Đóng"),

        ["contact.title"] = ("Let's build better, together", "Cùng nhau xây dựng tốt hơn"),
        ["contact.subtitle"] = ("Need BIM coordination, a Revit add-in or a smarter workflow? My inbox is always open.", "Bạn cần điều phối BIM, một add-in cho Revit hay một quy trình làm việc thông minh hơn? Hộp thư của tôi luôn rộng mở."),
        ["contact.email"] = ("Email", "Email"),
        ["contact.phone"] = ("Phone", "Điện thoại"),
        ["contact.location"] = ("Location", "Địa điểm"),
        ["contact.copy"] = ("Copy email address", "Sao chép địa chỉ email"),
        ["contact.copied"] = ("Copied!", "Đã sao chép!"),
        ["contact.form.title"] = ("Send me a message", "Gửi lời nhắn cho tôi"),
        ["contact.form.name"] = ("Your name", "Họ và tên"),
        ["contact.form.email"] = ("Your email", "Email của bạn"),
        ["contact.form.message"] = ("Message", "Lời nhắn"),
        ["contact.form.namePlaceholder"] = ("Jane Doe", "Nguyễn Văn A"),
        ["contact.form.messagePlaceholder"] = ("Tell me a little about your project…", "Hãy chia sẻ đôi chút về dự án của bạn…"),
        ["contact.form.send"] = ("Send message", "Gửi lời nhắn"),
        ["contact.form.sending"] = ("Sending…", "Đang gửi…"),
        ["contact.form.sent"] = ("Thank you! Your message has been sent.", "Cảm ơn bạn! Lời nhắn đã được gửi."),
        ["contact.form.opened"] = ("Opening your email app…", "Đang mở ứng dụng email của bạn…"),
        ["contact.form.error"] = ("Something went wrong. Please email me directly.", "Đã có lỗi xảy ra. Vui lòng gửi email trực tiếp cho tôi."),
        ["contact.form.required"] = ("Please fill in every field.", "Vui lòng điền đầy đủ các trường."),
        ["contact.form.invalidEmail"] = ("Please enter a valid email address.", "Vui lòng nhập địa chỉ email hợp lệ."),
        ["contact.form.mailtoNote"] = ("Your email app will open with the message pre-filled.", "Ứng dụng email sẽ mở với nội dung đã được điền sẵn."),

        ["footer.rights"] = ("All rights reserved.", "Bảo lưu mọi quyền."),
        ["footer.built"] = ("Built with Blazor WebAssembly · Hosted on GitHub Pages", "Xây dựng bằng Blazor WebAssembly · Triển khai trên GitHub Pages"),
        ["footer.top"] = ("Back to top", "Lên đầu trang"),

        ["notfound.title"] = ("Page not found", "Không tìm thấy trang"),
        ["notfound.text"] = ("The page you're looking for doesn't exist or has been moved.", "Trang bạn đang tìm không tồn tại hoặc đã được di chuyển."),
        ["notfound.home"] = ("Back to home", "Về trang chủ"),

        ["error.title"] = ("Couldn't load the portfolio content", "Không thể tải nội dung portfolio"),
        ["error.text"] = ("Check that wwwroot/data/portfolio.json exists and contains valid JSON.", "Hãy kiểm tra file wwwroot/data/portfolio.json có tồn tại và đúng định dạng JSON."),
        ["error.reload"] = ("Reload", "Tải lại"),
    };

    public static string Get(string key, string language) =>
        Strings.TryGetValue(key, out var text) ? (language == "vi" ? text.Vi : text.En) : key;
}
