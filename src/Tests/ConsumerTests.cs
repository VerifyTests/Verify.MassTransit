namespace Tests;

public class ConsumerTests
{
    #region ConsumerTestAsserts

    [Test]
    public async Task TestWithAsserts()
    {
        using var harness = new InMemoryTestHarness();
        var consumerHarness = harness.Consumer<SubmitOrderConsumer>();

        await harness.Start();
        try
        {
            await harness.InputQueueSendEndpoint
                .Send(
                    new SubmitOrder
                    {
                        OrderId = InVar.Id
                    });

            // did the endpoint consume the message
            await Assert.That(await harness.Consumed.Any<SubmitOrder>()).IsTrue();
            // did the actual consumer consume the message
            await Assert.That(await consumerHarness.Consumed.Any<SubmitOrder>()).IsTrue();
            // the consumer publish the event
            await Assert.That(await harness.Published.Any<OrderSubmitted>()).IsTrue();
            // ensure that no faults were published by the consumer
            await Assert.That(await harness.Published.Any<Fault<SubmitOrder>>()).IsFalse();
        }
        finally
        {
            await harness.Stop();
        }
    }

    #endregion

    #region ConsumerTestVerify

    [Test]
    public async Task TestWithVerify()
    {
        using var harness = new InMemoryTestHarness();
        var consumer = harness.Consumer<SubmitOrderConsumer>();

        await harness.Start();
        try
        {
            await harness.InputQueueSendEndpoint
                .Send(
                    new SubmitOrder
                    {
                        OrderId = InVar.Id
                    });

            await Verify(new
            {
                harness,
                consumer
            });
        }
        finally
        {
            await harness.Stop();
        }
    }

    #endregion

    public class SubmitOrder
    {
        public Guid OrderId { get; init; }
    }

    public class OrderSubmitted
    {
        public Guid OrderId { get; init; }
    }

    class SubmitOrderConsumer :
        IConsumer<SubmitOrder>
    {
        public Task Consume(ConsumeContext<SubmitOrder> context) =>
            context.Publish(
                new OrderSubmitted
                {
                    OrderId = context.Message.OrderId
                });
    }
}
