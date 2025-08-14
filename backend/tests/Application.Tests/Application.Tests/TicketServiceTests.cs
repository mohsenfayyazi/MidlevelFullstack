using FluentAssertions;
using Infrastructure;
using Moq;

namespace Application.Tests;

[TestFixture]
public class TicketServiceTests
{
    [Test]
    public async Task GetByEventIdAsync_Maps_Tickets_To_Dtos()
    {
        var eventId = Guid.NewGuid();

        var t1 = TicketSaleMapBuilder.New()
            .With(t => t.Id, Guid.NewGuid())
            .With(t => t.EventId, eventId)
            .With(t => t.UserId, "u1")
            .With(t => t.PurchaseDate, DateTime.UtcNow.AddDays(-1))
            .With(t => t.PriceInCents, 9900)
            .Build();

        var t2 = TicketSaleMapBuilder.New()
            .With(t => t.Id, Guid.NewGuid())
            .With(t => t.EventId, eventId)
            .With(t => t.UserId, "u2")
            .With(t => t.PurchaseDate, DateTime.UtcNow)
            .With(t => t.PriceInCents, 15000)
            .Build();

        var repo = new Mock<ITicketRepository>();
        repo.Setup(r => r.GetByEventIdAsync(eventId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<TicketSaleMap> { t1, t2 });

        var svc = new TicketService(repo.Object);

        var result = await svc.GetByEventIdAsync(eventId, CancellationToken.None);

        result.Should().HaveCount(2);
        result[0].EventId.Should().Be(eventId);
        result[0].UserId.Should().Be("u1");
        result[1].PriceInCents.Should().Be(15000);

        repo.Verify(r => r.GetByEventIdAsync(eventId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task Top5ByCount_Maps_Rows_To_Dtos()
    {
        var rows = new List<TopByCountRow>
        {
            new() { EventId = Guid.NewGuid(), Name = "A", SalesCount = 50 },
            new() { EventId = Guid.NewGuid(), Name = "B", SalesCount = 20 }
        };

        var repo = new Mock<ITicketRepository>();
        repo.Setup(r => r.GetTop5BySalesCountAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(rows);

        var svc = new TicketService(repo.Object);
        var dtos = await svc.GetTop5ByCountAsync(CancellationToken.None);

        dtos.Should().HaveCount(2);
        dtos[0].Name.Should().Be("A");
        dtos[0].SalesCount.Should().Be(50);
    }

    [Test]
    public async Task Top5ByRevenue_Maps_Rows_To_Dtos()
    {
        var rows = new List<TopByRevenueRow>
        {
            new() { EventId = Guid.NewGuid(), Name = "X", RevenueCents = 120000 },
            new() { EventId = Guid.NewGuid(), Name = "Y", RevenueCents = 90000 }
        };

        var repo = new Mock<ITicketRepository>();
        repo.Setup(r => r.GetTop5ByRevenueAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(rows);

        var svc = new TicketService(repo.Object);
        var dtos = await svc.GetTop5ByRevenueAsync(CancellationToken.None);

        dtos.Should().HaveCount(2);
        dtos[0].Name.Should().Be("X");
        dtos[0].RevenueCents.Should().Be(120000);
    }

    private sealed class TicketSaleMapBuilder
    {
        private readonly TicketSaleMap _t;

        private TicketSaleMapBuilder()
        {
            _t = (TicketSaleMap)Activator.CreateInstance(typeof(TicketSaleMap), nonPublic: true)!;
        }

        public static TicketSaleMapBuilder New() => new();

        public TicketSaleMapBuilder With<T>(System.Linq.Expressions.Expression<Func<TicketSaleMap, T>> prop, T value)
        {
            var member = (prop.Body as System.Linq.Expressions.MemberExpression)!.Member;
            var pi = _t.GetType().GetProperty(member.Name)!;
            pi.SetValue(_t, value);
            return this;
        }

        public TicketSaleMap Build() => _t;
    }
}
