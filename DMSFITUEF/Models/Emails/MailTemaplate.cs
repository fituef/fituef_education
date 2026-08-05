namespace DMSFITUEF.Models.Emails
{
    public class MailTemaplate
    {
        public static string ResetPasswordTemplate(
    string fullName,
    string resetPasswordUrl,
    int expireMinutes = 30)
        {
            return $@"
<div style='font-family: Arial, sans-serif; background:#f4f6f8; padding:30px;'>
    <div style='max-width:600px; margin:auto; background:#ffffff; border-radius:8px; overflow:hidden; border:1px solid #e5e7eb;'>

        <div style='background:#009688; padding:20px; color:white; text-align:center;'>
            <h2 style='margin:0;'>DMS FIT UEF</h2>
            <p style='margin:5px 0 0;'>Đặt lại mật khẩu</p>
        </div>

        <div style='padding:30px; color:#333;'>
            <p>Xin chào <b>{fullName}</b>,</p>

            <p>
                Hệ thống vừa nhận được yêu cầu đặt lại mật khẩu cho tài khoản của bạn.
            </p>

            <p style='text-align:center; margin:30px 0;'>
                <a href='{resetPasswordUrl}'
                   style='background:#009688; color:white; padding:12px 24px; 
                          text-decoration:none; border-radius:4px; font-weight:bold;'>
                    Đặt lại mật khẩu
                </a>
            </p>

            <p>
                Liên kết này sẽ hết hạn sau <b>{expireMinutes} phút</b>.
            </p>

            <p style='font-size:13px; color:#666;'>
                Nếu nút không hoạt động, vui lòng copy đường dẫn bên dưới và dán vào trình duyệt:
            </p>

            <p style='font-size:13px; word-break:break-all; color:#009688;'>
                {resetPasswordUrl}
            </p>

            <hr style='border:none; border-top:1px solid #eee; margin:25px 0;' />

            <p style='font-size:13px; color:#777;'>
                Nếu bạn không thực hiện yêu cầu này, vui lòng bỏ qua email này.
                Mật khẩu hiện tại của bạn sẽ không bị thay đổi.
            </p>

            <p>Trân trọng,<br/><b>Hệ thống DMS FIT UEF</b></p>
        </div>
    </div>
</div>";
        }
    }
}
