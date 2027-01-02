using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Zwemclub.Data;
using Zwemclub.Data.UnitOfWork;
using Zwemclub.Services.EmailService;
using Zwemclub.Services.WedstrijdInschrijvingService;

namespace ZwemclubTests.Integration;

[TestClass]
[TestCategory("Integration")]
public class WedstrijdInschrijvingServiceIntegrationTests
{
    private const string ConnectionString =
        "Server=(localdb)\\mssqllocaldb;Database=Zwemclub_IntegrationTests;Trusted_Connection=True;MultipleActiveResultSets=true";

}
