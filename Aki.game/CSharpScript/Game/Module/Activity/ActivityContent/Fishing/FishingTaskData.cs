using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingTaskData
{
	public int TaskId;

	public EActivityTaskState Status = EActivityTaskState.Active;

	public int JumpId;

	public int Current;

	public int Target;

	public string TitleTextId = "";

	public List<TItem> RewardList = new List<TItem>();

	public Action<int>? ReceiveDelegate;
}
