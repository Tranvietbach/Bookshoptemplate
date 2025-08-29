using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;
using BookShopSqlServer.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MimeKit;
using Newtonsoft.Json.Linq;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace BookShopSqlServer.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private const string SecretKey = "YourSuperSecureKeyMustBeAtLeast32Characters!"; // Giữ bí mật
        private const string Issuer = "yourapp.com";
        private const string Audience = "yourapp.com";

        private readonly ApplicationDbContext _context;

        private readonly PasswordHasher<User> _passwordHasher;
        private readonly string _uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");
        //public IActionResult VerifyToken([FromBody] VerifyToken token)

        [HttpPost("uploadimageinputcomment")]
        public async Task<IActionResult> UploadImage([FromBody] UploadImageInputComment fileComment)
        {


            try
            {
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecretKey));
                var tokenHandler = new JwtSecurityTokenHandler();

                // Kiểm tra tính hợp lệ của token
                var claimsPrincipal = tokenHandler.ValidateToken(fileComment.Token, new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = "yourapp.com",
                    ValidAudience = "yourapp.com",
                    IssuerSigningKey = key,
                    ValidateLifetime = true
                }, out SecurityToken validatedToken);
                //var tokenluu = new Token
                //{
                //    token_string = token,  // Giả sử trường trong lớp Token là TokenString
                //    user_id = user.id,
                //};
                //_context.Token.Add(tokenluu);
                // Lấy UserID và Username từ claims
                var userId = claimsPrincipal.FindFirst("UserID")?.Value;
                var username = claimsPrincipal.FindFirst("Username")?.Value;
                var imageUrl = "";
                if (fileComment == null || string.IsNullOrEmpty(fileComment.FileBase64))
                {

                }
                else {
                    string base64Data = fileComment.FileBase64;
                    if (base64Data.Contains(","))
                    {
                        base64Data = base64Data.Split(',')[1];
                    }

                    // Kiểm tra Base64 hợp lệ trước khi giải mã
                    if (!IsValidBase64(base64Data))
                        return BadRequest("Dữ liệu Base64 không hợp lệ!");

                    // Kiểm tra và tạo thư mục lưu ảnh
                    if (!Directory.Exists(_uploadPath))
                    {
                        Directory.CreateDirectory(_uploadPath);
                    }

                    // Xác định phần mở rộng file (chỉ cho phép định dạng ảnh)
                    string extension = Path.GetExtension(fileComment.FileName)?.ToLower();
                    if (string.IsNullOrEmpty(extension) || !IsValidImageExtension(extension))
                        return BadRequest("Định dạng file không hợp lệ! Chỉ chấp nhận JPG, PNG, GIF.");

                    // Tạo tên file duy nhất
                    var fileName = $"{Guid.NewGuid()}{extension}";
                    var filePath = Path.Combine(_uploadPath, fileName);

                    // Chuyển Base64 về dạng byte và lưu file
                    var fileBytes = Convert.FromBase64String(base64Data);
                    await System.IO.File.WriteAllBytesAsync(filePath, fileBytes);
                    imageUrl = $"{Request.Scheme}://{Request.Host}/images/{fileName}";
                }
                    // Loại bỏ tiền tố nếu có

                // Trả về URL của ảnh đã tải lên
                var comment = new Comment
                {
                    rating = fileComment.ratting,
                    comment = fileComment.comment,
                    created_at = DateTime.Now,
                    user_id = int.Parse(userId),
                    product_id = fileComment.product_id
                };

                // Thêm vào database
                _context.Comment.Add(comment);
                await _context.SaveChangesAsync(); // Lưu vào database

                // Lấy ID của comment vừa thêm
                int commentId = comment.id;

                // Lưu hình ảnh vào bảng ImgReview
                if(fileComment != null && !string.IsNullOrEmpty(fileComment.FileBase64))
                {
                    var imgReview = new ImgReview
                    {
                        CommentId = commentId,
                        Img = imageUrl,
                        created_at = DateTime.Now
                    };

                    _context.ImgReview.Add(imgReview);
                    await _context.SaveChangesAsync(); // Lưu vào database
                }

                return Ok(new { ImageUrl = imageUrl, CommentId = commentId });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi khi tải ảnh lên: {ex.Message}");
            }
        }

        private bool IsValidBase64(string base64)
        {
            if (string.IsNullOrEmpty(base64)) return false;
            base64 = base64.Trim();
            return (base64.Length % 4 == 0) && Regex.IsMatch(base64, "^[A-Za-z0-9+/]*={0,2}$");
        }
        private bool IsValidImageExtension(string extension)
        {
            string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif" };
            return allowedExtensions.Contains(extension);
        }

        public WeatherForecastController(ApplicationDbContext context)
        {
            _passwordHasher = new PasswordHasher<User>();

            _context = context;
        }

        private string GenerateTokenResetpassword(int userId,string hashedRandomNumber)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecretKey)); // Khoá bí mật
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256); // Phương thức mã hóa
            var shortCode = Guid.NewGuid().ToString("N").Substring(0, 8);
            // Thêm các claim vào payload của token
            var claims = new[]
            {
        new Claim("hashedRandomNumber", hashedRandomNumber),  // Thêm UserID vào claim
        new Claim("UserIDReset", userId.ToString())
    };

            var token = new JwtSecurityToken(
                issuer: "yourapp.com",    // Issuer
                audience: "yourapp.com",  // Audience
                claims: claims,           // Claims
                expires: DateTime.UtcNow.AddMinutes(5), // Thời gian hết hạn token
                signingCredentials: creds  // Thông tin xác thực
            );

            return new JwtSecurityTokenHandler().WriteToken(token); // Trả về token đã được mã hóa
        }

        private string retrievepassword(int userId,string hashedRandomNumber)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecretKey)); // Khoá bí mật
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256); // Phương thức mã hóa
            var shortCode = Guid.NewGuid().ToString("N").Substring(0, 8);
            // Thêm các claim vào payload của token
            var claims = new[]
            {
                        new Claim("hashedRandomNumber", hashedRandomNumber),  // Thêm UserID vào claim

        new Claim("CodeToken", "reset"),  // Thêm UserID vào claim
        new Claim("UserIDRetrieve", userId.ToString())
    };

            var token = new JwtSecurityToken(
                issuer: "yourapp.com",    // Issuer
                audience: "yourapp.com",  // Audience
                claims: claims,           // Claims
                expires: DateTime.UtcNow.AddMinutes(5), // Thời gian hết hạn token
                signingCredentials: creds  // Thông tin xác thực
            );

            return new JwtSecurityTokenHandler().WriteToken(token); // Trả về token đã được mã hóa
        }

        private string registerpassword(string hashedRandomNumber)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecretKey)); // Khoá bí mật
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256); // Phương thức mã hóa
            var shortCode = Guid.NewGuid().ToString("N").Substring(0, 8);
            // Thêm các claim vào payload của token
            var claims = new[]
            {
                        new Claim("hashedRandomNumber", hashedRandomNumber),  // Thêm UserID vào claim

        new Claim("CodeToken", "reset"),  // Thêm UserID vào claim
    };

            var token = new JwtSecurityToken(
                issuer: "yourapp.com",    // Issuer
                audience: "yourapp.com",  // Audience
                claims: claims,           // Claims
                expires: DateTime.UtcNow.AddMinutes(5), // Thời gian hết hạn token
                signingCredentials: creds  // Thông tin xác thực
            );

            return new JwtSecurityTokenHandler().WriteToken(token); // Trả về token đã được mã hóa
        }

        private string createtokenreset(int idretsetretri)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecretKey)); // Khoá bí mật
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256); // Phương thức mã hóa
            var shortCode = Guid.NewGuid().ToString("N").Substring(0, 8);
            // Thêm các claim vào payload của token
            var claims = new[]
            {
                        new Claim("IdRetriResetPassword", idretsetretri.ToString()),  // Thêm UserID vào claim

        new Claim("CodeToken", "reset"),  // Thêm UserID vào claim
    };

            var token = new JwtSecurityToken(
                issuer: "yourapp.com",    // Issuer
                audience: "yourapp.com",  // Audience
                claims: claims,           // Claims
                expires: DateTime.UtcNow.AddMinutes(5), // Thời gian hết hạn token
                signingCredentials: creds  // Thông tin xác thực
            );

            return new JwtSecurityTokenHandler().WriteToken(token); // Trả về token đã được mã hóa
        }


        private string GenerateToken(int userId, string username,string useremail)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecretKey)); // Khoá bí mật
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256); // Phương thức mã hóa

            // Thêm các claim vào payload của token
            var claims = new[]
            {
        new Claim("UserID", userId.ToString()),  // Thêm UserID vào claim
        new Claim("Username", username),      // Thêm Username vào
        new Claim("Username", useremail)                                        // 
    };

            var token = new JwtSecurityToken(
                issuer: "yourapp.com",    // Issuer
                audience: "yourapp.com",  // Audience
                claims: claims,           // Claims
                expires: DateTime.UtcNow.AddMinutes(30), // Thời gian hết hạn token
                signingCredentials: creds  // Thông tin xác thực
            );

            return new JwtSecurityTokenHandler().WriteToken(token); // Trả về token đã được mã hóa
        }

        private bool IsTokenExpired(string token)
        {
            try
            {
                var handler = new JwtSecurityTokenHandler();
                var jwtToken = handler.ReadJwtToken(token); // Giải mã JWT

                // Lấy thời gian hết hạn từ claim "exp"
                var expiration = jwtToken.ValidTo;

                // Kiểm tra xem token có hết hạn hay chưa
                return expiration < DateTime.UtcNow;
            }
            catch (Exception)
            {
                // Nếu không phải JWT hợp lệ hoặc có lỗi, coi như token không hợp lệ
                return true;
            }
        }

        // API kiểm tra token
        [HttpPost("verifyToken")]
        public IActionResult VerifyToken([FromBody] VerifyToken token)
        {

            // Kiểm tra token đã hết hạn chưa
            if (IsTokenExpired(token.token) || _context.Token.FirstOrDefaultAsync(c => c.token_string == token.token) ==null)
            {
                return Unauthorized(new{
                    trangthai= "Token đã hết hạn."
                });
            }

            return Ok("Token còn hiệu lực.");
        }

        [HttpPost("Logout")]
        public async Task<IActionResult> Logout([FromBody] DeletetokenLogout token)
        {
            // Kiểm tra token đã hết hạn chưa
            var neighborhoodsToDelete = _context.Token
                                    .Where(n => n.token_string == token.token); // Điều kiện xóa
            if (neighborhoodsToDelete==null)
            {
                return BadRequest("Not");
            }
            _context.Token.RemoveRange(neighborhoodsToDelete); // Xóa tất cả mục phù hợp

            await _context.SaveChangesAsync();
            return Ok("da xoa.");
        }

        [HttpDelete("DeleteTokensByUserId")]
        public async Task<IActionResult> DeleteTokensByUserId(int userId)
        {
            if (userId <= 0)
                return BadRequest("Invalid user ID.");

            // Tìm tất cả các token có user_id = 3
            var tokensToDelete = await _context.Token.Where(t => t.user_id == userId).ToListAsync();

            if (!tokensToDelete.Any())
                return NotFound($"No tokens found for user ID {userId}.");

            // Xóa tất cả các token đó
            _context.Token.RemoveRange(tokensToDelete);
            await _context.SaveChangesAsync();

            return Ok($"Deleted {tokensToDelete.Count} tokens for user ID {userId}.");
        }

        [HttpPost("UpdatePassword")]
        public async Task<IActionResult> ddd([FromBody] UpdatePassword updatePassword)
        {


            var userver = await _context.resetpassword.FirstOrDefaultAsync(u => u.Key == updatePassword.CodeHash && u.Email == updatePassword.email && u.Status == 1);
            if (userver == null)
            {
                return BadRequest(new
                {
                    trangthai = "hack",
                });
            }
            var user = await _context.User.FirstOrDefaultAsync(u => u.email == updatePassword.email);

            var passwordVerificationResult = _passwordHasher.VerifyHashedPassword(null, userver.Key, updatePassword.Code.ToString());
            if (passwordVerificationResult== PasswordVerificationResult.Failed)
            {
                return BadRequest(new
                {
                    trangthai = "sai mat ma",
                });
            }

            user.password = _passwordHasher.HashPassword(null, updatePassword.NewPassword);
            _context.User.Update(user);  // Cập nhật bản ghi
            await _context.SaveChangesAsync();  // Lưu thay đổi


            // Tìm tất cả các token có user_id = 3
            var tokensToDelete = await _context.Token.Where(t => t.user_id == user.id).ToListAsync();

            // Xóa tất cả các token đó
            _context.Token.RemoveRange(tokensToDelete);
            userver.Status = 0;
            _context.resetpassword.Update(userver);  // Cập nhật bản ghi

            await _context.SaveChangesAsync();
            return Ok("ok");

        }

        [HttpPost("UpdatePasswordRetriPasses")]
        public async Task<IActionResult> updateRetPass([FromBody] RetriAccount updatePassword)
        {
            var userver = await _context.retrievepasswordtoken.FirstOrDefaultAsync(u => u.Key == updatePassword.CodeHash && u.Email == updatePassword.email && u.Status == 1);
            if (userver == null)
            {
                return BadRequest(new
                {
                    trangthai = "hack",
                });
            }
            var user = await _context.User.FirstOrDefaultAsync(u => u.email == updatePassword.email);

            var passwordVerificationResult = _passwordHasher.VerifyHashedPassword(null, userver.Key, updatePassword.Code.ToString());
            if (passwordVerificationResult == PasswordVerificationResult.Failed)
            {
                return BadRequest(new
                {
                    trangthai = "sai mat ma",
                });
            }

            await _context.SaveChangesAsync();  // Lưu thay đổi


            // Tìm tất cả các token có user_id = 3
            var tokensToDelete = await _context.Token.Where(t => t.user_id == user.id).ToListAsync();

            // Xóa tất cả các token đó
            _context.Token.RemoveRange(tokensToDelete);
            userver.Status = 2;
            _context.retrievepasswordtoken.Update(userver);  // Cập nhật bản ghi

            await _context.SaveChangesAsync();
            return Ok("ok");
        }
        
        [HttpPost("UpdatePasswordRetri")]
        public async Task<IActionResult> updateRet([FromBody] ResetRetri updatePassword)
        {
            var userver = await _context.retrievepasswordtoken.FirstOrDefaultAsync(u =>  u.Status == 2 && u.Email == updatePassword.email);
            if (userver == null)
            {
                return BadRequest(new
                {
                    trangthai = "sai mat ma",
                });
            }
            var user = await _context.User.FirstOrDefaultAsync(u => u.email == updatePassword.email);
            user.password= _passwordHasher.HashPassword(null, updatePassword.NewPassword);
            userver.Status = 0;
            _context.User.Update(user);
            _context.retrievepasswordtoken.Update(userver);
            var tokensToDelete = await _context.Token.Where(t => t.user_id == user.id).ToListAsync();

            // Xóa tất cả các token đó
            _context.Token.RemoveRange(tokensToDelete);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                trangthai = "ok",
            });

        }


        [HttpPost("verifyPassword")]
        public async Task<IActionResult> VerifyPasswordAsync([FromBody] LoginRequest model)
        {
            if (string.IsNullOrEmpty(model.Email) || string.IsNullOrEmpty(model.Password))
            {
                return BadRequest(new
                {
                    Token = "",
                    trangthai = "Dữ liệu không hợp lệ"
                });
            }

            // Tìm người dùng trong cơ sở dữ liệu theo email
            var user = _context.User.SingleOrDefault(u => u.email == model.Email);

            if (user == null)
            {
                return Unauthorized(new
                {
                    Token = "",
                    trangthai = "Không tìm thấy người dùng."
                });
            }

            // So sánh mật khẩu người dùng nhập với mật khẩu đã mã hóa trong cơ sở dữ liệu
            var passwordVerificationResult = _passwordHasher.VerifyHashedPassword(null, user.password, model.Password);

            if (passwordVerificationResult == PasswordVerificationResult.Failed)
            {
                return Unauthorized(new
                {
                    Token = "",
                    trangthai = "Mat khau khong dung"
                });
            }
            var token = GenerateToken(user.id, user.email,user.username); // Sử dụng UserID từ request
            var tokenluu = new Token
            {
                token_string = token,  // Giả sử trường trong lớp Token là TokenString
                user_id = user.id,
            };
            _context.Token.Add(tokenluu);
            await _context.SaveChangesAsync();
            return Ok(new { Token = token,
                trangthai = "Dang nhap thanh cong"
            });
        }

        [HttpPost("get-user-info")]
        public IActionResult GetUserInfoFromToken([FromBody] TokenRequest request)
        {
            if (string.IsNullOrEmpty(request.Token))
            {
                return BadRequest("Token is required");
            }

            try
            {
                if (IsTokenExpired(request.Token) || _context.Token.FirstOrDefaultAsync(c => c.token_string == request.Token) == null)
                {
                    return Unauthorized(new
                    {
                        trangthai = "Token đã hết hạn."
                    });
                }
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecretKey));
                var tokenHandler = new JwtSecurityTokenHandler();

                // Kiểm tra tính hợp lệ của token
                var claimsPrincipal = tokenHandler.ValidateToken(request.Token, new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = "yourapp.com",
                    ValidAudience = "yourapp.com",
                    IssuerSigningKey = key,
                    ValidateLifetime = true
                }, out SecurityToken validatedToken);

                // Lấy UserID và Username từ claims
                var userId = claimsPrincipal.FindFirst("UserID")?.Value;
                var username = claimsPrincipal.FindFirst("Username")?.Value;

                if (userId == null || username == null)
                {
                    return Unauthorized("Invalid token: UserID or Username not found");
                }

                return Ok(new { UserID = userId, Username = username });
            }
            catch (Exception ex)
            {
                return Unauthorized($"Invalid token: {ex.Message}");
            }
        }

        private string GetUserTokenCode(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                return "";
            }

            try
            {
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecretKey));
                var tokenHandler = new JwtSecurityTokenHandler();

                // Kiểm tra tính hợp lệ của token
                var claimsPrincipal = tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = "yourapp.com",
                    ValidAudience = "yourapp.com",
                    IssuerSigningKey = key,
                    ValidateLifetime = true
                }, out SecurityToken validatedToken);

                // Lấy UserID và Username từ claims
                var userId = claimsPrincipal.FindFirst("UserIDReset")?.Value;



                return userId;
            }
            catch (Exception ex)
            {
                return "";
            }
        }

        private string GetIdRetriResetPassword(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                return "";
            }

            try
            {
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecretKey));
                var tokenHandler = new JwtSecurityTokenHandler();

                // Kiểm tra tính hợp lệ của token
                var claimsPrincipal = tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = "yourapp.com",
                    ValidAudience = "yourapp.com",
                    IssuerSigningKey = key,
                    ValidateLifetime = true
                }, out SecurityToken validatedToken);

                // Lấy UserID và Username từ claims
                var userId = claimsPrincipal.FindFirst("IdRetriResetPassword")?.Value;



                return userId;
            }
            catch (Exception ex)
            {
                return "";
            }
        }

        private string GetRetri(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                return "";
            }

            try
            {
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecretKey));
                var tokenHandler = new JwtSecurityTokenHandler();

                // Kiểm tra tính hợp lệ của token
                var claimsPrincipal = tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = "yourapp.com",
                    ValidAudience = "yourapp.com",
                    IssuerSigningKey = key,
                    ValidateLifetime = true
                }, out SecurityToken validatedToken);

                // Lấy UserID và Username từ claims
                var userId = claimsPrincipal.FindFirst("UserIDRetrieve")?.Value;



                return userId;
            }
            catch (Exception ex)
            {
                return "";
            }
        }

        private string GetUserCodeInToken(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                return "";
            }

            try
            {
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecretKey));
                var tokenHandler = new JwtSecurityTokenHandler();

                // Kiểm tra tính hợp lệ của token
                var claimsPrincipal = tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = "yourapp.com",
                    ValidAudience = "yourapp.com",
                    IssuerSigningKey = key,
                    ValidateLifetime = true
                }, out SecurityToken validatedToken);

                // Lấy UserID và Username từ claims
                var userId = claimsPrincipal.FindFirst("hashedRandomNumber")?.Value;



                return userId;
            }
            catch (Exception ex)
            {
                return "";
            }
        }

        private int GetUserToken(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                return -1;
            }

            try
            {
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecretKey));
                var tokenHandler = new JwtSecurityTokenHandler();

                // Kiểm tra tính hợp lệ của token
                var claimsPrincipal = tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = "yourapp.com",
                    ValidAudience = "yourapp.com",
                    IssuerSigningKey = key,
                    ValidateLifetime = true
                }, out SecurityToken validatedToken);

                // Lấy UserID và Username từ claims
                var userId = claimsPrincipal.FindFirst("UserID")?.Value;
                var username = claimsPrincipal.FindFirst("Username")?.Value;



                return int.Parse(userId);
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        [HttpGet("testpasswordhash")]
        public IActionResult testpasswordhash()
        {
            var passwordHasher = new PasswordHasher<string>();
            string hashedRandomNumber = passwordHasher.HashPassword(null, "123");
            return Ok(new
            {
                token = hashedRandomNumber
            });
        }

        [HttpPost("RegisSendmail")]
        public async Task<IActionResult> RegisSendmail([FromBody] SendMailRegister emailset)
        {
            var existingCustomer = await _context.User
    .FirstOrDefaultAsync(c => c.email == emailset.email);

            if (existingCustomer != null)
            {
                return BadRequest(new { 
                    loi= "Email is the user"
                });//400
            }

            try
            {
                // Cấu hình thông tin email
                string senderEmail = "tuannna21092008@gmail.com";
                string senderPassword = "mqjn yxgf sxky cerp"; // Thay bằng mật khẩu ứng dụng
                string recipientEmail = emailset.email;
                Random random = new Random();
                int randomNumber = random.Next(10000, 100000); // Tạo số ngẫu nhiên từ 10000 đến 99999
                var passwordHasher = new PasswordHasher<string>();
                string hashedRandomNumber = passwordHasher.HashPassword(null, randomNumber.ToString());
                var email = new MimeMessage();

                email.From.Add(new MailboxAddress("Tuan", senderEmail));
                email.To.Add(new MailboxAddress("Recipient", recipientEmail));
                email.Subject = "Chào từ API";
                email.Body = new TextPart("html")
                {
                    Text = $"<h1>Mật mã của bạn là: {randomNumber}</h1>"
                };

                // Gửi email
                using var smtpClient = new MailKit.Net.Smtp.SmtpClient();
                await smtpClient.ConnectAsync("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
                await smtpClient.AuthenticateAsync(senderEmail, senderPassword);
                await smtpClient.SendAsync(email);
                await smtpClient.DisconnectAsync(true);
                //var Gettoken = retrievepassword(user.id, hashedRandomNumber);
                //                    PasswordHash = _passwordHasher.HashPassword(null, emailset.password),

                _context.registertoken.Add(new RegisterToken
                {
                    Key = hashedRandomNumber,
                    Email = emailset.email,
                    Status = 1
                });
                await _context.SaveChangesAsync();
                return Ok(new
                {
                    hashedRandomNumber = hashedRandomNumber,
                    emailset = emailset.email,
                    PasswordHash= _passwordHasher.HashPassword(null, emailset.password),
                    thongbao = ""
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi khi gửi email: {ex.Message}");
            }
        }

        [HttpPost("RevSendmail")]
        public async Task<IActionResult> RevSendmail([FromBody] string emailset)
        {
            var existingCustomer = await _context.User
    .FirstOrDefaultAsync(c => c.email == emailset);

            if (existingCustomer == null)
            {
                return BadRequest("Email is the user");//400
            }

            try
            {
                // Cấu hình thông tin email
                string senderEmail = "tuannna21092008@gmail.com";
                string senderPassword = "mqjn yxgf sxky cerp"; // Thay bằng mật khẩu ứng dụng
                string recipientEmail = emailset;
                Random random = new Random();
                int randomNumber = random.Next(10000, 100000); // Tạo số ngẫu nhiên từ 10000 đến 99999
                var passwordHasher = new PasswordHasher<string>();
                string hashedRandomNumber = passwordHasher.HashPassword(null, randomNumber.ToString());
                var email = new MimeMessage();

                email.From.Add(new MailboxAddress("Tuan", senderEmail));
                email.To.Add(new MailboxAddress("Recipient", recipientEmail));
                email.Subject = "Chào từ API";
                email.Body = new TextPart("html")
                {
                    Text = $"<h1>Mật mã của bạn là: {randomNumber}</h1>"
                };

                // Gửi email
                using var smtpClient = new MailKit.Net.Smtp.SmtpClient();
                await smtpClient.ConnectAsync("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
                await smtpClient.AuthenticateAsync(senderEmail, senderPassword);
                await smtpClient.SendAsync(email);
                await smtpClient.DisconnectAsync(true);
                //var Gettoken = retrievepassword(user.id, hashedRandomNumber);
                _context.retrievepasswordtoken.Add(new RetrievePasswordToken
                {
                    Key = hashedRandomNumber,
                    Email = emailset,
                    Status = 1
                });
                await _context.SaveChangesAsync();
                return Ok(new
                {
                    hashedRandomNumber = hashedRandomNumber,
                    emailset = emailset,
                    thongbao = ""
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi khi gửi email: {ex.Message}");
            }
        }

        [HttpPost("sendmail")]
        public async Task<IActionResult> SendMail([FromBody] ResetPasswordRequest request)
        {
            //if (GetUserToken(request.Token) == -1)
            //{
            //    return BadRequest("token khong hop le");
            //}

            //var user = _context.User
            //                    .FirstOrDefault(n => n.id == GetUserToken(request.Token)); // Lấy người dùng cụ thể dựa trên token

            //if (user != null)
            //{
            //    var passwordVerificationResult = _passwordHasher.VerifyHashedPassword(null, user.password, request.Mkcu);
            //    if (passwordVerificationResult == PasswordVerificationResult.Failed)
            //    {
            //        return Unauthorized(new
            //        {
            //            thongbao = "nhap sai mk"
            //        });
            //    }
            //    // Tiến hành kiểm tra mật khẩu
            //}
            //else
            //{
            //    // Xử lý trường hợp không tìm thấy người dùng
            //}

            //try
            //{
            //    // Cấu hình thông tin email
            //    string senderEmail = "tuannna21092008@gmail.com";
            //    string senderPassword = "mqjn yxgf sxky cerp"; // Thay bằng mật khẩu ứng dụng
            //    string recipientEmail = "tuannnafx08154@funix.edu.vn";
            //    Random random = new Random();
            //    int randomNumber = random.Next(10000, 100000); // Tạo số ngẫu nhiên từ 10000 đến 99999

            //    // Mã hóa số ngẫu nhiên (randomNumber) thành hash password
            //    var passwordHasher = new PasswordHasher<string>();
            //    string hashedRandomNumber = passwordHasher.HashPassword(null, randomNumber.ToString());

            //    var email = new MimeMessage();
            //    email.From.Add(new MailboxAddress("Tuan", senderEmail));
            //    email.To.Add(new MailboxAddress("Recipient", recipientEmail));
            //    email.Subject = "Chào từ API";
            //    var Gettoken = GenerateTokenResetpassword(GetUserToken(request.Token), hashedRandomNumber);
            //    email.Body = new TextPart("html")
            //    {
            //        Text = $"<h1>Mật mã của bạn là: {randomNumber}</h1>" +
            //               $"<p>Đổi mật khẩu tại: http://localhost:3000/resetpasswor?matkhaumoi={request.Mkmoi}?keycode={hashedRandomNumber}?key={Gettoken}</p>"
            //    };

            //    // Gửi email
            //    using var smtpClient = new MailKit.Net.Smtp.SmtpClient();
            //    await smtpClient.ConnectAsync("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
            //    await smtpClient.AuthenticateAsync(senderEmail, senderPassword);
            //    await smtpClient.SendAsync(email);
            //    await smtpClient.DisconnectAsync(true);

            //    return Ok(new
            //    {
            //        hashedRandomNumber = hashedRandomNumber,
            //        Gettoken = Gettoken,
            //        id_user = GetUserToken(request.Token),
            //        thongbao = ""
            //    });
            //}
            //catch (Exception ex)
            //{
            //    return StatusCode(500, $"Lỗi khi gửi email: {ex.Message}");
            //}


            if (GetUserToken(request.Token) == -1)
            {
                return BadRequest("token khong hop le");
            }

            var user = _context.User
                                .FirstOrDefault(n => n.id == GetUserToken(request.Token)); // Lấy người dùng cụ thể dựa trên token

            if (user != null)
            {
                var passwordVerificationResult = _passwordHasher.VerifyHashedPassword(null, user.password, request.Mkcu);
                if (passwordVerificationResult == PasswordVerificationResult.Failed)
                {
                    return Unauthorized(new
                    {
                        thongbao = "nhap sai mk"
                    });
                }
                // Tiến hành kiểm tra mật khẩu
            }
            else
            {
                // Xử lý trường hợp không tìm thấy người dùng
            }

            try
            {
                // Cấu hình thông tin email
                string senderEmail = "tuannna21092008@gmail.com";
                string senderPassword = "mqjn yxgf sxky cerp"; // Thay bằng mật khẩu ứng dụng
                string recipientEmail = user.email;
                Random random = new Random();
                int randomNumber = random.Next(10000, 100000); // Tạo số ngẫu nhiên từ 10000 đến 99999

                // Mã hóa số ngẫu nhiên (randomNumber) thành hash password
                var passwordHasher = new PasswordHasher<string>();
                string hashedRandomNumber = passwordHasher.HashPassword(null, randomNumber.ToString());
                _context.resetpassword.Add(new ResetPassword
                {
                    Key = hashedRandomNumber, // Thay yourKeyValue bằng giá trị thực tế
                    Email = user.email, // Thay bằng email thực tế
                    Status = 1 // Thay bằng trạng thái thực tế
                });
                await _context.SaveChangesAsync();

                var email = new MimeMessage();
                email.From.Add(new MailboxAddress("Tuan", senderEmail));
                email.To.Add(new MailboxAddress("Recipient", recipientEmail));
                email.Subject = "Chào từ API";

                email.Body = new TextPart("html")
                {
                    Text = $"<h1>Mật mã của bạn là: {randomNumber}</h1>" +
                           $"<p>Đổi mật khẩu tại: http://localhost:3000/resetpasswor?matkhaumoi={request.Mkmoi}?keycode={hashedRandomNumber}</p>"
                };

                // Gửi email
                using var smtpClient = new MailKit.Net.Smtp.SmtpClient();
                await smtpClient.ConnectAsync("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
                await smtpClient.AuthenticateAsync(senderEmail, senderPassword);
                await smtpClient.SendAsync(email);
                await smtpClient.DisconnectAsync(true);

                return Ok(new
                {
                    hashedRandomNumber = hashedRandomNumber,
                    emailuser = user.email,
                    thongbao = ""
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi khi gửi email: {ex.Message}");
            }
        }

        [HttpPost("registertoken")]
        public async Task<IActionResult> Register([FromBody] registertoken request)
        {


            // Kiểm tra xem email đã tồn tại trong cơ sở dữ liệu chưa
            var userver = await _context.registertoken.FirstOrDefaultAsync(u => u.Key == request.codehash && u.Email == request.email && u.Status == 1);
            if (userver == null)
            {
                return BadRequest(new
                {
                    trangthai = "hack",
                });
            }
            var user = await _context.User.FirstOrDefaultAsync(u => u.email == request.email);

            var passwordVerificationResult = _passwordHasher.VerifyHashedPassword(null, userver.Key, request.code.ToString());
            if (passwordVerificationResult == PasswordVerificationResult.Failed)
            {
                return BadRequest(new
                {
                    trangthai = "sai mat ma",
                });
            }
            await _context.SaveChangesAsync();  // Lưu thay đổi

            // Tạo mới đối tượng Customer
            var customer = new User
            {
                username = request.username,
                email = request.email,
                Neighborhood_id = request.Neighborhood_id,
                created_at = DateTime.Now,
                updated_at = DateTime.Now,
                password = request.password
            };
            userver.Status = 0;
            // Thêm vào cơ sở dữ liệu
            _context.User.Add(customer);
            _context.registertoken.Update(userver);

            await _context.SaveChangesAsync();

            // Trả về thông tin thành công
            return Ok(new { message = "Registration successful" });
        }



        [HttpGet("getgroupedstates")]
        public async Task<ActionResult> GetGroupedStates()
        {
            var query = from state in _context.State
                        join county in _context.County on state.StateID equals county.StateID
                        join city in _context.City on county.CountyID equals city.CountyID
                        join neighborhood in _context.Neighborhood on city.CityID equals neighborhood.CityID
                        group new { state, county, city, neighborhood } by new { state.StateID, state.StateName, state.Abbreviation } into stateGroup
                        select new
                        {
                            StateID = stateGroup.Key.StateID,
                            label = stateGroup.Key.StateName,
                            Abbreviation = stateGroup.Key.Abbreviation,
                            Counties = stateGroup.GroupBy(x => new { x.county.CountyID, x.county.CountyName }).Select(countyGroup => new
                            {
                                CountyID = countyGroup.Key.CountyID,
                                label = countyGroup.Key.CountyName,
                                Cities = countyGroup.GroupBy(x => new { x.city.CityID, x.city.CityName }).Select(cityGroup => new
                                {
                                    CityID = cityGroup.Key.CityID,
                                    label = cityGroup.Key.CityName,
                                    Neighborhoods = cityGroup.Select(x => new
                                    {
                                        id=x.neighborhood.NeighborhoodID,
                                        label=x.neighborhood.NeighborhoodName,
                                        XCoordinate = (float)x.neighborhood.XCoordinate,  // Ép kiểu tại đây
                                        YCoordinate = (float)x.neighborhood.YCoordinate   // Ép kiểu tại đây
                                    })
                                })
                            })
                        };

            var result = await query.ToListAsync();

            if (!result.Any())
            {
                return NotFound("No data found.");
            }

            return Ok(result);
        }

        [HttpPost("GetAllFavProducts")]
        public async Task<IActionResult> GetAllFavProducts([FromBody] TokenRequest queryParams)
        {
            if (queryParams == null || GetUserToken(queryParams.Token) <= 0)
            {
                return BadRequest("Invalid request parameters.");
            }

            var userId = GetUserToken(queryParams.Token);

            var favorites = await (from fav in _context.Favorite
                                   join p in _context.Product on fav.product_id equals p.id
                                   join pi in _context.ProductImage on p.id equals pi.product_id into images
                                   from pi in images.DefaultIfEmpty() // Để đảm bảo lấy được cả sản phẩm không có ảnh
                                   where fav.user_id == userId
                                   select new
                                   {
                                       fav.id,
                                       fav.user_id,
                                       ProductId = p.id,
                                       ProductName = p.name,
                                       Category = p.Category,
                                       ProductPrice = p.price,
                                       ImageUrl = pi != null ? pi.image_url : null // Nếu không có ảnh, trả về null
                                   })
                                   .ToListAsync();

            return Ok(favorites);
        }


        [HttpPost("RomoveFav")]
        public async Task<IActionResult> RomoveFav([FromBody] setfav queryParams)
        {

            var neighborhoodsToDelete = _context.Favorite
                                    .Where(n => n.user_id == GetUserToken(queryParams.token) && n.product_id == queryParams.productId); // Điều kiện xóa
            if (neighborhoodsToDelete == null)
            {
                return BadRequest("Not");
            }
            _context.Favorite.RemoveRange(neighborhoodsToDelete); // Xóa tất cả mục phù hợp

            await _context.SaveChangesAsync();
            return Ok("da xoa.");

        }

        [HttpPost("AddFav")]
        public async Task<IActionResult> AddFav([FromBody] setfav queryParams)
        {

            var newfav = new Favorite
            {
                product_id = queryParams.productId,
                user_id = GetUserToken(queryParams.token)
            };
            if (newfav == null)
            {
                return BadRequest("non");
            }
            _context.Favorite.Add(newfav); // Xóa tất cả mục phù hợp

            await _context.SaveChangesAsync();
            return Ok("da them.");

        }



        [HttpPost("GetAllProducts")]
        public async Task<IActionResult> GetAllProducts([FromBody] ProductQueryParams queryParams)

        {
            // Lấy danh sách sản phẩm cùng với tên danh mục
            var query = _context.Product
                .Join(_context.Category,
                      p => p.category_id,
                      c => c.id,
                      (p, c) => new { Product = p, CategoryName = c.name })
                .AsQueryable(); // Tạo truy vấn LINQ có thể bị thay đổi sau

            // Tìm kiếm theo tên sản phẩm
            if (!string.IsNullOrEmpty(queryParams.Search))
            {
                query = query.Where(p => p.Product.name.Contains(queryParams.Search)); // Tìm kiếm theo tên sản phẩm
            }
            else
            {
                // Nếu không có giá trị tìm kiếm, không cần phải làm gì, trả về tất cả sản phẩm.
            }


            // Lọc theo rating (xếp hạng)
            if (queryParams.Ratting.HasValue)
            {
                query = query.Where(p => _context.Comment
                                                 .Where(c => c.product_id == p.Product.id)
                                                 .Average(c => (int?)c.rating) >= queryParams.Ratting.Value);
            }

            // Lọc theo giá (minPrice và maxPrice)
            if (queryParams.MinPrice.HasValue)
            {
                query = query.Where(p => p.Product.price >= queryParams.MinPrice.Value);
            }

            if (queryParams.MaxPrice.HasValue)
            {
                query = query.Where(p => p.Product.price <= queryParams.MaxPrice.Value);
            }

            // Sắp xếp sản phẩm
            switch (queryParams.Sort)
            {
                case 1:
                    query = query.OrderBy(p => p.Product.price); // Sắp xếp theo giá tăng dần
                    break;
                case 2:
                    query = query.OrderByDescending(p => p.Product.price); // Sắp xếp theo giá giảm dần
                    break;
                case 3:
                    query = query.OrderBy(p => _context.Comment
                                                      .Where(c => c.product_id == p.Product.id)
                                                      .Average(c => (int?)c.rating)); // Sắp xếp theo rating avg tăng dần
                    break;
                case 4:
                    query = query.OrderBy(p => p.Product.name); // Sắp xếp theo tên từ A-Z
                    break;
                case 5:
                    query = query.OrderByDescending(p => p.Product.name); // Sắp xếp theo tên từ Z-A
                    break;
                default:
                    // Không sắp xếp gì nếu sort = 0
                    break;
            }

            // Thực thi truy vấn và lấy dữ liệu
            var products = await query.ToListAsync();

            // Thêm ảnh, rating, và các comment vào từng sản phẩm
            var result = products.Select(p => new
            {
                p.Product.id,
                p.Product.name,
                p.Product.description,
                p.Product.price,
                p.Product.stock,
                p.Product.author,
                p.Product.category_id,
                p.CategoryName,
                Images = _context.ProductImage
                                  .Where(img => img.product_id == p.Product.id)
                                  .Select(img => img.image_url)
                                  .ToList(),
                RatingAvg = _context.Comment
                                     .Where(c => c.product_id == p.Product.id)
                                     .Average(c => (int?)c.rating) ?? 0,
                Comments = _context.Comment
                                   .Where(c => c.product_id == p.Product.id)
                                   .Join(_context.User,
                                         c => c.user_id,
                                         u => u.id,
                                         (c, u) => new
                                         {
                                             c.comment,
                                             c.rating,
                                             c.created_at,
                                             UserName = u.username
                                         })
                                   .ToList()
            }).ToList();

            return Ok(result);
        }

        [HttpPost("getProductById")]
        public async Task<IActionResult> getProductById([FromBody] getProductById queryParams)

        {
            // Lấy danh sách sản phẩm cùng với tên danh mục
            var query = _context.Product
                .Join(_context.Category,
                      p => p.category_id,
                      c => c.id,
                      (p, c) => new { Product = p, CategoryName = c.name })
                .AsQueryable(); // Tạo truy vấn LINQ có thể bị thay đổi sau

            // Tìm kiếm theo tên sản phẩm
            query = query.Where(p => p.Product.id == queryParams.id);

            // Thực thi truy vấn và lấy dữ liệu
            var products = await query.ToListAsync();

            // Thêm ảnh, rating, và các comment vào từng sản phẩm
            var result = products.Select(p => new
            {
                p.Product.id,
                p.Product.name,
                p.Product.description,
                p.Product.price,
                p.Product.stock,
                p.Product.author,
                p.Product.category_id,
                p.CategoryName,
                Images = _context.ProductImage
                                  .Where(img => img.product_id == p.Product.id)
                                  .Select(img => img.image_url)
                                  .ToList(),
                RatingAvg = _context.Comment
                                     .Where(c => c.product_id == p.Product.id)
                                     .Average(c => (int?)c.rating) ?? 0,
                Comments = _context.Comment
    .Where(c => c.product_id == p.Product.id)
    .Join(_context.User, // Join với bảng User
          c => c.user_id,
          u => u.id,
          (c, u) => new
          {
              c.id,
              c.comment,
              c.rating,
              c.created_at,
              UserName = u.username
          })
    .GroupJoin(_context.ImgReview, // GroupJoin với bảng ImgReview
               c => c.id,           // Khóa chính là CommentId
               ir => ir.CommentId,   // Khóa ngoại trong ImgReview
               (c, imgs) => new
               {
                   c.comment,
                   c.rating,
                   c.created_at,
                   c.UserName,
                   Images = imgs.Select(img => img.Img).ToList() // Lấy danh sách ảnh
               })
    .ToList()
            }).ToList();

            return Ok(result);
        }

        [HttpPost("GetCategory")]
        public async Task<IActionResult> GetCategory()

        {
            // Lấy danh sách sản phẩm cùng với tên danh mục
            var categories = await _context.Category.ToListAsync();
            return Ok(categories);
        }




    }


}
public class getProductById
{
    public int id { get; set; }
}
public class LoginRequest
{
    public string Email { get; set; }
    public string Password { get; set; }
}

public class registertoken
{
    public string code { get; set; }
    public string codehash { get; set; }

    public string username { get; set; }
    public string password { get; set; }
    public string email { get; set; }

    public int Neighborhood_id { get; set; }
}

public class UpdatePassword
{
    public string CodeHash { get; set; }
    public int Code { get; set; }
    public string email { get; set; }

    public string NewPassword { get; set; }
}

public class SendMailRegister
{
    public string email { get; set; }
    public string password { get; set; }
}


public class TokenRequest
{
    public string Token { get; set; }
}

public class ResetPasswordRequest
{
    public string Token { get; set; }
    public string Mkcu { get; set; }
    public string Mkmoi { get; set; }
}

public class RetriPassword
{
    public int id { get; set; }

    public string token { get; set; }
    public string code { get; set; }
    public string codehash { get; set; }
}

public class RetriAccount
{
    public string CodeHash { get; set; }
    public int Code { get; set; }
    public string email { get; set; }

}

public class ResetRetri
{
    public string email { get; set; }

    public string NewPassword { get; set; }
}

public class setfav
{
    public string token { get; set; }
    public int productId { get; set; }

}

public class VerifyToken
{
    public string token { get; set; }

}
public class DeletetokenLogout
{
    public string token { get; set; }
}

public class ProductQueryParams
{
    public string Search { get; set; } = "";          // Tìm kiếm theo tên sản phẩm
    public int Sort { get; set; } = 0;                // Sắp xếp (0 = không sắp xếp, 1 = tăng dần theo giá, v.v.)
    public int? Ratting { get; set; } = null;          // Xếp hạng (Ví dụ: rating >= 4 và <= 5)
    public int? MinPrice { get; set; } = null;        // Giá tối thiểu
    public int? MaxPrice { get; set; } = null;        // Giá tối đa
}
public class UploadImageInputComment
{
    public string comment { get; set; }   // Tên file gốc
    public string FileBase64 { get; set; } // Ảnh dưới dạng Base64
    public string FileName { get; set; }   // Tên file gốc
    public int product_id { get; set; }
    public int ratting { get; set; }
    public string Token { get; set; }      // Token xác thực (nếu cần)
}