using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Cryptography;
using MyWebApp.Services;

namespace MyWebApp.Pages.OTP
{
    public class SendOTP : PageModel
    {
        private readonly EmailService _emailService;
        private readonly ILogger<SendOTP> _logger;

        public SendOTP(EmailService emailService, ILogger<SendOTP> logger)
        {
            _emailService = emailService;
            _logger = logger;
        }

        [BindProperty, Required(ErrorMessage = "กรุณากรอกอีเมล"), EmailAddress(ErrorMessage = "รูปแบบอีเมลไม่ถูกต้อง")]
        public string Email { get; set; } = "";

        [BindProperty]
        public string GeneratedOtp { get; set; } = "";

        [BindProperty]
        public DateTime OtpExpiryTime { get; set; }

        [BindProperty, Required(ErrorMessage = "กรุณากรอก OTP ที่ได้รับทางอีเมล")]
        public string UserEnteredOtp { get; set; } = "";

        [BindProperty]
        public bool IsOtpSent { get; set; } = false;

        public string Message { get; set; } = "";
        public bool IsSuccess { get; set; }
        public string ErrorMessage { get; set; } = "";

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostSendAsync()
        {
            ModelState.Remove("UserEnteredOtp");
            ModelState.Remove("GeneratedOtp");
            ModelState.Remove("OtpExpiryTime");

            if (ModelState.IsValid)
            {
                GenerateNewOtp();
                
                var emailSent = await _emailService.SendOtpEmailAsync(Email, GeneratedOtp);
                
                if (emailSent)
                {
                    Message = $"ส่ง OTP ไปที่อีเมล {Email} เรียบร้อยแล้ว กรุณาตรวจสอบอีเมลของคุณ";
                    IsSuccess = true;
                }
                else
                {
                    Message = "เกิดข้อผิดพลาดในการส่งอีเมล กรุณาลองใหม่อีกครั้ง";
                    IsSuccess = false;
                    IsOtpSent = false;
                    GeneratedOtp = "";
                }
            }
            else
            {
                IsOtpSent = false;
            }

            return Page();
        }

        public async Task<IActionResult> OnPostResendAsync()
        {
            ModelState.Remove("GeneratedOtp");
            ModelState.Remove("UserEnteredOtp");
            ModelState.Remove("OtpExpiryTime");
            ModelState.Remove("Message");

            GenerateNewOtp();
            
            var emailSent = await _emailService.SendOtpEmailAsync(Email, GeneratedOtp);
            
            if (emailSent)
            {
                Message = "ส่งรหัส OTP ใหม่ไปที่อีเมลของคุณแล้ว กรุณาตรวจสอบอีเมล";
                IsSuccess = true;
            }
            else
            {
                Message = "เกิดข้อผิดพลาดในการส่งอีเมล กรุณาลองใหม่อีกครั้ง";
                IsSuccess = false;
                IsOtpSent = false;
                GeneratedOtp = "";
            }
            
            return Page();
        }

        private void GenerateNewOtp()
        {
            GeneratedOtp = RandomNumberGenerator.GetInt32(0, 1000000).ToString("D6");
            OtpExpiryTime = DateTime.Now.AddSeconds(30);

            IsOtpSent = true;
        }

        public IActionResult OnPostVerify()
        {
            ModelState.Remove("Email");
            ModelState.Remove("IsOtpSent");
            ModelState.Remove("GeneratedOtp");
            ModelState.Remove("OtpExpiryTime");

            if (string.IsNullOrEmpty(GeneratedOtp))
            {
                ResetState();
                Message = "Session หมดอายุ กรุณาเริ่มใหม่";
                IsSuccess = false;
                return Page();
            }

            if (DateTime.Now > OtpExpiryTime)
            {
                IsOtpSent = true;
                IsSuccess = false;
                Message = "รหัส OTP หมดอายุแล้ว! กรุณากดขอรหัสใหม่";
                UserEnteredOtp = "";
                return Page();
            }

            if (!ModelState.IsValid)
            {
                IsOtpSent = true;
                return Page();
            }

            if (UserEnteredOtp == GeneratedOtp)
            {
                Message = "ถูกต้อง! ยืนยันตัวตนสำเร็จ";
                IsSuccess = true;
                ResetState();
            }
            else
            {
                Message = "รหัส OTP ไม่ถูกต้อง";
                IsSuccess = false;
                IsOtpSent = true;
                UserEnteredOtp = "";
            }

            return Page();
        }

        private void ResetState()
        {
            IsOtpSent = false;
            GeneratedOtp = "";
            UserEnteredOtp = "";
            OtpExpiryTime = DateTime.MinValue;
        }
    }
}