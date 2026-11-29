using System;

internal class BuffScrollItemData
{
	public int BuffId;

	public bool ChangeAble = true;

	public bool Selected;

	public bool SelectedAtStart;

	public Action<BuffScrollItemData>? OnClickToggle;

	public Func<BuffScrollItemData, bool>? CheckClickAble;
}
