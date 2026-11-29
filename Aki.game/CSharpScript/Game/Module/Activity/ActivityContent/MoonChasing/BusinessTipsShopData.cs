namespace CSharpScript.Game.Module.Activity.ActivityContent.MoonChasing;

public class BusinessTipsShopData : IBusinessTipsShopData
{
	public int RoleId { get; set; }

	public bool IsMoreSuccessful { get; set; }

	public int TrainType { get; set; }

	public EditTeamData LastData { get; set; }
}
