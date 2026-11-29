namespace CSharpScript.Game.Module.Activity.ActivityContent.MoonChasing;

public interface IBusinessTipsShopData
{
	int RoleId { get; set; }

	bool IsMoreSuccessful { get; set; }

	int TrainType { get; set; }

	EditTeamData LastData { get; set; }
}
