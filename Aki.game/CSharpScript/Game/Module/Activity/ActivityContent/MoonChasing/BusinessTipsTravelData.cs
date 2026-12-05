using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MoonChasing;

public class BusinessTipsTravelData : IBusinessTipsTravelData
{
	public List<int> RoleList { get; set; } = new List<int>();

	public List<int> LastLevelList { get; set; } = new List<int>();

	public int DelegateId { get; set; }
}
