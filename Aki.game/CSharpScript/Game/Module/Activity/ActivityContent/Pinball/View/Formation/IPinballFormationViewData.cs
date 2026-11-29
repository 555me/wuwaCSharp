namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Formation;

public interface IPinballFormationViewData
{
	int LevelId { get; set; }

	bool? IsRestart { get; set; }

	bool? IfReturnToPinballMainView { get; set; }
}
