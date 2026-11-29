using System.Security.Claims;
using backend.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace backend.Middlewares
{
    /// <summary>
    /// Libera o endpoint só para usuários cujo perfil tenha pelo menos um dos menus informados
    /// (chaves de <see cref="backend.Models.MenusPainel"/>). Vale o atributo mais específico: o do método
    /// substitui o do controller. O perfil é lido do banco a cada requisição, então uma mudança de perfil
    /// ou a desativação do usuário vale na hora, sem esperar o token expirar.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class MenuAttribute : Attribute, IAsyncAuthorizationFilter
    {
        public IReadOnlyList<string> Menus { get; }

        public MenuAttribute(params string[] menus) => Menus = menus;

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            // Só o atributo mais específico decide (método > controller)
            var vigente = context.ActionDescriptor.EndpointMetadata.OfType<MenuAttribute>().Last();
            if (!ReferenceEquals(vigente, this)) return;

            var idTexto = context.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(idTexto, out var id)) return; // sem login: o [Authorize] responde 401

            var repositorio = context.HttpContext.RequestServices.GetRequiredService<IUsuarioRepository>();
            var usuario = await repositorio.GetByIdAsync(id);
            if (usuario?.Perfil == null)
            {
                context.Result = new ObjectResult(new { message = "Usuário inativo ou removido. Faça login novamente." }) { StatusCode = StatusCodes.Status401Unauthorized };
                return;
            }

            var liberados = usuario.Perfil.MenusEfetivos();
            if (!Menus.Any(liberados.Contains))
                context.Result = new ObjectResult(new { message = "Seu perfil não tem acesso a esta área." }) { StatusCode = StatusCodes.Status403Forbidden };
        }
    }
}
