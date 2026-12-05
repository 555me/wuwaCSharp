using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MoonChasing;

public interface IBusinessTipsTravelData
{
	List<int> RoleList { get; set; }

	List<int> LastLevelList { get; set; }

	int DelegateId { get; set; }
}
