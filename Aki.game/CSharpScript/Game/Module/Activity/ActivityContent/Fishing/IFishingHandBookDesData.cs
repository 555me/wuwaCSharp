namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public interface IFishingHandBookDesData
{
	string DesText { get; set; }

	string DataText { get; set; }

	bool? IsGolden { get; set; }

	bool? IsSliver { get; set; }
}
