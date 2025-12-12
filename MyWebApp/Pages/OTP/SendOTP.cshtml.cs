using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Cryptography;

namespace MyWebApp.Pages.OTP
{
    public class SendOTP : PageModel
    {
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

        public IActionResult OnPostSend()
        {
            ModelState.Remove("UserEnteredOtp");
            ModelState.Remove("GeneratedOtp");
            ModelState.Remove("OtpExpiryTime");

            if (ModelState.IsValid)
            {
                GenerateNewOtp();
                Message = $"ส่ง OTP ไปที่อีเมล {Email} เรียบร้อยแล้ว";
                IsSuccess = true;
            }
            else
            {
                IsOtpSent = false;
            }

            return Page();
        }

        public IActionResult OnPostResend()
        {
            ModelState.Remove("GeneratedOtp");
            ModelState.Remove("UserEnteredOtp");
            ModelState.Remove("OtpExpiryTime");
            ModelState.Remove("Message");

            GenerateNewOtp();
            Message = "ส่งรหัส OTP ใหม่ให้แล้ว";
            IsSuccess = true;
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