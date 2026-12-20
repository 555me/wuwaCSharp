namespace Aki.Game.Game.Module.Activity.ActivityContent.Archipelago;

public interface IArchipelagoLevelData
{
	int Id { get; set; }

	int Level { get; set; }

	int AccumulateExp { get; set; }

	int TargetExp { get; set; }
}
