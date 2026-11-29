using System;

public class AbyssDangoItemData
{
	public int DangoId;

	public int PlayerId;

	public int RoleId;

	public bool SelectState;

	public Action<AbyssDangoItemData> OnSelectCallBack = (AbyssDangoItemData _) =>
	{
	};
}
