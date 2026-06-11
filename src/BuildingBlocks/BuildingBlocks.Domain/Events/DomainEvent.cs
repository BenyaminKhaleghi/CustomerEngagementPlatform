namespace BuildingBlocks.Domain.Events
{
    public abstract record DomainEvent : IDomainEvent
    {
        public DomainEvent()
        {
            OccurredOnUts = DateTime.UtcNow;
        }

        public DateTime OccurredOnUts { get; }
    }
}
