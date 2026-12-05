using System;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.BossRush;

internal class BuffScrollItemData
{
	public int BuffId;

	public bool ChangeAble = true;

	public BossRushBuffSelectionStatus State;

	public bool Selected;

	public bool SelectedAtStart;

	public Action<BuffScrollItemData> OnClickToggle = (BuffScrollItemData data) =>
	{
	};

	public Func<BuffScrollItemData, bool>? CheckClickAble;
}
