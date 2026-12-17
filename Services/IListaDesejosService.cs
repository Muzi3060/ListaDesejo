using ListaDesejo.Dtos;

namespace ListaDesejo.Services;

public interface IListaDesejosService
{
    Task<JogoDesejadoResponse> AdicionarAsync(AdicionarJogoRequest request);

    Task<IReadOnlyList<JogoDesejadoResponse>> ListarAsync();
}