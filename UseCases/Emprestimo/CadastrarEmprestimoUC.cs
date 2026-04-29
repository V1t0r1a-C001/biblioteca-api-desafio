using BibliotecaApi.Domain.Entities;
using BibliotecaApi.Infrastructure.Repositories;
using BibliotecaApi.UseCases.Emprestimo.DTO;

namespace BibliotecaApi.UseCases.Emprestimo;

public class CadastrarEmprestimoUC
{
    private readonly EmprestimoRepository _emprestimoRepository = new EmprestimoRepository();
    private readonly LivroRepository _livroRepository = new LivroRepository();

    public async Task<int> Execute(CadastrarEmprestimoInputDTO input)
    {
        if (await _emprestimoRepository.UsuarioPossuiAtrasoAtivo(input.IdUsuario))
            throw new Exception("Usuário com empréstimo em atraso não pode realizar novo empréstimo.");

        if (await _emprestimoRepository.LivroPossuiEmprestimoAtivo(input.IdLivro))
            throw new Exception("Este livro já está emprestado e ainda não foi devolvido.");

        var emprestimo = new EmprestimoEntity();
        emprestimo.Cadastrar(input.IdUsuario, input.IdLivro, input.DataPrevistaDevolucao);

        int idEmprestimo = await _emprestimoRepository.Cadastrar(emprestimo);

        await _livroRepository.MarcarComoIndisponivel(input.IdLivro);

        return idEmprestimo;
    }
}