namespace CSharpScript.Game.Module.Activity.ActivityContent.Coop;

public class CoopUpGrateViewParams
{
	public CoopActivityData ActivityData { get; set; }

	public int RoleId { get; set; }

	public int PreLevel { get; set; }

	public int NextLevel { get; set; }

	public bool IsMaxLevel { get; set; }

	public bool IsNew { get; set; }
}
