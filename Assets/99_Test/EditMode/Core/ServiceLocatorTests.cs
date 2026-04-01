// Assets/Tests/EditMode/Core/ServiceLocatorTests.cs
using NUnit.Framework;
using AcelRPG.Core;

namespace AcelRPG.Tests.Core
{
    public class ServiceLocatorTests
    {
        private interface ITestService { string GetValue(); }
        private class TestService : ITestService { public string GetValue() => "test"; }

        [SetUp]
        public void SetUp()
        {
            ServiceLocator.Reset();
        }

        [Test]
        public void Register_And_Get_Returns_Service()
        {
            var service = new TestService();
            ServiceLocator.Register<ITestService>(service);
            var result = ServiceLocator.Get<ITestService>();
            Assert.AreEqual("test", result.GetValue());
        }

        [Test]
        public void Get_Unregistered_Throws()
        {
            Assert.Throws<System.InvalidOperationException>(
                () => ServiceLocator.Get<ITestService>()
            );
        }

        [Test]
        public void Register_Duplicate_Overwrites()
        {
            var service1 = new TestService();
            var service2 = new TestService();
            ServiceLocator.Register<ITestService>(service1);
            ServiceLocator.Register<ITestService>(service2);
            var result = ServiceLocator.Get<ITestService>();
            Assert.AreSame(service2, result);
        }
    }
}
