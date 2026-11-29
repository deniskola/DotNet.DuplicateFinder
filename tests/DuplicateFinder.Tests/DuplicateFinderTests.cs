using DuplicateFinder;

namespace DuplicateFinder.Tests
{
    public class DuplicateFinderTests
    {
        public class User
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
        }

        [Fact]
        public void Find_ShouldReturnDuplicateUsers()
        {
            //Arrange
            var users = new List<User>
            {
                new() { Id = 1, Name = "John", Email = "john@gmail.com" },
                new() { Id = 2, Name = "Mike", Email = "mike@gmail.com" },
                new() { Id = 3, Name = "John", Email = "john@gmail.com" },
                new() { Id = 4, Name = "Anna", Email = "anna@gmail.com" },
                new() { Id = 5, Name = "John", Email = "john@gmail.com" }
            };

            //Act
            var duplicates = DuplicateFinder
                .For(users)
                .MatchBy(x => x.Email)
                .Find();

            //Assert
            Assert.Single(duplicates);
            Assert.Equal(3, duplicates[0].Count);
            Assert.Equal("john@gmail.com", duplicates[0].Key);
        }

        [Fact]
        public void Find_ShouldReturnEmpty_WhenNoDuplicatesExist()
        {
            var users = new List<User>
        {
            new() { Id = 1, Email = "john@gmail.com" },
            new() { Id = 2, Email = "mike@gmail.com" }
        };

            var duplicates = DuplicateFinder
                .For(users)
                .MatchBy(x => x.Email)
                .Find();

            Assert.Empty(duplicates);
        }

        [Fact]
        public void Find_ShouldMatchMultipleProperties()
        {
            var users = new List<User>
        {
            new() { Id = 1, Name = "John", Email = "john@gmail.com" },
            new() { Id = 2, Name = "John", Email = "john@gmail.com" },
            new() { Id = 3, Name = "John", Email = "other@gmail.com" }
        };

            var duplicates = DuplicateFinder
                .For(users)
                .MatchBy(x => new { x.Name, x.Email })
                .Find();

            Assert.Single(duplicates);
            Assert.Equal(2, duplicates[0].Count);
        }
    }
}
