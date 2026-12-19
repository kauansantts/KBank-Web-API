using KBank_Web_API.Models;
using KBank_Web_API.Repositories;
using KBank_Web_API.Service;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;

namespace KBank.Tests.Services
{
    public class CompraParceladaServiceTests
    {
        [Fact]
        public async Task CancelarCompra_DeveRetornarCompraCancelada()
        {
            //arrange
            var compraRepo = new Mock<ICompraParceladaRepository>();
            var parcelaRepo = new Mock<IParcelaRepository>();

            var userEsperado = new ApplicationUser()
            {
                Id = "290"
            };

            var compraEsperada = new CompraParcelada()
            {
                CompraParceladaId = 60,
                Cancelada = false,
                Parcelas = new List<Parcela>()
                {
                    new Parcela{ParcelaId = 44, CompraParceladaId = 60, Processada = false},
                    new Parcela{ParcelaId = 45, CompraParceladaId = 60, Processada = false}
                }
            };

            var compraService = new CompraParceladaService(compraRepo.Object, parcelaRepo.Object);

            compraRepo.Setup(c => c.GetCompraAsync(60, userEsperado)).ReturnsAsync(compraEsperada);
            foreach(var parcela in compraEsperada.Parcelas)
            {
                if(parcela.CompraParceladaId == compraEsperada.CompraParceladaId && parcela.Processada == false)
                {
                    parcelaRepo.Setup(p => p.DeletedParcela(parcela)).ReturnsAsync(parcela);
                }
            }

            compraRepo.Setup(c => c.SaveChangesAsync(compraEsperada)).ReturnsAsync(compraEsperada);
            //act
            var resultado = compraService.CancelarCompraParcelada(60, userEsperado);

            //assert
            Assert.True(compraEsperada.Cancelada);


        }
    }
}
