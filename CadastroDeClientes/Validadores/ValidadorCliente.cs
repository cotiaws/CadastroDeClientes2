using CadastroDeClientes.Entidades;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroDeClientes.Validadores
{
    /// <summary>
    /// Classe para validação dos dados da entidade Cliente
    /// </summary>
    public class ValidadorCliente : AbstractValidator<Cliente>
    {
        /// <summary>
        /// Construtor para criar as regras de validação
        /// </summary>
        public ValidadorCliente()
        {
            RuleFor(c => c.Nome)
                .NotEmpty().WithMessage("O nome do cliente é obrigatório.")
                .MinimumLength(6).WithMessage("O nome deve ter pelo menos 6 caracteres.");

            RuleFor(c => c.DataNascimento)
                .NotNull().WithMessage("A data de nascimento é obrigatória.")
                .Must(data => data < DateTime.Now).WithMessage("A data de nascimento deve ser menor do que a data atual.");

            RuleFor(c => c.Telefone)
                .NotEmpty().WithMessage("O telefone do cliente é obrigatório.")
                .Matches("^[0-9]{11}$").WithMessage("O telefone deve ter exatamente 11 números. Ex: 21999990000");

            RuleFor(c => c.Cpf)
                .NotEmpty().WithMessage("O cpf do cliente é obrigatório.")
                .Matches("^[0-9]{11}$").WithMessage("O cpf deve ter exatamente 11 números. Ex: 12345678900");

            RuleFor(c => c.Email)
                .NotEmpty().WithMessage("O email do cliente é obrigatório.")
                .EmailAddress().WithMessage("O email do cliente deve conter um endereço válido.");
        }
    }
}
