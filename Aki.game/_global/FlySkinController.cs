using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Google.Protobuf;
using Google.Protobuf.Collections;

public class FlySkinController : UiControllerBase
{
	private static FlySkinController? _Instance;

	public static FlySkinController Instance => _Instance;

	protected override void OnAddEvents()
	{
	}

	protected override void OnRemoveEvents()
	{
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)21502, (Action<IMessage, CallbackStatus>)OnRoleFlyEquipNotify);
		Net.Instance.Register((ENotifyMessageId)26747, (Action<IMessage, CallbackStatus>)OnRoleFlyEquipChangeNotify);
		Net.Instance.Register((ENotifyMessageId)22862, (Action<IMessage, CallbackStatus>)OnFlyEquipAddNotifyNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)21502);
		Net.Instance.UnRegister((ENotifyMessageId)26747);
		Net.Instance.UnRegister((ENotifyMessageId)22862);
	}

	private void OnRoleFlyEquipNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RoleFlyEquipNotify val = (RoleFlyEquipNotify)msg;
		if (val != null)
		{
			FlySkinModel.Instance.UpdateFlySkinEquipDataList((IReadOnlyList<FlyEquipData>)val.DataList);
			EventSystem.Instance.Emit(EEventName.OnRoleFlyEquipNotify);
			EventSystem.Instance.Emit(EEventName.RefreshFlySkinTabRedDot);
			EventSystem.Instance.Emit(EEventName.RefreshFlySkinChildTabRed, EFlySkinType.Paragliding);
			EventSystem.Instance.Emit(EEventName.RefreshFlySkinChildTabRed, EFlySkinType.SoarWing);
		}
	}

	private void OnRoleFlyEquipChangeNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RoleFlyEquipChangeNotify val = (RoleFlyEquipChangeNotify)msg;
		if (val == null)
		{
			return;
		}
		RepeatedField<RoleFlySkinChange> skinChanges = val.SkinChanges;
		foreach (RoleFlySkinChange item in skinChanges)
		{
			FlySkinModel.Instance.EquipFlySkin(item.RoleId, item.SkinId);
		}
		EventSystem.Instance.Emit(EEventName.OnRoleFlyEquipChangeNotify, (IReadOnlyList<RoleFlySkinChange>)skinChanges);
	}

	private void OnFlyEquipAddNotifyNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		FlyEquipAddNotify val = (FlyEquipAddNotify)msg;
		if (val == null)
		{
			return;
		}
		RepeatedField<int> flySkins = val.FlySkins;
		foreach (int item in flySkins)
		{
			FlySkinModel.Instance.AddUnlockSkinId(item);
		}
		UpdateAllRoleSkinRedDot();
		EventSystem.Instance.Emit(EEventName.RefreshFlySkinChildTabRed, EFlySkinType.Paragliding);
		EventSystem.Instance.Emit(EEventName.RefreshFlySkinChildTabRed, EFlySkinType.SoarWing);
		EventSystem.Instance.Emit(EEventName.OnFlyEquipAddNotify, (IReadOnlyList<int>)flySkins);
	}

	public void FlySkinWearRequest(int roleDataId, int skinId)
	{
		if (!SkinController.Instance.CheckCanWearSkinAndShowTip())
		{
			return;
		}
		FlySkinWearRequest val = FlySkinWearRequest.Create();
		val.RoleId = roleDataId;
		val.SkinId = skinId;
		Net.Instance.Call((ERequestMessageId)16100, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			FlySkinWearResponse val2 = (FlySkinWearResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 0)
				{
					FlySkinModel.Instance.EquipFlySkin(roleDataId, skinId);
					EventSystem.Instance.Emit(EEventName.OnFlySkinEquipResponse, roleDataId, skinId);
					ScrollingTipsController.Instance.ShowTipsByTextId("FlySkinReplaceTip");
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 29686);
				}
			}
		}), 0);
	}

	public void FlySkinWearAllRoleRequest(int skinId)
	{
		if (!SkinController.Instance.CheckCanWearSkinAndShowTip())
		{
			return;
		}
		FlySkinWearAllRoleRequest val = FlySkinWearAllRoleRequest.Create();
		val.SkinId = skinId;
		Net.Instance.Call((ERequestMessageId)15614, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			FlySkinWearAllRoleResponse val2 = (FlySkinWearAllRoleResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 0)
				{
					RepeatedField<RoleFlySkinChange> skinChanges = val2.SkinChanges;
					foreach (RoleFlySkinChange item in skinChanges)
					{
						FlySkinModel.Instance.EquipFlySkin(item.RoleId, item.SkinId);
					}
					EventSystem.Instance.Emit(EEventName.OnFlySkinEquipToAllRoleResponse, (IReadOnlyList<RoleFlySkinChange>)skinChanges);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 24309);
				}
			}
		}), 0);
	}

	public void FlySkinUnLoadRequest(int roleDataId, int skinId)
	{
		if (!SkinController.Instance.CheckCanWearSkinAndShowTip())
		{
			return;
		}
		FlySkinUnLoadRequest val = FlySkinUnLoadRequest.Create();
		val.RoleId = roleDataId;
		val.SkinId = skinId;
		Net.Instance.Call((ERequestMessageId)24381, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			FlySkinUnLoadResponse val2 = (FlySkinUnLoadResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 0)
				{
					FlySkinModel.Instance.UnLoadRoleFlySkinBySkinId(roleDataId, skinId);
					EventSystem.Instance.Emit(EEventName.OnFlySkinUnLoadResponse, roleDataId, skinId);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 24163);
				}
			}
		}), 0);
	}

	public void FlySkinAllUnLoadRequest(EFlySkinType skinType)
	{
		if (!SkinController.Instance.CheckCanWearSkinAndShowTip())
		{
			return;
		}
		FlySkinAllUnLoadRequest val = FlySkinAllUnLoadRequest.Create();
		val.SkinType = (int)skinType;
		Net.Instance.Call((ERequestMessageId)27214, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			FlySkinAllUnLoadResponse val2 = (FlySkinAllUnLoadResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 0)
				{
					foreach (int unLoadSkinRole in val2.UnLoadSkinRoles)
					{
						FlySkinModel.Instance.UnLoadRoleFlySkinBySkinType(unLoadSkinRole, skinType);
					}
					EventSystem.Instance.Emit(EEventName.OnFlySkinAllUnLoadResponse, skinType);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 24163);
				}
			}
		}), 0);
	}

	public void UpdateAllRoleSkinRedDot()
	{
		RedDotModel.Instance.GetRedDot(ERedDotName.RoleSkin)?.UpdateAllRedDotData();
	}

	public static FlySkinController GetOrCreateInstance()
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
		_Instance = new FlySkinController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FlySkinController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
