namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingHandBookDesData : IFishingHandBookDesData
{
	public string DesText { get; set; }

	public string DataText { get; set; }

	public bool? IsGolden { get; set; }

	public bool? IsSliver { get; set; }

	public FishingHandBookDesData()
	{
		DesText = "";
		DataText = "";
	}
}
