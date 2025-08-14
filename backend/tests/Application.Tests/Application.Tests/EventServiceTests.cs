using FluentAssertions;
using Infrastructure;
using Moq;

namespace Application.Tests;

[TestFixture]
public class EventServiceTests
{
    [Test]
    public void GetUpcomingAsync_Throws_On_Invalid_Window()
    {
        var repo = new Mock<IEventRepository>(MockBehavior.Strict);
        var svc = new EventService(repo.Object);

        Func<Task> act = async () => await svc.GetUpcomingAsync(15, CancellationToken.None);
        act.Should().ThrowAsync<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task GetUpcomingAsync_Maps_From_Repo_To_Dtos()
    {
        var now = DateTime.UtcNow;

        var e1 = EventMapBuilder.New()
            .With(e => e.Id, Guid.NewGuid())
            .With(e => e.Name, "TechConf")
            .With(e => e.StartsOn, now.AddDays(5))
            .With(e => e.EndsOn, now.AddDays(5).AddHours(2))
            .With(e => e.Location, "NYC")
            .Build();

        var e2 = EventMapBuilder.New()
            .With(e => e.Id, Guid.NewGuid())
            .With(e => e.Name, "MusicFest")
            .With(e => e.StartsOn, now.AddDays(10))
            .With(e => e.EndsOn, now.AddDays(10).AddHours(4))
            .With(e => e.Location, "LA")
            .Build();

        var repo = new Mock<IEventRepository>();
        repo.Setup(r => r.GetUpcomingAsync(It.IsAny<DateTime>(), TimeSpan.FromDays(30), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<EventMap> { e1, e2 });

        var svc = new EventService(repo.Object);

        var result = await svc.GetUpcomingAsync(30, CancellationToken.None);

        result.Should().HaveCount(2);
        result[0].Name.Should().Be("TechConf");
        result[0].Location.Should().Be("NYC");
        result[0].StartsOn.Should().Be(e1.StartsOn);
        result[0].EndsOn.Should().Be(e1.EndsOn);

        repo.Verify(r => r.GetUpcomingAsync(It.IsAny<DateTime>(), TimeSpan.FromDays(30), It.IsAny<CancellationToken>()), Times.Once);
    }

    private sealed class EventMapBuilder
    {
        private readonly EventMap _e;

        private EventMapBuilder()
        {
            _e = (EventMap)Activator.CreateInstance(typeof(EventMap), nonPublic: true)!;
        }

        public static EventMapBuilder New() => new();

        public EventMapBuilder With<T>(System.Linq.Expressions.Expression<Func<EventMap, T>> prop, T value)
        {
            var member = (prop.Body as System.Linq.Expressions.MemberExpression)!.Member;
            var pi = _e.GetType().GetProperty(member.Name)!;
            pi.SetValue(_e, value);
            return this;
        }

        public EventMap Build() => _e;
    }
}
