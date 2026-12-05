namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball;

public class PinballMainRootViewOpenParam : IPinballMainRootViewOpenParam
{
	public string ChildView { get; set; }

	public int? LevelId { get; set; }

	public bool? IsFromInstanceDungeon { get; set; }
}
