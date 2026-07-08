using Ecommerce.Data;
using Ecommerce.Mappings;
using Ecommerce.Repositories;
using Ecommerce.Service;
using Microsoft.EntityFrameworkCore; // Permitindo a atuação do EF
using Microsoft.AspNetCore.Authentication.JwtBearer; // Modelo de autentificação
using Microsoft.IdentityModel.Tokens;
using AutoMapper;
using Ecommerce.Service;
using System.Text;


namespace  Ecommerce{
    class Progran {

        static void Main(string[] args) {

            // Esse objeto será usado para configurar a aplicação
            var builder = WebApplication.CreateBuilder(args);

            // Necesidades do Swagger
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();



            builder.Services.AddControllers();

            builder.Services.AddOpenApi();

            // Aqui cria apenas uma lsita de produtos para todas as requisições
            builder.Services.AddScoped<ProdutoRepository>();
            // Adicioando a produto service
            builder.Services.AddScoped<ProdutoService>();

            // Avisando ao DotNet que preciso que ele instancie o Usuario Service
            builder.Services.AddScoped<UsuarioRepository>();
            builder.Services.AddScoped<UsuarioService>();

            builder.Services.AddScoped<JwtService>();

            // Adicionado a dependencia do Banco de Dados
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));


            // Esse linha faz com que a aplicação realize a autentificação do usuario
            // Apenas diz temos que tem a autentificação
            // fechadura sem saber qual será a chave
            //  builder.Services.AddAuthentication();

            // O método de autenticação será JWT Bearer, informamos isso para o Service
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                // Quando chegar um JWT, use estas regras para validá-lo.
                .AddJwtBearer(options => {
                    // Essa classe define todas as regras que um token precisa cumprir para ser aceito
                    // Quem criou o token.
                    // Para quem ele foi criado.
                    // Se expirou.
                    // Se a assinatura é válida.
                    options.TokenValidationParameters = new TokenValidationParameters {
                        ValidateIssuer = true, // Verifique quem criou o token
                        ValidateAudience = true, // Verifique para quem esse token foi criado
                        ValidateLifetime = true, // Esse token expirou? ou ainda está valido? caso expirado 401 Unauthorized
                        ValidateIssuerSigningKey = true, // A assinatura é verdadeira? caso mudem a assinatura "Cliente" para admin se tornara invalida
                        
                        ValidIssuer = builder.Configuration["Jwt:Issuer"],
                        ValidAudience = builder.Configuration["Jwt:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                            builder.Configuration["Jwt:Key"]!)) // builder.Configuration -> Busca o valor do: appsettings.json
                        // Encoding.UTF8.GetBytes() -> Transforma texto em bytes. -> Porque criptografia trabalha com bytes.

                    };

                });


            // “Procure os Profiles do AutoMapper dentro do assembly/projeto atual.”
            builder.Services.AddAutoMapper(typeof(ProdutoProfile));

            // Adiconal Tirar depois
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("PermitirFrontend", policy =>
                {
                    policy.WithOrigins(
                            "http://127.0.0.1:5500",
                            "http://localhost:5500"
                        )
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
            });


            var app = builder.Build();


            // Necessidade do Swagger
            if (app.Environment.IsDevelopment()) {
                app.UseSwagger();
                app.UseSwaggerUI();
            }




            if (app.Environment.IsDevelopment()) {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            // Adiconado para permitir acesso externo
            app.UseCors("PermitirFrontend");

            // Autentifique ele primeiro e depois (Login) depois veja suas autorizações
            app.UseAuthentication();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}