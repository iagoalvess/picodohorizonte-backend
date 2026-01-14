using FluentValidation;
using PicoDoHorizonte.Business.Categoria.Models;

namespace PicoDoHorizonte.Business.Validations;

/// <summary>
/// Regras de validação para a entidade Categoria.
/// </summary>
public class CategoriaValidation : AbstractValidator<CategoriaModel>
{
    /// <summary>
    /// Define as regras de validação para Nome e Descrição.
    /// </summary>
    public CategoriaValidation()
    {
        RuleFor(c => c.Nome)
            .NotEmpty().WithMessage("O campo {PropertyName} precisa ser fornecido")
            .Length(2, 100).WithMessage("O campo {PropertyName} precisa ter entre {MinLength} e {MaxLength} caracteres");

        RuleFor(c => c.Descricao)
            .NotEmpty().WithMessage("O campo {PropertyName} precisa ser fornecido")
            .Length(2, 500).WithMessage("O campo {PropertyName} precisa ter entre {MinLength} e {MaxLength} caracteres");
    }
}