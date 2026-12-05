using System;
using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class RequestHandleIn : IRequestHandleIn
{
	public int InteractId { get; set; }

	public List<FishingItemInfo> LeftDataList { get; set; }

	public List<FishingItemInfo> RightDataList { get; set; }

	public int? RemoveIncId { get; set; }

	public int ActionIncId { get; set; }

	public Action<bool, bool>? Callback { get; set; }

	public RequestHandleIn()
	{
		LeftDataList = new List<FishingItemInfo>();
		RightDataList = new List<FishingItemInfo>();
	}
}
