namespace Reparationstavlan.Domain;

public class Station
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public StationType Type { get; set; }
    public bool Active { get; set; } = true;

    public List<User> Staff { get; set; } = new();
    public List<RepairJob> Jobs { get; set; } = new();
}

public class User
{
    public Guid Id { get; set; }
    public string Email { get; set; } = "";
    public string Name { get; set; } = "";
    public string? PasswordHash { get; set; }
    public string? ActivationCodeHash { get; set; }
    public DateTime? ActivationExpires { get; set; }
    public Role Role { get; set; }
    // Kunder har ingen station (null).
    public Guid? StationId { get; set; }
    public Station? Station { get; set; }
    public bool Active { get; set; }
    public DateTime? AnonymizedAt { get; set; }

    // Jobb där användaren är kund.
    public List<RepairJob> Jobs { get; set; } = new();
}

public class RepairJob
{
    public Guid Id { get; set; }
    public string Code { get; set; } = "";
    public Guid CustomerId { get; set; }
    public User? Customer { get; set; }
    public Guid StationId { get; set; }
    public Station? Station { get; set; }
    public string Damage { get; set; } = "";
    public JobStatus Status { get; set; } = JobStatus.Inlamnad;
    public DateOnly EstimatedReady { get; set; }
    public string? DateReason { get; set; }
    // Skydd mot samtidiga ändringar. Öka vid varje ändring.
    public int Version { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ClosedAt { get; set; }

    public List<StatusEvent> StatusEvents { get; set; } = new();
    public List<JobComment> Comments { get; set; } = new();
    public Offer? Offer { get; set; }
}

public class StatusEvent
{
    public Guid Id { get; set; }
    public Guid JobId { get; set; }
    public RepairJob? Job { get; set; }
    public JobStatus Status { get; set; }
    public DateTime At { get; set; }
    public Guid? UserId { get; set; }
    public User? User { get; set; }
}

public class JobComment
{
    public Guid Id { get; set; }
    public Guid JobId { get; set; }
    public RepairJob? Job { get; set; }
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public string Text { get; set; } = "";
    public DateTime At { get; set; }
}

public class Offer
{
    public Guid Id { get; set; }
    public Guid JobId { get; set; }
    public RepairJob? Job { get; set; }
    public string Reason { get; set; } = "";
    public OfferAnswer? Answer { get; set; }
    public DateTime? AnsweredAt { get; set; }

    public DiscountCode? DiscountCode { get; set; }
}

public class DiscountCode
{
    public Guid Id { get; set; }
    public Guid OfferId { get; set; }
    public Offer? Offer { get; set; }
    public string Code { get; set; } = "";
    public int Percent { get; set; } = 20;
    public DateOnly Expires { get; set; }
    public bool Used { get; set; }
}
