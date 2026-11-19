using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using BusinessOrderManager.Models;
using BusinessOrderManager.Repositories;

namespace BusinessOrderManager.Tests
{
    [TestClass]
    public class RepositoryTests
    {
        [TestMethod]
        public void Add_Client_IncreasesCount()
        {
            Repository<Client> repository = new Repository<Client>();
            Client client = new Client
            {
                Id = 1
            };
            repository.Add(client);
            Assert.AreEqual(1, repository.Count);
        }

        [TestMethod]
        public void Add_ClientWithInvalidId_ThrowsArgumentOutOfRangeException()
        {
            Repository<Client> repository = new Repository<Client>();
            Client client = new Client
            {
                Id = 0
            };
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => repository.Add(client));
        }

        [TestMethod]
        public void Add_ClientWithDuplicatId_ThrowsInvalidOperationException()
        {
            Repository<Client> repository = new Repository<Client>();
            Client client1 = new Client
            {
                Id = 1
            };
            repository.Add(client1);
            Client client2 = new Client
            {
                Id = 1
            };
            Assert.ThrowsException<InvalidOperationException>(() => repository.Add(client2));
        }

        [TestMethod]
        public void GetById_ExistingClient_ReturnsCorrectClient()
        {
            Repository<Client> repository = new Repository<Client>();
            Client client = new Client
            {
                Id = 5
            };
            repository.Add(client);
            Client result = repository.GetById(5);
            Assert.AreSame(client, result);
        }

        [TestMethod]
        public void GetById_NonExistingClient_ThrowsKeyNotFoundException()
        {
            Repository<Client> repository = new Repository<Client>();
            Assert.ThrowsException<KeyNotFoundException>(() => repository.GetById(99));
        }

        [TestMethod]
        public void Remove_ExistingClient_RemovesClient()
        {
            Repository<Client> repository = new Repository<Client>();
            Client client = new Client
            {
                Id = 1
            };
            repository.Add(client);
            bool removed = repository.Remove(client);
            Assert.IsTrue(removed);
            Assert.AreEqual(0, repository.Count);
        }
    }
}
