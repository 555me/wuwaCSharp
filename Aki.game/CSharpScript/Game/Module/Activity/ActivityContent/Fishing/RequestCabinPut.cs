using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class RequestCabinPut : IRequestCabinPut
{
	public CabinType Type
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public int? RequestId { get; set; }

	public List<FishingItemInfo> LeftDataList { get; set; }

	public List<FishingItemInfo> RightDataList { get; set; }

	public int? RemoveIncId { get; set; }

	public Action<bool>? Callback { get; set; }

	public RequestCabinPut()
	{
		LeftDataList = new List<FishingItemInfo>();
		RightDataList = new List<FishingItemInfo>();
	}
}
