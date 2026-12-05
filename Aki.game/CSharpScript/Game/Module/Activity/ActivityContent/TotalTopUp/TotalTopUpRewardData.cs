using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;

public class TotalTopUpRewardData
{
	public int Id;

	public int Score;

	public ETotalTopUpRewardState State;

	public List<int> ItemIdList = new List<int>();

	public Dictionary<int, int> ItemMap = new Dictionary<int, int>();

	public int FirstItemId;

	public int FirstItemCount;

	public List<int> PreviewButtonRegistry = new List<int>();

	public TotalTopUpRolePackageData? TotalTopUpRolePackageData;

	public TotalTopUpWeaponPackageData? TotalTopUpWeaponPackageData;
}
