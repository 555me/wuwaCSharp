using System;

public class RoleBreachSuccessViewData
{
	public int RoleDataId;

	public Action OnMaskClick;

	public RoleBreachSuccessViewData(int roleDataId, Action onMaskClick)
	{
		RoleDataId = roleDataId;
		OnMaskClick = onMaskClick;
	}
}
