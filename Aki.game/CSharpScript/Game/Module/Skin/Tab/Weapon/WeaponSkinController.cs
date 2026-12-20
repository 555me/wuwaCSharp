using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Google.Protobuf;

namespace CSharpScript.Game.Module.Skin.Tab.Weapon;

public class WeaponSkinController : UiControllerBase
{
	private static WeaponSkinController? _Instance;

	public static WeaponSkinController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnLoadingNetDataDone, (Action)OnDataDone);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnLoadingNetDataDone, (Action)OnDataDone);
	}

	private void OnDataDone()
	{
		EquipSkinDataRequest();
	}

	private void EquipSkinDataRequest()
	{
		LoadEquipInfoRequest val = LoadEquipInfoRequest.Create();
		Net.Instance.Call((ERequestMessageId)29826, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			LoadEquipInfoResponse val2 = (LoadEquipInfoResponse)msg;
			if (val2 != null)
			{
				WeaponSkinModel.Instance.NotifyWeaponSkinData((IList<RoleSkinEquipData>?)val2.EquipList);
			}
		}), 0);
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)27225, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			WeaponSkinAddNotify val = (WeaponSkinAddNotify)msg;
			if (val != null)
			{
				if (val.IsLogin)
				{
					WeaponSkinModel.Instance.NotifyAllUnlockSkinData((IList<int>)val.SkinIds);
				}
				else
				{
					WeaponSkinModel.Instance.SetUnlockSkinData((IList<int>)val.SkinIds);
				}
			}
		}));
		Net.Instance.Register((ENotifyMessageId)17822, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			WeaponSkinUnLoadNotify val = (WeaponSkinUnLoadNotify)msg;
			if (val != null)
			{
				WeaponSkinModel.Instance.DeleteWeaponSkinData(val.RoleId);
				Log.Instance.Info((ELogModule)254, (ELogAuthor)10, "武器皮肤卸载成功", new ReadOnlySpan<(string, object)>(("roleId", (object)val.RoleId)));
			}
		}));
		Net.Instance.Register((ENotifyMessageId)15390, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			EntityEquipSkinChangeNotify val = (EntityEquipSkinChangeNotify)msg;
			int num = (int)MathUtils.Instance.LongToNumber(val.EntityId);
			((Entity)CreatureModel.Instance.GetEntity(num).Entity).GetComponent<CharacterWeaponComponent>()?.OnEntityEquipSkinChangeNotify(val);
		}));
		Net.Instance.Register((ENotifyMessageId)20351, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			foreach (EntityFlySkin skinChange in ((EntityFlyEquipChangeNotify)msg).SkinChanges)
			{
				int num = (int)MathUtils.Instance.LongToNumber(skinChange.EntityId);
				CharacterWeaponComponent component = ((Entity)CreatureModel.Instance.GetEntity(num).Entity).GetComponent<CharacterWeaponComponent>();
				if (component == null)
				{
					break;
				}
				component.OnEntitySoarWingOrParaglidingSkinChangeNotify(skinChange);
			}
		}));
		Net.Instance.Register((ENotifyMessageId)23678, (Action<IMessage, CallbackStatus>)OnWeaponSkinUpdateNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)27225);
		Net.Instance.UnRegister((ENotifyMessageId)17822);
		Net.Instance.UnRegister((ENotifyMessageId)15390);
		Net.Instance.UnRegister((ENotifyMessageId)20351);
		Net.Instance.UnRegister((ENotifyMessageId)23678);
	}

	private void SendEquipSkinTakeOnRequest(int roleId, int skinId)
	{
		EquipSkinTakeOnRequest val = EquipSkinTakeOnRequest.Create();
		val.Data = RoleSkinEquipData.Create();
		val.Data.RoleID = roleId;
		val.Data.SkinItemId = skinId;
		Net.Instance.Call((ERequestMessageId)18284, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			EquipSkinTakeOnResponse val2 = (EquipSkinTakeOnResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 0)
				{
					WeaponSkinModel.Instance.EquipWeaponSkinData((IList<RoleSkinEquipData>?)val2.DataList);
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("roleId", roleId);
					buffer[1] = ("skinId", skinId);
					instance.Info((ELogModule)254, (ELogAuthor)10, "武器皮肤装备成功", (ReadOnlySpan<(string, object)>)buffer);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 24441);
				}
			}
		}), 0);
	}

	private void SendEquipSkinUnLoadRequest(int roleId)
	{
		if (roleId <= 0)
		{
			return;
		}
		EquipSkinUnLoadRequest val = EquipSkinUnLoadRequest.Create();
		val.RoleID = roleId;
		Net.Instance.Call((ERequestMessageId)24976, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			EquipSkinUnLoadResponse val2 = (EquipSkinUnLoadResponse)msg;
			if (val2 != null && (int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 29031);
			}
		}), 0);
	}

	public void SendEquipSkinRequest(int roleId, int skinId)
	{
		if (roleId > 0)
		{
			if (skinId == -1)
			{
				SendEquipSkinUnLoadRequest(roleId);
			}
			else
			{
				SendEquipSkinTakeOnRequest(roleId, skinId);
			}
		}
	}

	private void OnWeaponSkinUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		WeaponSkinUpdateNotify val = (WeaponSkinUpdateNotify)msg;
		WeaponSkinModel.Instance.RefreshUnlockSkinData((IList<int>)val.SkinIds);
	}

	public void OpenWeaponSkinShowView(List<int> skinIdList)
	{
		WeaponSkinShowViewData weaponSkinShowViewData = new WeaponSkinShowViewData();
		weaponSkinShowViewData.SkinIdList = skinIdList;
		UiManager.Instance.OpenView(EUiViewName.WeaponSkinShowView, weaponSkinShowViewData);
	}

	public static WeaponSkinController GetOrCreateInstance()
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
		_Instance = new WeaponSkinController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static WeaponSkinController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
