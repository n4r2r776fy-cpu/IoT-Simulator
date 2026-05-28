using Xunit;
using SmartHome.Domain;
using System.Linq;

namespace SmartHome.Tests
{
    public class RepositoryTests
    {
        [Fact]
        public void Add_GetAll_Remove_Behavior()
        {
            var repo = new Repository<LightDevice>();
            var d1 = new LightDevice("d1");
            var d2 = new LightDevice("d2");

            repo.Add(d1);
            repo.Add(d2);
            var all = repo.GetAll().ToList();
            Assert.Equal(2, all.Count);

            var removed = repo.Remove(d1);
            Assert.True(removed);
            all = repo.GetAll().ToList();
            Assert.Single(all);

            var notRemoved = repo.Remove((LightDevice)null);
            Assert.False(notRemoved);
        }
    }
}
