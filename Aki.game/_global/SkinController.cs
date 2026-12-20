using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Ui;
using Google.Protobuf;

[Controller(0)]
public class SkinController : UiControllerBase
{
	private static SkinController? _Instance;

	public static SkinController Instance => _Instance;

	public void OpenObtainSkinView(RewardItemData[] skinRewardList, RewardItemData[] otherRewardList)
	{
		SkinObtainViewData skinObtainViewData = new SkinObtainViewData();
		skinObtainViewData.ObtainSkinData = skinRewardList;
		skinObtainViewData.OtherRewardData = otherRewardList;
		UiManager.Instance.OpenView(EUiViewName.SkinObtainView, skinObtainViewData);
	}

	public void OpenObtainFlySkinView(RewardItemData[] skinRewardList, RewardItemData[] otherRewardList)
	{
		FlySkinObtainViewData flySkinObtainViewData = new FlySkinObtainViewData();
		flySkinObtainViewData.ObtainFlySkinData = new List<RewardItemData>(skinRewardList);
		flySkinObtainViewData.OtherRewardData = new List<RewardItemData>(otherRewardList);
		UiManager.Instance.OpenView(EUiViewName.FlySkinObtainView, flySkinObtainViewData);
	}

	public void OpenBuyRoleSkinDetailView(PayShopGoods[] payShopData)
	{
		List<ShopSkinData> list = new List<ShopSkinData>();
		for (int i = 0; i < payShopData.Length; i++)
		{
			ShopSkinData item = ShopSkinData.Create(payShopData[i]);
			list.Add(item);
		}
		SkinBuyDetailViewData skinBuyDetailViewData = SkinBuyDetailViewData.Create(list);
		skinBuyDetailViewData.SetPreviewTitle("RoleSkinShopTitle_Text");
		UiManager.Instance.OpenView(EUiViewName.SkinBuyDetailView, skinBuyDetailViewData);
	}

	public void OpenBuyRoleSkinPreviewDetailViewByRoleSkinData(List<RoleSkinData> roleSkinData)
	{
		SkinBuyDetailViewData skinBuyDetailViewData = SkinBuyDetailViewData.CreateByRoleSkinData(roleSkinData);
		skinBuyDetailViewData.SetPreviewTitle("RoleSkinPreviewTitle_Text");
		UiManager.Instance.OpenView(EUiViewName.SkinBuyDetailView, skinBuyDetailViewData);
	}

	public void OpenBuyRoleSkinPreviewDetailViewByActivityRoleSkinData(RoleSkinData[] roleSkinData, bool isFemale)
	{
		SkinBuyDetailViewData skinBuyDetailViewData = SkinBuyDetailViewData.CreateByRoleSkinData(new List<RoleSkinData>(roleSkinData));
		skinBuyDetailViewData.SetPreviewTitle("RoleSkinPreviewTitle_Text");
		skinBuyDetailViewData.SetIsActivityReward(value: true);
		if (isFemale)
		{
			skinBuyDetailViewData.SetIndex(1);
		}
		UiManager.Instance.OpenView(EUiViewName.SkinBuyDetailView, skinBuyDetailViewData);
	}

	public void OpenSkinShowView(int skinId)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleSkinConfig = SkinConfig.Instance.GetRoleSkinConfig(skinId);
		if (!roleSkinConfig.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Table", "RoleSkin");
			buffer[1] = ("SkinId", skinId);
			instance.Error((ELogModule)253, (ELogAuthor)118, "[OpenSkinShowView] 无法打开Spine预览：角色皮肤配置缺失", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			RoleSpineButtonClickLogEvent roleSpineButtonClickLogEvent = new RoleSpineButtonClickLogEvent();
			RoleSkin value = roleSkinConfig.Value;
			roleSpineButtonClickLogEvent.i_role_id = value.RoleId;
			roleSpineButtonClickLogEvent.i_skin_id = skinId;
			LogReportController.Instance.LogReport(roleSpineButtonClickLogEvent);
			UiManager.Instance.OpenView(EUiViewName.SkinShowView, skinId);
		}
	}

	public void OpenEquipBuffItemShowView(int itemId, bool optionIsFemale = false)
	{
		int? curSelectMainRoleId = RoleModel.Instance.GetCurSelectMainRoleId();
		if ((curSelectMainRoleId.HasValue && curSelectMainRoleId.GetValueOrDefault() != 0) || 1 == 0)
		{
			RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(curSelectMainRoleId.Value);
			if (roleInstanceById != null)
			{
				RoleSkinData roleSkinData = new RoleSkinData(roleInstanceById.GetRoleSkinId());
				EquipBuffItemDetailViewData equipBuffItemDetailViewData = new EquipBuffItemDetailViewData();
				equipBuffItemDetailViewData.RoleSkinData = roleSkinData;
				equipBuffItemDetailViewData.LoadFromItemId(itemId);
				BuffItemModel.Instance.SetCurrentPreviewItemData(itemId, curSelectMainRoleId.Value);
				UiManager.Instance.OpenView(EUiViewName.EquipBuffItemDetailView, equipBuffItemDetailViewData);
			}
		}
	}

	public void SkipToSkinView(int roleId, EUiTabViewName tabViewName, bool needLoadRole, int selectRoleSkinId = -1, TOpenViewCallBack finishCallback = null, int? selectFlySkinId = null, EFlySkinTab? flySkinTab = null)
	{
		WeaponDataBase weaponDataByRoleDataId = WeaponModel.Instance.GetWeaponDataByRoleDataId(roleId);
		if (weaponDataByRoleDataId is WeaponInstance)
		{
			SkinViewData param = new SkinViewData
			{
				RoleId = roleId,
				WeaponId = (weaponDataByRoleDataId as WeaponInstance).GetIncId().Value,
				TabViewName = tabViewName,
				NeedLoadRole = needLoadRole,
				FlySkinId = selectFlySkinId,
				FlySkinTab = flySkinTab,
				SelectRoleSkinId = selectRoleSkinId
			};
			UiManager.Instance.OpenView(EUiViewName.SkinRootView, param, finishCallback);
		}
	}

	public void SkipToCalabashSkinView(int skinId)
	{
		int? curSelectMainRoleId = RoleModel.Instance.GetCurSelectMainRoleId();
		if ((curSelectMainRoleId.HasValue && curSelectMainRoleId.GetValueOrDefault() != 0) || 1 == 0)
		{
			WeaponDataBase weaponDataByRoleDataId = WeaponModel.Instance.GetWeaponDataByRoleDataId(curSelectMainRoleId.Value);
			if (weaponDataByRoleDataId is WeaponInstance)
			{
				int value = RoleSkinModel.Instance.GetRoleSkinDataByRoleId(curSelectMainRoleId.Value)?.GetItemId() ?? (-1);
				SkinViewData param = new SkinViewData
				{
					RoleId = curSelectMainRoleId.Value,
					WeaponId = (weaponDataByRoleDataId as WeaponInstance).GetIncId().Value,
					TabViewName = EUiTabViewName.CalabashSkinTabView,
					NeedLoadRole = true,
					CalabashSkinId = skinId,
					SelectRoleSkinId = value
				};
				UiManager.Instance.OpenView(EUiViewName.SkinRootView, param);
			}
		}
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnLoadingNetDataDone, (Action)OnLoadingNetDataDone);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnLoadingNetDataDone, (Action)OnLoadingNetDataDone);
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)15606, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			RoleSkinAddNotify val = (RoleSkinAddNotify)msg;
			RoleSkinModel.Instance.UpdateUnlockRoleSkin((IEnumerable<int>)val.SkinIds);
			RoleSkinModel.Instance.UpdateWeaponSkinFirstWearRecord((IEnumerable<int>)val.SkinIds);
			RoleSkinModel.Instance.AddRoleSkinNewFlag((IEnumerable<int>)val.SkinIds);
		}));
		Net.Instance.Register((ENotifyMessageId)28652, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			RoleSkinUpdateNotify val = (RoleSkinUpdateNotify)msg;
			RoleSkinModel.Instance.UpdateUnlockRoleSkinDataFull((IEnumerable<int>)val.SkinIds);
			RoleSkinModel.Instance.UpdateWeaponSkinFirstWearRecord((IEnumerable<int>)val.SkinIds);
		}));
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)15606);
		Net.Instance.UnRegister((ENotifyMessageId)28652);
	}

	private void OnLoadingNetDataDone()
	{
		RoleSkinDataRequest();
	}

	private static void RoleSkinDataRequest()
	{
		RoleSkinRequest val = RoleSkinRequest.Create();
		Net.Instance.Call((ERequestMessageId)19809, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			RoleSkinResponse val2 = (RoleSkinResponse)msg;
			if (val2 != null)
			{
				RoleSkinModel.Instance.UpdateUnlockRoleSkin((IEnumerable<int>)val2.SkinIds);
			}
		}), 0);
	}

	public bool CheckCanWearSkinAndShowTip()
	{
		BaseTagComponent component = ((Entity)SceneTeamModel.Instance.GetCurrentEntity.Entity).GetComponent<BaseTagComponent>();
		if (component.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中"]) || component.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"]))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Text_ForbiddenActionInFight_Text");
			return false;
		}
		if (component.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.正常游泳"]))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Text_ForbiddenActionInSwimming_Text");
			return false;
		}
		if (component.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.攀爬"]))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Text_ForbiddenActionInClimbing_Text");
			return false;
		}
		if (component.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.空中"]))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Text_ForbiddenActionMidair_Text");
			return false;
		}
		return true;
	}

	public static SkinController GetOrCreateInstance()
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
		_Instance = new SkinController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SkinController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
