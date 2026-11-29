namespace CSharpScript.Game.Module.Activity.ActivityContent.RoadBook;

public interface IRoadBookLevelData
{
	int Id { get; set; }

	int Level { get; set; }

	int AccumulateExp { get; set; }

	int TargetExp { get; set; }
}
