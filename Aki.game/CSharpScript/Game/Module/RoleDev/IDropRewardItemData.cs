namespace CSharpScript.Game.Module.RoleDev;

public interface IDropRewardItemData
{
	int ItemId { get; set; }

	int Count { get; set; }

	bool HaveFinish { get; set; }
}
