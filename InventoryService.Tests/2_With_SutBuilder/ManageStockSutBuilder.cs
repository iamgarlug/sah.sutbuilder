using Moq;
using Sah.SutBuilder.InventoryService.Services.Marketing;
using Sah.SutBuilder.InventoryService.Services.Prediction;
using Sah.SutBuilder.InventoryService.Services.Warehouse;

namespace Sah.SutBuilder.InventoryService.Tests._2_With_SutBuilder
{
    /// <remarks>
    /// Start with ManageStockTests and then come back here.
    ///
    /// Note the mocks are NOT defaulted. If the tester forgets to set something up it should NOT work.
    /// Creating a SutBuilder obviously takes a bit more time up front and can, therefore, be a
    /// heavy handed testing process for some SUTs. My determination to use a SutBuilder normally
    /// follows this pattern: As soon as any test helper needs branching logic or there are multiple
    /// test helpers refactor into a SutBuilder.
    /// </remarks>
    public class ManageStockSutBuilder
    {
        // This is the start of the test context. For this SutBuilder only the product id is here,
        // but there could be other variables or complex objects included.

        /// <summary>
        /// The id of a test product.
        /// </summary>
        public Guid ProductId { get; set; }

        // This is the start of the mocked dependency services. Each service is paired with two
        // methods, one to set the mock and one to set a default version of the mock. If a
        // parent/base class was created for the SutBuilder then these methods could most likely be
        // made into generics. The issue becomes how to access the mocks from the tests in order to
        // override default settings.

        #region MockMarketingService

        /// <summary>
        /// The mocked <see cref="IMarketingService"/>.
        /// </summary>
        public Mock<IMarketingService>? MockMarketingService { get; set; }

        /// <summary>
        /// Sets up the default mocked <see cref="IMarketingService"/>.
        /// </summary>
        /// <returns>The instance of this <see cref="ManageStockSutBuilder"/>.</returns>
        public ManageStockSutBuilder WithDefaultMockMarketingService()
        {
            var mock = new Mock<IMarketingService>();

            // Put setups here.
            mock.Setup(x => x.GetSocialMediaRankingsAsync(ProductId))
                .ReturnsAsync(new SocialMediaRankings()
                {
                    Id = Guid.NewGuid(),
                    // Note these are hardcoded. If they need to be set in a test you can create
                    // properties in the above test context, you can pass them as parameters into
                    // this method, or the test can re-setup the mocked object's method.
                    Instagram = 0.5,
                    TikTok = 0.5,
                    X = 0.5
                });

            return WithMockMarketingService(mock);
        }

        /// <summary>
        /// Sets up the mocked <see cref="IMarketingService"/>.
        /// </summary>
        /// <param name="mock">The mocked <see cref="IMarketingService"/>.</param>
        /// <returns>The instance of this <see cref="ManageStockSutBuilder"/>.</returns>
        public ManageStockSutBuilder WithMockMarketingService(Mock<IMarketingService> mock)
        {
            MockMarketingService = mock;
            return this;
        }

        #endregion

        #region MockPredictionService

        /// <summary>
        /// The mocked <see cref="IPredictionService"/>.
        /// </summary>
        public Mock<IPredictionService>? MockPredictionService { get; set; }

        /// <summary>
        /// Sets up the default mocked <see cref="IPredictionService"/>.
        /// </summary>
        /// <returns>The instance of this <see cref="ManageStockSutBuilder"/>.</returns>
        public ManageStockSutBuilder WithDefaultMockPredictionService()
        {
            var mock = new Mock<IPredictionService>();

            // Put setups here.
            mock.Setup(x => x.PredictSalesAsync(ProductId, It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                .ReturnsAsync((Guid p, DateTime s, DateTime e) => new Popularity()
                {
                    Id = Guid.NewGuid(),
                    ProductId = p,
                    Sales = 750,
                    SalesStart = s,
                    SalesEnd = e,
                });

            return WithMockPredictionService(mock);
        }

        /// <summary>
        /// Sets up the mocked <see cref="IPredictionService"/>.
        /// </summary>
        /// <param name="mock">The mocked <see cref="IPredictionService"/>.</param>
        /// <returns>The instance of this <see cref="ManageStockSutBuilder"/>.</returns>
        public ManageStockSutBuilder WithMockPredictionService(Mock<IPredictionService> mock)
        {
            MockPredictionService = mock;
            return this;
        }

        #endregion

        #region MockWarehouseService

        /// <summary>
        /// The mocked <see cref="IWarehouseService"/>.
        /// </summary>
        public Mock<IWarehouseService>? MockWarehouseService { get; set; }

        /// <summary>
        /// Sets up the default mocked <see cref="IWarehouseService"/>.
        /// </summary>
        /// <returns>The instance of this <see cref="ManageStockSutBuilder"/>.</returns>
        public ManageStockSutBuilder WithDefaultMockWarehouseService()
        {
            var mock = new Mock<IWarehouseService>();

            // Put setups here.
            mock.Setup(x => x.GetCurrentStockAsync(ProductId))
             .ReturnsAsync(new StockDto()
                {
                    Id = Guid.NewGuid(),
                    ProductId = ProductId,
                    Upc = "TestUpc",
                    Amount = 500
                });

            return WithMockWarehouseService(mock);
        }

        /// <summary>
        /// Sets up the mocked <see cref="IWarehouseService"/>.
        /// </summary>
        /// <param name="mock">The mocked <see cref="IWarehouseService"/>.</param>
        /// <returns>The instance of this <see cref="ManageStockSutBuilder"/>.</returns>
        public ManageStockSutBuilder WithMockWarehouseService(Mock<IWarehouseService> mock)
        {
            MockWarehouseService = mock;
            return this;
        }

        #endregion

        /// <summary>
        /// Sets up the context's default data.
        /// </summary>
        /// <remarks>
        /// Normally this MUST be called before WithDefaultMocks. For example with this SutBuilder
        /// the mocked services "Setup" calls reference ProductId. If WithDefaultMocks was called
        /// before WithDefaultData Moq would associate the ProductId with Guid.Empty potentially
        /// causing invalid test contexts that are not initially encountered but are so when
        /// additional tests are later added.
        /// 
        /// An alternative is to do a lazy evaluation in the Setup call. I.e.
        /// mock.Setup(x => x.SomeMethod(It.Is{Guid}(id => id == ProductId)))
        /// </remarks>
        /// <returns>The instance of this <see cref="ManageStockSutBuilder"/>.</returns>
        public ManageStockSutBuilder WithDefaultData()
        {
            ProductId = Guid.NewGuid();
            return this;
        }

        public ManageStockSutBuilder WithDefaultMocks() =>
            this.WithDefaultMockMarketingService()
            .WithDefaultMockPredictionService()
            .WithDefaultMockWarehouseService();

        /// <summary>
        /// Builds the SUT.
        /// </summary>
        /// <remarks>
        /// Null references exceptions intentionally allowed forcing the tester to correctly set up
        /// the context.
        /// </remarks>
        /// <returns>An instance of <see cref="ManageStock"/>.</returns>
        public ManageStock Build() => new ManageStock(
            MockMarketingService!.Object,
            MockPredictionService!.Object,
            MockWarehouseService!.Object);
    }
}