public interface IBuffRecord
{
	long BuffId { get; set; }

	float TimeStamp { get; set; }

	int AreaId { get; set; }

	Vector? Location { get; set; }

	float Damage { get; set; }
}
