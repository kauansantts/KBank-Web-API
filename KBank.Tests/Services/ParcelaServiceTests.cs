using KBank.Tests.Helpers;
using KBank_Web_API.Models;
using KBank_Web_API.Models.Enums;
using KBank_Web_API.Repositories;
using KBank_Web_API.Service;
using Microsoft.AspNetCore.Identity;
using Moq;


namespace KBank.Tests.Services
{
    public class ParcelaServiceTests
    {
        [Fact]
        public async Task ProcessarParcelaId_DeveRetornar_parcela()
        {
            //Arrange (Criar o Mock, configurar o retorno e instanciar a classe real.)
            var repoParcelaMock = new Mock<IParcelaRepository>();
            var repoTransacaoMock = new Mock<ITransacaoRepository>();
            var userMock = new UserManagerMockHelper().Criar();//Ele representa o serviço responsável por gerenciar usuários. Será utilizado pelo ParcelaService para executar o UpdateAsync().

            var parcelaService = new ParcelaService(repoParcelaMock.Object, repoTransacaoMock.Object, userMock.Object);
            var parcelaEsperada = new Parcela()
            {
                ParcelaId = 79,
                CategoriaParcela = CategoriaEnum.livre,
                Descricao = "null",
                ValorParcela = 250,
                TipoParcela = TipoEnum.Despesa,
                Processada = false
            };
            var userEsperado = new ApplicationUser()
            {
                Id = "27",
                SaldoUser = 1000
            };
            var transacaoEsperada = new Transacao()
            {
                DataTransacao = parcelaEsperada.DataParcela,
                Identificador = IdentificadorEnum.CompraParcelada,
                CategoriaTransacao = parcelaEsperada.CategoriaParcela,
                Descricao = parcelaEsperada.Descricao,
                ValorTransacao = parcelaEsperada.ValorParcela,
                ParcelaId = parcelaEsperada.ParcelaId,
                TipoTransacao = parcelaEsperada.TipoParcela,
                UsuarioId = userEsperado.Id
            };

            repoParcelaMock.Setup(p => p.GetParcela(79, userEsperado)).ReturnsAsync(parcelaEsperada);
            userMock.Setup(u => u.UpdateAsync(userEsperado)).ReturnsAsync(IdentityResult.Success);
            repoTransacaoMock.Setup(t => t.SaveTransacaoAsync(transacaoEsperada));
            repoParcelaMock.Setup(p => p.SaveChangesAsync(parcelaEsperada));
            //Act  (Chamar o método que queremos testar.)
            var parcelaServiceTeste = await parcelaService.ProcessarParcelasId(parcelaEsperada.ParcelaId, userEsperado);


            //Assert  (Conferir se o resultado foi o esperado.)
            Assert.True(parcelaEsperada.Processada);


        }
    }
}
