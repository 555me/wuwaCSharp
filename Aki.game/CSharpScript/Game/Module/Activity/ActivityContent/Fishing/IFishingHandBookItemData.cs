using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public interface IFishingHandBookItemData
{
	int Id { get; set; }

	int Type { get; set; }

	int Time { get; set; }

	List<int> Tech { get; set; }

	List<int> Area { get; set; }

	int HandBookId { get; set; }
}
