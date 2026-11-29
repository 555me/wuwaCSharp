namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Formation;

public class PinballFormationViewData : IPinballFormationViewData
{
	public int LevelId { get; set; }

	public bool? IsRestart { get; set; }

	public bool? IfReturnToPinballMainView { get; set; }
}
