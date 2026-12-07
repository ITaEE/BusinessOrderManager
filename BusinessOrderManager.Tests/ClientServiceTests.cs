using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using BusinessOrderManager.Models;
using BusinessOrderManager.Repositories;
using BusinessOrderManager.Services;
using BusinessOrderManager.Interfaces;

namespace BusinessOrderManager.Tests
{
    [TestClass]
    public class ClientServiceTests
    {
        private FakeRepository<Client> _clientRepository;
        private IRepository<Order> _orderRepository;
        private ClientService _clientService;

        [TestInitialize]
        public void Setup()
        {
            _clientRepository = new FakeRepository<Client>();
            _orderRepository = new FakeRepository<Order>();

            _clientService = new ClientService(_clientRepository, _orderRepository);
        }

        [TestMethod]
        public void AddClient_ValidClient_AddsClient()
        {
            
            Client client = new Client
            {
                Id = 1
            };
            _clientService.AddClient(client);
            Assert.AreEqual(1, _clientRepository.Count);
            Assert.AreEqual(1, _clientRepository.AddCallCount);
        }

        [TestMethod]
        public void AddClient_NullClient_ThrowsArgumentNullException()
        {
            Assert.ThrowsException<ArgumentNullException>(() => _clientService.AddClient(null));
            Assert.AreEqual(0, _clientRepository.AddCallCount);
        }

        [TestMethod]
        public void RemoveClient_ClientHasOrders_ThrowsInvalidOperationException()
        {
            
            Client client = new Client
            {
                Id = 1
            };
            _clientRepository.Add(client);
            Order order = new Order
            {
                Id = 1,
            };
            order.AssignClient(1);
            _orderRepository.Add(order);
            Assert.ThrowsException<InvalidOperationException>(() => _clientService.RemoveClient(client));
            Assert.AreEqual(0, _clientRepository.RemoveCallCount);
        }

        [TestMethod]
        public void RemoveClient_ClientHasNoOrders_RemovesClient()
        {
            
            Client client = new Client
            {
                Id = 1
            };
            _clientRepository.Add(client);

            bool removed = _clientService.RemoveClient(client);
            Assert.IsTrue(removed);
            Assert.AreEqual(1, _clientRepository.RemoveCallCount);

        }
    }
}
