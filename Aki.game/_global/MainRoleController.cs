using System;
using Aki.Protocol;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Google.Protobuf;

[Controller(0)]
public class MainRoleController : UiControllerBase
{
	private static MainRoleController? _Instance;

	public static MainRoleController Instance => _Instance;

	protected override void OnAddOpenViewCheckFunction()
	{
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.RoleGenderChangeView, CanOpenView, "MainRoleController.CanOpenView");
	}

	protected override void OnRemoveOpenViewCheckFunction()
	{
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.RoleGenderChangeView, CanOpenView);
	}

	private bool CanOpenView(EUiViewName viewName, object? param)
	{
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		bool? flag = ((baseCharacter == null) ? ((bool?)null) : ((EntityComponent)baseCharacter.CharacterActorComponent).Entity.GetComponent<BaseTagComponent>()?.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"]));
		bool flag2 = GameModeController.Instance.IsInInstance();
		if (flag == true)
		{
			ScrollingTipsController.Instance.ShowTipsByText(TextConfig.Instance.GetTextById("CanNotTransferInFight"));
			return false;
		}
		if (flag2)
		{
			ScrollingTipsController.Instance.ShowTipsByText(TextConfig.Instance.GetTextById("CanNotTransferInInstance"));
			return false;
		}
		if (!SubPackageDownLoadModel.Instance.CheckGenderHaveSubPackage())
		{
			return false;
		}
		return true;
	}

	public bool IsCanChangeRole(int roleId)
	{
		int[] canChangeRoleIdList = RoleModel.Instance.GetCanChangeRoleIdList();
		int num = canChangeRoleIdList.Length;
		for (int i = 0; i < num; i++)
		{
			if (canChangeRoleIdList[i] == roleId)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsMainRole(int roleId)
	{
		if (RoleModel.Instance.IsMainRole(roleId))
		{
			return true;
		}
		return false;
	}

	public void SendRoleSexChangeRequest(int sex)
	{
		RoleSexChangeRequest val = RoleSexChangeRequest.Create();
		val.Sex = sex;
		Net.Instance.Call((ERequestMessageId)17543, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			RoleSexChangeResponse val2 = (RoleSexChangeResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 0)
				{
					WorldLevelModel.Instance.Sex = val2.Sex;
					RequestNewRoleInfo();
					EventSystem.Instance.Emit(EEventName.OnRoleChangeEnd);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 23208);
				}
			}
		}), 0);
	}

	public void SendRoleElementChangeRequest(int elementType)
	{
		RoleElementChangeRequest val = RoleElementChangeRequest.Create();
		val.ElementType = elementType;
		Net.Instance.Call((ERequestMessageId)29639, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			RoleElementChangeResponse val2 = (RoleElementChangeResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 17531);
				}
				else
				{
					EventSystem.Instance.Emit(EEventName.OnRoleChangeEnd);
					RequestNewRoleInfo();
				}
			}
		}), 0);
	}

	private void RequestNewRoleInfo()
	{
		FormationController.Instance.RefreshMainRoleInfo();
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)18718, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			RoleChangeNotify val = (RoleChangeNotify)msg;
			int sourceRoleId = val.SourceRoleId;
			roleInfo roleInfo = val.RoleInfo;
			RoleModel.Instance.RoleChange(sourceRoleId, roleInfo);
		}));
		Net.Instance.Register((ENotifyMessageId)20322, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			RoleChangeUnlockNotify val = (RoleChangeUnlockNotify)msg;
			if (val != null)
			{
				int[] array = new int[val.UnlockRoleIds.Count];
				for (int i = 0; i < val.UnlockRoleIds.Count; i++)
				{
					array[i] = val.UnlockRoleIds[i];
				}
				RoleModel.Instance.UpdateCanChangeRoleIdList(array);
				MainRoleModel.Instance.UpdateCanChangeSexTime(val.CanChangeSexTime);
			}
		}));
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)18718);
		Net.Instance.UnRegister((ENotifyMessageId)20322);
	}

	public static MainRoleController GetOrCreateInstance()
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
		_Instance = new MainRoleController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MainRoleController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
