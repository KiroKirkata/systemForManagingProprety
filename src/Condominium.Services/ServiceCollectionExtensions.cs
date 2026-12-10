using Condominium.Services.Admin;
using Condominium.Services.Apartments;
using Condominium.Services.Dashboard;
using Condominium.Services.Events;
using Condominium.Services.Expenses;
using Condominium.Services.Fees;
using Condominium.Services.Issues;
using Condominium.Services.Notifications;
using Condominium.Services.Payments;
using Condominium.Services.Reports;
using Condominium.Services.Votings;
using Microsoft.Extensions.DependencyInjection;

namespace Condominium.Services;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCondominiumServices(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<IAccessScope, AccessScope>();

        // Strategy pattern: fee calculation and vote weight.
        services.AddSingleton<IFeeCalculationStrategy, PerApartmentFeeStrategy>();
        services.AddSingleton<IFeeCalculationStrategy, PerResidentFeeStrategy>();
        services.AddSingleton<IFeeCalculationStrategy, PerIdealShareFeeStrategy>();
        services.AddSingleton<FeeCalculator>();
        services.AddSingleton<IVoteWeightStrategy, IdealShareVoteWeight>();
        services.AddSingleton<IVoteWeightStrategy, EqualVoteWeight>();
        services.AddSingleton<VoteWeightCalculator>();

        // Observer pattern: domain events and their handlers.
        services.AddScoped<IDomainEventPublisher, DomainEventPublisher>();
        services.AddScoped<NotificationHandlers>();
        services.AddScoped<IDomainEventHandler<FeesGenerated>>(sp => sp.GetRequiredService<NotificationHandlers>());
        services.AddScoped<IDomainEventHandler<PaymentRecorded>>(sp => sp.GetRequiredService<NotificationHandlers>());
        services.AddScoped<IDomainEventHandler<IssueCreated>>(sp => sp.GetRequiredService<NotificationHandlers>());
        services.AddScoped<IDomainEventHandler<IssueStatusChanged>>(sp => sp.GetRequiredService<NotificationHandlers>());
        services.AddScoped<IDomainEventHandler<VotingCreated>>(sp => sp.GetRequiredService<NotificationHandlers>());
        services.AddScoped<IDomainEventHandler<VotingClosed>>(sp => sp.GetRequiredService<NotificationHandlers>());
        services.AddScoped<IDomainEventHandler<ResidentLinkRequested>>(sp => sp.GetRequiredService<NotificationHandlers>());
        services.AddScoped<IDomainEventHandler<ResidentLinkDecided>>(sp => sp.GetRequiredService<NotificationHandlers>());

        services.AddScoped<IPaymentAllocationService, PaymentAllocationService>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<IBillingService, BillingService>();
        services.AddScoped<IApartmentService, ApartmentService>();
        services.AddScoped<IResidentLinkService, ResidentLinkService>();
        services.AddScoped<IIssueService, IssueService>();
        services.AddScoped<IVotingService, VotingService>();
        services.AddScoped<IExpenseService, ExpenseService>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IBuildingAdminService, BuildingAdminService>();
        services.AddScoped<ITariffAdminService, TariffAdminService>();
        services.AddScoped<IUserAdminService, UserAdminService>();
        return services;
    }
}
