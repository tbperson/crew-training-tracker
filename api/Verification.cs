public class Verification
{
    public int Id { get; private set; }
    public int StaffId { get;  private set; }
    public int StationId { get;  private set; }
    public int VerifiedById { get;  private set; }
    public DateOnly VerifiedAt { get;  private set; }

    public Verification(int id, int staffId, int stationId, int verifiedById, DateOnly verifiedAt)
    {
        Id = id;
        StaffId = staffId;
        StationId = stationId;
        VerifiedById = verifiedById;
        VerifiedAt = verifiedAt;
    }
}