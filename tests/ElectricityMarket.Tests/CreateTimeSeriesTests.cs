using ElectricityMarket.Application.Dtos;
using ElectricityMarket.Application.UseCases;
using ElectricityMarket.Domain.Entities;
using ElectricityMarket.Domain.Interfaces;
using Moq;

namespace ElectricityMarket.Tests;

[TestClass]
public sealed class CreateTimeSeriesTests
{
    [TestMethod]
    public async Task ExecuteAsync_ValidRequest_MapsAndReturnsCreatedSeries()
    {
        var repository = new Mock<ITimeSeriesRepository>(MockBehavior.Strict);
        TimeSeries? created = null;
        var createdId = Guid.NewGuid();
        repository.Setup(repo => repo.CreateAsync(It.IsAny<TimeSeries>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((TimeSeries entity, CancellationToken _) =>
            {
                entity.Id = createdId;
                created = entity;
                return entity;
            });
        var useCase = new CreateTimeSeries(repository.Object);
        var zoneId = Guid.NewGuid();
        var destinationId = Guid.NewGuid();
        var start = new DateTime(2026, 12, 3, 10, 0, 0, DateTimeKind.Utc);
        using var cancellation = new CancellationTokenSource();
        var request = new CreateTimeSeriesDto
        {
            Type = TimeSeriesType.Production,
            BiddingZoneId = zoneId,
            DestinationBiddingZoneId = destinationId,
            Unit = "MW",
            Points = [new CreateTimeSeriesPointDto { StartTimeUtc = start, EndTimeUtc = start.AddHours(1), Value = 12.5m }]
        };

        var result = await useCase.ExecuteAsync(request, cancellation.Token);

        Assert.HasCount(0, result.Errors);
        Assert.IsNotNull(created);
        Assert.AreEqual(zoneId, created.BiddingZoneId);
        Assert.AreEqual(destinationId, created.DestinationBiddingZoneId);
        Assert.AreEqual(TimeSeriesType.Production, created.Type);
        Assert.AreEqual("MW", created.Unit);
        var point = created.Points.Single();
        Assert.AreEqual(start, point.StartTimeUtc);
        Assert.AreEqual(start.AddHours(1), point.EndTimeUtc);
        Assert.AreEqual(12.5m, point.Value);
        Assert.IsNotNull(result.TimeSeries);
        Assert.AreEqual(createdId, result.TimeSeries.Id);
        Assert.AreEqual(12.5m, result.TimeSeries.Points.Single().Value);
    }

    [TestMethod]
    public async Task ExecuteAsync_InvalidMetadata_ReturnsErrorsWithoutSaving()
    {
        var repository = new Mock<ITimeSeriesRepository>(MockBehavior.Strict);
        var request = new CreateTimeSeriesDto { Type = (TimeSeriesType)99, Unit = " ", Points = [] };

        var result = await new CreateTimeSeries(repository.Object).ExecuteAsync(request);

        Assert.IsNull(result.TimeSeries);
        Assert.IsTrue(result.Errors.ContainsKey(nameof(request.Type)));
        Assert.IsTrue(result.Errors.ContainsKey(nameof(request.BiddingZoneId)));
        Assert.IsTrue(result.Errors.ContainsKey(nameof(request.Unit)));
        Assert.IsTrue(result.Errors.ContainsKey(nameof(request.Points)));
    }

}
