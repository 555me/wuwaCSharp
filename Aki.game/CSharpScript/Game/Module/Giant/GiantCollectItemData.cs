using System;

namespace CSharpScript.Game.Module.Giant;

public class GiantCollectItemData
{
	public required int ItemId;

	public required bool IsLocked;

	public bool? IsDelivered;

	public required Action<int> OnClick;
}
