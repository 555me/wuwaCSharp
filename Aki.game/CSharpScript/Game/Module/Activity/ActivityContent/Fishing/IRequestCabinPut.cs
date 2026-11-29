using System;
using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public interface IRequestCabinPut
{
	CabinType Type { get; set; }

	int? RequestId { get; set; }

	List<FishingItemInfo> LeftDataList { get; set; }

	List<FishingItemInfo> RightDataList { get; set; }

	int? RemoveIncId { get; set; }

	Action<bool>? Callback { get; set; }
}
