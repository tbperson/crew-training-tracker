public class Verification
{
    public int Id { get; }
    public int StaffId { get; }
    public int StationId { get; }
    public int VerifiedById { get; }
    public DateOnly VerifiedAt { get; }

    public Verification(int id, int staffid, int stationid, int verifiedbyid, DateOnly verifiedat)
    {
        Id = id;
        StaffId = staffid;
        StationId = stationid;
        VerifiedById = verifiedbyid;
        VerifiedAt = verifiedat;
    }
}