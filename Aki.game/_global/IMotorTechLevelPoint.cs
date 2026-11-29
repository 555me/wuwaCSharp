public interface IMotorTechLevelPoint
{
	string? Title { get; set; }

	string? Desc { get; set; }

	int TargetLevel { get; set; }

	int CurLevel { get; set; }
}
