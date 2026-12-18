using ListaDesejo.Data;
using ListaDesejo.Dtos;
using ListaDesejo.Models;
using Microsoft.EntityFrameworkCore;

namespace ListaDesejo.Services;

public class ListaDesejosService : IListaDesejosService
{
    private readonly AppDbContext _context;

    public ListaDesejosService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<JogoDesejadoResponse> AdicionarAsync(AdicionarJogoRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Titulo))
            throw new ArgumentException("O título do jogo não pode ser nulo ou vazio.");

        if (request.Preco < 0)
            throw new ArgumentException("O preço do jogo não pode ser negativo.");

        var jogoDesejado = new JogoDesejado
        {
            Titulo = request.Titulo.Trim(),
            Preco = request.Preco,
            AdicionadoEm = DateTime.UtcNow
        };

        _context.JogosDesejados.Add(jogoDesejado);
        await _context.SaveChangesAsync();

        var jogoDesejadoResponse = new JogoDesejadoResponse(jogoDesejado.Id, jogoDesejado.Titulo, jogoDesejado.Preco,
            jogoDesejado.AdicionadoEm);

        return jogoDesejadoResponse;
    }

    public async Task<IReadOnlyList<JogoDesejadoResponse>> ListarAsync()
    {
        var jogos = await _context
            .JogosDesejados
            .OrderBy(j => j.Id)
            .Select(j => new JogoDesejadoResponse(j.Id, j.Titulo, j.Preco, j.AdicionadoEm))
            .ToListAsync();

        return jogos;
    }
}