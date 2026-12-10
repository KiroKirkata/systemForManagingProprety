namespace Condominium.Services.Events;

// Observer pattern: services publish events, handlers (observers) react without the services knowing them.
public interface IDomainEvent;

public interface IDomainEventHandler<in TEvent> where TEvent : IDomainEvent
{
    Task HandleAsync(TEvent domainEvent);
}

public interface IDomainEventPublisher
{
    Task PublishAsync<TEvent>(TEvent domainEvent) where TEvent : IDomainEvent;
}

public record FeesGenerated(int BuildingId, DateOnly Period, int Count) : IDomainEvent;
public record PaymentRecorded(int ApartmentId, decimal Amount) : IDomainEvent;
public record IssueCreated(int IssueId) : IDomainEvent;
public record IssueStatusChanged(int IssueId) : IDomainEvent;
public record VotingCreated(int VotingId) : IDomainEvent;
public record VotingClosed(int VotingId) : IDomainEvent;
public record ResidentLinkRequested(int ApartmentId, string UserId) : IDomainEvent;
public record ResidentLinkDecided(int ApartmentId, string UserId, bool Approved) : IDomainEvent;
