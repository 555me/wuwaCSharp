namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball;

public interface IPinballMainRootViewOpenParam
{
	string ChildView { get; set; }

	int? LevelId { get; set; }

	bool? IsFromInstanceDungeon { get; set; }
}
