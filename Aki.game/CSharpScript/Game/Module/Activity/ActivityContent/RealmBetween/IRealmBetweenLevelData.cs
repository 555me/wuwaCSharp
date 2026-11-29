namespace CSharpScript.Game.Module.Activity.ActivityContent.RealmBetween;

public interface IRealmBetweenLevelData
{
	int Id { get; set; }

	int Level { get; set; }

	int AccumulateExp { get; set; }

	int TargetExp { get; set; }
}
