
using Api.Models.User;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


namespace Api.Service
{

    public class TokenService 
    {
        IConfiguration configuration;
        public TokenService(IConfiguration _IConfiguration) {
            configuration = _IConfiguration;
        }

        //gera um token de 512 bits ou 64 bytes
        public string CreateToken(User user,int time)
        {
            //clain são informaçoes do usuario que estara no token , no caso estamos usando id(pois é o identificador do usuario na aplicação),pode ser uma lista de claims de dados do objeto desejado  
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier,user.Id),
            };

            //pega uma chave secreta em appsettings.json , no caos Token, converte a string em bytes , pois o JWT precisa da da chave em bytes, cria uma chave simetrica com a chave em bytes
            //chave simetrica é uma chave onde se usa a mesma chave para assinatura e validação do token, ou seja, a mesma chave que assina o token é a mesma que valida o token
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(configuration.GetValue<string>("AppSettings:Token")!));

            //cria as credenciais de assinatura do token, no caso esta sendo usado o algoritmo HmacSha512, isso garante que o token não possa ser alterado sem a chave secreta 
            var creds = new SigningCredentials(key,SecurityAlgorithms.HmacSha512);

            var tokenDescriptor = new JwtSecurityToken(
                issuer: configuration.GetValue<string>("AppSettings:Issuer"),
                audience: configuration.GetValue<string>("AppSettings:Audience"),
                claims: claims,
                expires: DateTime.UtcNow.AddDays(time),//adiciona um dia na duração do token, alterar aqui caso queira mudar o tempo do token
                signingCredentials:creds
                );

            return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
        }
    }
}
