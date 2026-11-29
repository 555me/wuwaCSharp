using System;
using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public interface IRequestHandleIn
{
	int InteractId { get; set; }

	List<FishingItemInfo> LeftDataList { get; set; }

	List<FishingItemInfo> RightDataList { get; set; }

	int? RemoveIncId { get; set; }

	int ActionIncId { get; set; }

	Action<bool, bool>? Callback { get; set; }
}
