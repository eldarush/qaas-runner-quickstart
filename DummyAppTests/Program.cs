using QaaS.Common.Assertions.CommonAssertionsConfigs.Delay;
using QaaS.Common.Assertions.CommonAssertionsConfigs.Hermetic;
using QaaS.Common.Assertions.Delay;
using QaaS.Common.Assertions.Hermetic;
using QaaS.Common.Generators.ConfigurationObjects.FromExternalSourceConfigurations;
using QaaS.Common.Generators.FromExternalSourceGenerators;
using QaaS.Framework.Policies;
using QaaS.Framework.Policies.ConfigurationObjects;
using QaaS.Framework.Protocols.ConfigurationObjects.RabbitMq;
using QaaS.Framework.SDK;
using QaaS.Framework.SDK.DataSourceObjects;
using QaaS.Framework.Serialization;
using QaaS.Runner;
using QaaS.Runner.Assertions.ConfigurationObjects;
using QaaS.Runner.Sessions.Actions.Consumers.Builders;
using QaaS.Runner.Sessions.Actions.Publishers.Builders;
using QaaS.Runner.Sessions.Session.Builders;

Directory.SetCurrentDirectory(AppContext.BaseDirectory);

var effectiveArgs = args.Length == 0
    ? ["run", "test.qaas.yaml", "--no-env"]
    : args;

var runner = Bootstrap.New(effectiveArgs);
var executionBuilder = runner.ExecutionBuilders.Single();

var fromFileSystemTestDataConfiguration = new FromFileSystemConfig
{
    DataArrangeOrder = DataArrangeOrder.AsciiAsc,
    FileSystem = new FileSystemConfig
    {
        Path = "TestData"
    }
};

var fromFileSystemTestData =
    new DataSourceBuilder().Named("FromFileSystemTestData").HookNamed(nameof(FromFileSystem))
        .Configure(fromFileSystemTestDataConfiguration);

var rabbitMqConfiguration = new BaseRabbitMqConfig
{
    Host = "127.0.0.1",
    Username = "admin",
    Password = "admin",
    VirtualHost = "/",
    Port = 5672
};

var amqpPublisher = new PublisherBuilder().Named("Publisher")
    .AddDataSource("FromFileSystemTestData")
    .AddPolicy(new PolicyBuilder().Configure(new LoadBalancePolicyConfig
    {
        Rate = 50
    }))
    .Configure(new RabbitMqSenderConfig
    {
        Host = rabbitMqConfiguration.Host,
        Username = rabbitMqConfiguration.Username,
        Password = rabbitMqConfiguration.Password,
        RoutingKey = "/",
        Port = rabbitMqConfiguration.Port,
        ExchangeName = "input"
    });

var amqpConsumer = new ConsumerBuilder().Named("Consumer")
    .Configure(new RabbitMqReaderConfig
    {
        Host = rabbitMqConfiguration.Host,
        Username = rabbitMqConfiguration.Username,
        Password = rabbitMqConfiguration.Password,
        RoutingKey = "/",
        Port = rabbitMqConfiguration.Port,
        ExchangeName = "output"
    })
    .WithTimeout(5000)
    .WithDeserializer(new DeserializeConfig
    {
        Deserializer = SerializationType.Json
    });

var session = new SessionBuilder().Named("RabbitMqExchangeWithFromFileSystemTestData")
    .AddPublisher(amqpPublisher)
    .AddConsumer(amqpConsumer);

var hermeticsConfiguration = new HermeticByInputOutputPercentageConfiguration
{
    OutputNames = [amqpConsumer.Name!],
    InputNames = [amqpPublisher.Name!],
    ExpectedPercentage = 100
};

var hermetics = new AssertionBuilder
    {
        AssertionInstance = null!,
        Reporter = null!
    }
    .Named("HermeticByInputOutputPercentage")
    .AddSessionName(session.Name!)
    .HookNamed(nameof(HermeticByInputOutputPercentage))
    .Configure(hermeticsConfiguration);

var delayConfiguration = new DelayByChunksConfiguration
{
    Output = new Chunk
    {
        Name = amqpConsumer.Name!,
        ChunkSize = 1
    },
    Input = new Chunk
    {
        Name = amqpPublisher.Name!,
        ChunkSize = 1
    },
    MaximumDelayMs = 5000
};

var delay = new AssertionBuilder
    {
        AssertionInstance = null!,
        Reporter = null!
    }
    .Named("DelayByChunks")
    .AddSessionName(session.Name!)
    .HookNamed(nameof(DelayByChunks))
    .Configure(delayConfiguration);

executionBuilder
    .WithMetadata(new MetaDataConfig
    {
        Team = "Smoke",
        System = "DummyApp"
    })
    .AddSession(session)
    .AddDataSource(fromFileSystemTestData)
    .AddAssertion(delay)
    .AddAssertion(hermetics);

runner.Run();
