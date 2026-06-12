using DeviceRepair.Core.Entities;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace DeviceRepair.Infrastructure.Utils
{
    //JWT 令牌生成工具类，登录成功后，用它生成登录凭证（Token），前端拿着这个令牌访问需要登录的接口，服务端就能识别用户身份。
    public static class JwtHelper
    {
        public static string GenerateToken(User user, string secretKey, int expireMinutes)
        {
            //Claim：身份信息单元，就是把用户数据塞进令牌里，接口后续可以从令牌取出这些信息。
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim("Role", user.Role.ToString())
            };
            //前端拿到 Token 后，后端不用再查数据库，直接解析就能拿到用户 ID、账号、角色。
//            SymmetricSecurityKey：把传入的密钥字符串转成加密可用的字节格式
//SigningCredentials：指定加密算法（这里用 HmacSha256 对称加密）
//作用：给令牌加签名，别人篡改令牌内容后，服务端能检测出来。
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var cred = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
//            构建 JWT 令牌本体
//            expires：令牌过期时间（当前时间 + 传入的分钟数）
//claims：上面装好的用户身份信息
//signingCredentials：加密签名规则
            var token = new JwtSecurityToken(
                expires: DateTime.Now.AddMinutes(expireMinutes),
                claims: claims,
                signingCredentials: cred);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
