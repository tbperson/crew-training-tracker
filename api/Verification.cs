public class Verification
{
    public int Id { get; private set; }
    public int StaffId { get;  private set; }
    public int StationId { get;  private set; }
    public int VerifiedById { get;  private set; }
    public DateOnly VerifiedAt { get;  private set; }

    public Verification(int id, int staffid, int stationid, int verifiedbyid, DateOnly verifiedat)
    {
        Id = id;
        StaffId = staffid;
        StationId = stationid;
        VerifiedById = verifiedbyid;
        VerifiedAt = verifiedat;
    }
}