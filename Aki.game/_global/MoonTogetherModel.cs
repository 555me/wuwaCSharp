using System;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;

[Model(0)]
public class MoonTogetherModel : ModelBase
{
	private const int LINKAGE_ROLE_REGION = 1006;

	public bool IsInMoonTogether;

	private int CurInviteRole;

	private int SelectRole;

	public int HandleEntityId;

	private static MoonTogetherModel? _Instance;

	public int CurInviteRoleId => CurInviteRole;

	public static MoonTogetherModel Instance => _Instance;

	public void InviteRole(int roleId)
	{
		SelectRole = roleId;
	}

	public void ExitAndClear()
	{
		IsInMoonTogether = false;
		if (UiManager.Instance.IsViewOpen(EUiViewName.MoonTogetherMainView))
		{
			UiManager.Instance.CloseView(EUiViewName.MoonTogetherMainView);
		}
		if (UiManager.Instance.IsViewOpen(EUiViewName.MoonTogetherInviteView))
		{
			UiManager.Instance.CloseView(EUiViewName.MoonTogetherInviteView);
		}
	}

	public void SendAndSave()
	{
		IsInMoonTogether = true;
		if (CurInviteRole != SelectRole)
		{
			if (CurInviteRole != 0)
			{
				EventSystem.Instance.Emit(EEventName.OnRemoveRideSharingPassenger, CurInviteRole, 1);
			}
			if (SelectRole != 0)
			{
				EventSystem.Instance.Emit(EEventName.OnChangeRideSharingPassenger, SelectRole, 1);
			}
			CurInviteRole = SelectRole;
		}
	}

	public bool IsLinkageRole(int roleId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable vehicleRidingRolesById = MoonTogetherConfig.Instance.GetVehicleRidingRolesById(roleId);
		if (!vehicleRidingRolesById.HasValue)
		{
			return false;
		}
		VehicleRidingRoles valueOrDefault = vehicleRidingRolesById.GetValueOrDefault();
		return valueOrDefault.RegionId == 1006;
	}

	public bool IsLinkageRegion(int regionId)
	{
		return regionId == 1006;
	}

	public void ClearCurInviteRole()
	{
		CurInviteRole = 0;
		SelectRole = 0;
	}

	public static MoonTogetherModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new MoonTogetherModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MoonTogetherModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
