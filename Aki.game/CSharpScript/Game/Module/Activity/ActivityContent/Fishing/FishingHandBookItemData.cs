using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingHandBookItemData : IFishingHandBookItemData
{
	public int Id { get; set; }

	public int Type { get; set; }

	public int Time { get; set; }

	public List<int> Tech { get; set; }

	public List<int> Area { get; set; }

	public int HandBookId { get; set; }

	public FishingHandBookItemData()
	{
		Tech = new List<int>();
		Area = new List<int>();
	}
}
