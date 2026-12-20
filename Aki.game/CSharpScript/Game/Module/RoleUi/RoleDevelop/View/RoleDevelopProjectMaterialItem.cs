using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.InstanceDungeon.ExchangeReward;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

public class RoleDevelopProjectMaterialItem : GridProxyAbstract<RoleDevelopProjectMaterialItemData>
{
	private enum EComponentType
	{
		TxtTitle,
		TxtMatLimit,
		HorizontalLayoutContent,
		ItemBaseB,
		ItemBtnConfirm,
		ItemPanelNotObtained,
		ItemFinishTag,
		TextNoMaterial,
		ItemSupplement,
		ItemDouble,
		BtnFunctionA2,
		BtnCommon
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevelopProjectMaterialItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevelopProjectMaterialItem roleDevelopProjectMaterialItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleDevelopProjectMaterialItem.ButtonConfirm = new ButtonItem();
					UniTask val = roleDevelopProjectMaterialItem.ButtonConfirm.CreateThenShowByActorAsync(((UActorComponent)roleDevelopProjectMaterialItem.GetItem(4)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				roleDevelopProjectMaterialItem.ButtonConfirm.SetFunction(roleDevelopProjectMaterialItem.OnClickJump);
				roleDevelopProjectMaterialItem.MaterialItemLayout = new GenericLayout<RoleDevelopProjectMaterialListItem, RoleDevelopNeedItem>((UUILayoutBase)(object)roleDevelopProjectMaterialItem.GetHorizontalLayout(2), roleDevelopProjectMaterialItem.CreateMaterialItem);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private const int FocusSearchMaxDepth = 16;

	private RoleDevelopProjectMaterialItemData ItemData;

	private ButtonItem ButtonConfirm;

	private GenericLayout<RoleDevelopProjectMaterialListItem, RoleDevelopNeedItem> MaterialItemLayout;

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (11, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (10, new Action(OnMapClick));
		num++;
		span2[num] = (11, new Action(OnMapClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		EventSystem.Instance.Add<EInputControllerMainType, EInputControllerMainType>(EEventName.InputControllerMainTypeChange, OnInputControllerMainTypeChange);
		EventSystem.Instance.Add(EEventName.UpdateNavigationListener, (Action)OnNavigationFocusChange);
		EventSystem.Instance.Add(EEventName.ResetNavigationListener, (Action)OnNavigationFocusChange);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove<EInputControllerMainType, EInputControllerMainType>(EEventName.InputControllerMainTypeChange, OnInputControllerMainTypeChange);
		EventSystem.Instance.Remove(EEventName.UpdateNavigationListener, (Action)OnNavigationFocusChange);
		EventSystem.Instance.Remove(EEventName.ResetNavigationListener, (Action)OnNavigationFocusChange);
	}

	private void OnInputControllerMainTypeChange(EInputControllerMainType last, EInputControllerMainType now)
	{
		if (ItemData != null && IsUiActiveInHierarchy())
		{
			RefreshMapButtonState();
		}
	}

	private void OnNavigationFocusChange()
	{
		if (ItemData != null && IsUiActiveInHierarchy())
		{
			RefreshMapButtonState();
		}
	}

	private bool IsNavigationFocusOnSelf()
	{
		AActor rootActor = GetRootActor();
		if (rootActor == null || !((UnrealObject)rootActor).IsValid())
		{
			return false;
		}
		TsUiNavigationBehaviorListener? currentNavigationFocusListener = UiNavigationNewController.Instance.GetCurrentNavigationFocusListener();
		AActor val = ((currentNavigationFocusListener != null) ? ((UActorComponent)currentNavigationFocusListener).GetOwner() : null);
		int num = 0;
		while (val != null && num < 16)
		{
			if (val == rootActor)
			{
				return true;
			}
			val = val.GetAttachParentActor();
			num++;
		}
		return false;
	}

	private bool RefreshMapButtonState()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		bool flag = ShouldShowMapButton();
		UUIButtonComponent? button = GetButton(10);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(flag && !Info.Instance.IsInGamepad());
			}
		}
		UUIButtonComponent? button2 = GetButton(11);
		if (button2 != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(flag && Info.Instance.IsInGamepad() && IsNavigationFocusOnSelf());
			}
		}
		return flag;
	}

	public override void Refresh(RoleDevelopProjectMaterialItemData data, bool isSelected, int gridIndex)
	{
		ItemData = data;
		RefreshContent();
	}

	private void RefreshContent()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		RoleDevelopProjectMaterialItemData itemData = ItemData;
		RoleDevelopItemGroup groupItem = itemData.GroupItem;
		Nullable typeManageConfig = RoleDevConfig.Instance.GetTypeManageConfig((int)groupItem.Type);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(0);
		RoleDevTypeManage value = typeManageConfig.Value;
		instance.SetLocalTextNew(text, value.TypeDescribe);
		List<RoleDevelopNeedItem> data = RoleDevelopUtil.SortItemsByQuality(new List<RoleDevelopNeedItem>(groupItem.Items));
		MaterialItemLayout.RefreshByData(data);
		RefreshWeeklyMaterialText(itemData);
		bool flag = RoleDevelopUtil.CheckIsItemsHaveUnknownMaterial(groupItem.Items);
		bool flag2 = RoleDevelopUtil.CheckIsAllNeedItemsEnough(groupItem.Items);
		bool showMapButton = RefreshMapButtonState();
		GetItem(6).SetUIActive(flag2 && !flag);
		ButtonConfirm.SetUiActive(!flag);
		ButtonConfirm.SetLocalTextNew(GetConfirmButtonTextId(flag, showMapButton));
		ButtonConfirm.SetEnableClick(!flag);
		GetItem(5).SetUIActive(flag);
		LguiUtil.Instance.SetLocalTextNew(GetText(7), "RoleProject_Access_None");
		GetItem(8).SetUIActive(RoleDevelopModel.Instance.IsItemGroupCanBeSupplemented(groupItem));
		RefreshDoubleIcon();
	}

	private string GetConfirmButtonTextId(bool hasUnknownMaterial, bool showMapButton)
	{
		if (hasUnknownMaterial)
		{
			return "RoleProject_Access_None";
		}
		if (!showMapButton)
		{
			return "RoleProject_Button03";
		}
		return "NewSoundDetectDirectChallenge";
	}

	private void RefreshWeeklyMaterialText(RoleDevelopProjectMaterialItemData data)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		RoleDevelopItemGroup groupItem = data.GroupItem;
		Nullable roleDevStaticConfig = RoleDevConfig.Instance.GetRoleDevStaticConfig();
		int? num;
		if (!roleDevStaticConfig.HasValue)
		{
			num = null;
		}
		else
		{
			RoleDevCulProjectConfig valueOrDefault = roleDevStaticConfig.GetValueOrDefault();
			num = valueOrDefault.UnknownItemId;
		}
		int? num2 = num;
		bool flag = false;
		foreach (RoleDevelopNeedItem item in groupItem.Items)
		{
			if (item.ItemId == num2)
			{
				continue;
			}
			Nullable itemJumpGroupConfig = RoleDevConfig.Instance.GetItemJumpGroupConfig(item.ItemId);
			if (itemJumpGroupConfig.HasValue)
			{
				RoleDevItemJumpGroup valueOrDefault2 = itemJumpGroupConfig.GetValueOrDefault();
				if (valueOrDefault2.ItemType == 5)
				{
					flag = true;
					break;
				}
			}
		}
		UUIText text = GetText(1);
		if (flag)
		{
			((UUIItem)text).SetUIActive(true);
			int num3 = 1;
			Nullable exchangeShareConfig = ExchangeRewardConfig.Instance.GetExchangeShareConfig(num3);
			int exchangeRewardShareCount = ExchangeRewardModel.Instance.GetExchangeRewardShareCount(num3);
			ExchangeShared value = exchangeShareConfig.Value;
			int maxCount = value.MaxCount;
			int value2 = maxCount - exchangeRewardShareCount;
			LguiUtil.Instance.SetLocalText(text, "ReceivedCount", new _003C_003Ez__ReadOnlySingleElementList<object>($"{value2}/{maxCount}"));
		}
		else
		{
			((UUIItem)text).SetUIActive(false);
		}
	}

	private void RefreshDoubleIcon()
	{
		RoleDevelopItemGroup groupItem = ItemData.GroupItem;
		if (groupItem.Items.TrueForAll((RoleDevelopNeedItem item) => RoleDevelopUtil.IsUnknownItem(item.ItemId)))
		{
			GetItem(9).SetUIActive(false);
			return;
		}
		List<EDungeonType> dungeonTypesByItemDetection = RoleDevelopUtil.GetDungeonTypesByItemDetection(groupItem.Items);
		bool uIActive = false;
		foreach (EDungeonType item in dungeonTypesByItemDetection)
		{
			if (RoleDevelopUtil.IsDungeonShowDouble(item))
			{
				uIActive = true;
				break;
			}
		}
		GetItem(9).SetUIActive(uIActive);
	}

	public bool HasItem(int configId)
	{
		if (ItemData == null)
		{
			return false;
		}
		return ItemData.GroupItem.Items.Exists((RoleDevelopNeedItem item) => item.ItemId == configId);
	}

	public void RefreshSelf()
	{
		if (ItemData != null)
		{
			RefreshContent();
		}
	}

	private RoleDevelopProjectMaterialListItem CreateMaterialItem()
	{
		return new RoleDevelopProjectMaterialListItem();
	}

	private void OnClickJump(int value)
	{
		RoleDevelopProjectMaterialItemData itemData = ItemData;
		if (itemData == null)
		{
			return;
		}
		RoleDevelopItemGroup groupItem = itemData.GroupItem;
		itemData.JumpCallback(groupItem);
		if (itemData.LogRoleId.HasValue && itemData.LogMainPage.HasValue && itemData.LogSubPage.HasValue)
		{
			ERoleDevelopLogItemState value2 = ERoleDevelopLogItemState.Normal;
			if (!RoleDevelopUtil.CheckIsAllNeedItemsEnough(groupItem.Items))
			{
				value2 = (RoleDevelopModel.Instance.IsItemGroupCanBeSupplemented(groupItem) ? ERoleDevelopLogItemState.CanComplement : ERoleDevelopLogItemState.NotComplement);
			}
			RoleController.Instance.LogRoleDevelopClick(itemData.LogRoleId.Value, itemData.LogMainPage.Value, itemData.LogSubPage.Value, value2);
		}
	}

	private bool IsDetectionMapJumpAvailable(int detectionType, int detectionId, out int markId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		markId = 0;
		EDetectionJumpType jumpType;
		bool isDetectionPreOpenByRecord;
		bool isLock;
		switch (detectionType)
		{
		case 1:
		{
			DungeonDetectionRecord soundAreaDetectData = AdventureGuideModel.Instance.GetSoundAreaDetectData(detectionId);
			if (soundAreaDetectData == null)
			{
				return false;
			}
			InstanceDungeonEntranceConfig instance = InstanceDungeonEntranceConfig.Instance;
			DungeonDetection conf2 = soundAreaDetectData.Conf;
			Nullable config = instance.GetConfig(conf2.DungeonId);
			conf2 = soundAreaDetectData.Conf;
			jumpType = (EDetectionJumpType)conf2.JumpType;
			int num;
			if (!config.HasValue)
			{
				num = 0;
			}
			else
			{
				InstanceDungeonEntrance value = config.Value;
				num = value.MarkId;
			}
			markId = num;
			isDetectionPreOpenByRecord = AdventureGuideModel.Instance.GetIsDetectionPreOpenByRecord(soundAreaDetectData);
			isLock = soundAreaDetectData.IsLock;
			break;
		}
		case 2:
		{
			SilentAreaDetectionRecord silentAreaDetectData = AdventureGuideModel.Instance.GetSilentAreaDetectData(detectionId);
			if (silentAreaDetectData == null)
			{
				return false;
			}
			SilentAreaDetection conf = silentAreaDetectData.Conf;
			jumpType = (EDetectionJumpType)conf.JumpType;
			conf = silentAreaDetectData.Conf;
			markId = conf.MarkId;
			isDetectionPreOpenByRecord = AdventureGuideModel.Instance.GetIsDetectionPreOpenByRecord(silentAreaDetectData);
			isLock = silentAreaDetectData.IsLock;
			break;
		}
		default:
			return false;
		}
		if (!isDetectionPreOpenByRecord & isLock)
		{
			return false;
		}
		switch (jumpType)
		{
		case EDetectionJumpType.MapMark:
			return false;
		case EDetectionJumpType.DirectEntrance:
			return true;
		default:
			if (markId != 0 && MapModel.Instance.MapMarkIsCanTeleport(markId))
			{
				return true;
			}
			return isDetectionPreOpenByRecord;
		}
	}

	private Dictionary<EItemMaterialType, int> GetJumpPriorityMap(int roleId)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (roleId <= 0 || RoleDevelopUtil.IsProspectRole(roleId))
		{
			return new Dictionary<EItemMaterialType, int>();
		}
		Nullable roleDevProjectConfig = RoleDevConfig.Instance.GetRoleDevProjectConfig(roleId);
		if (!roleDevProjectConfig.HasValue)
		{
			return new Dictionary<EItemMaterialType, int>();
		}
		List<IntArray> list = new List<IntArray>();
		RoleDevProject value = roleDevProjectConfig.Value;
		int skillItemJumpTypeLength = value.SkillItemJumpTypeLength;
		for (int i = 0; i < skillItemJumpTypeLength; i++)
		{
			value = roleDevProjectConfig.Value;
			Nullable val = value.SkillItemJumpType(i);
			if (val.HasValue)
			{
				list.Add(val.Value);
			}
		}
		return RoleDevelopUtil.ConvertSkillItemJumpTypes(list);
	}

	private bool ResolveMapJumpMarkId(out int markId)
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		markId = 0;
		RoleDevelopItemGroup roleDevelopItemGroup = ItemData?.GroupItem;
		if (roleDevelopItemGroup?.Items == null)
		{
			return false;
		}
		int roleId = ItemData?.LogRoleId ?? RoleDevelopModel.Instance.DevTargetRoleId;
		Dictionary<EItemMaterialType, int> jumpPriorityMap = GetJumpPriorityMap(roleId);
		foreach (RoleDevelopNeedItem item in roleDevelopItemGroup.Items)
		{
			if (RoleDevelopUtil.IsUnknownItem(item.ItemId))
			{
				continue;
			}
			Nullable itemJumpGroupConfig = RoleDevConfig.Instance.GetItemJumpGroupConfig(item.ItemId);
			if (!itemJumpGroupConfig.HasValue)
			{
				continue;
			}
			RoleDevItemJumpGroup value = itemJumpGroupConfig.Value;
			int itemType = value.ItemType;
			value = itemJumpGroupConfig.Value;
			int detectionType = value.DetectionType;
			value = itemJumpGroupConfig.Value;
			int detectionIDLength = value.DetectionIDLength;
			if (detectionIDLength <= 0)
			{
				continue;
			}
			EItemMaterialType key = (EItemMaterialType)itemType;
			int num = (jumpPriorityMap.ContainsKey(key) ? jumpPriorityMap[key] : 0);
			if (num > 0 && num <= detectionIDLength)
			{
				value = itemJumpGroupConfig.Value;
				if (IsDetectionMapJumpAvailable(detectionType, value.DetectionID(num - 1), out markId))
				{
					return true;
				}
			}
			for (int i = 0; i < detectionIDLength; i++)
			{
				value = itemJumpGroupConfig.Value;
				if (IsDetectionMapJumpAvailable(detectionType, value.DetectionID(i), out markId))
				{
					return true;
				}
			}
		}
		markId = 0;
		return false;
	}

	private bool ShouldShowMapButton()
	{
		int markId;
		return ResolveMapJumpMarkId(out markId);
	}

	private void OnMapClick()
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		if (GameModeController.Instance.IsInInstance())
		{
			GenericPromptController.Instance.ShowPromptByCode("DungeonDetection");
			return;
		}
		if (!ResolveMapJumpMarkId(out var markId) || markId == 0)
		{
			Log.Instance.Error((ELogModule)163, (ELogAuthor)109, "点击地图跳转按钮但未找到对应地图标记", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Nullable val = MapConfig.Instance?.GetConfigMark(markId);
		if (!val.HasValue)
		{
			Log.Instance.Error((ELogModule)163, (ELogAuthor)109, "地图标记配置不存在", new ReadOnlySpan<(string, object)>(("MarkId:", (object)markId)));
			return;
		}
		WorldMapViewOpenParams worldMapViewOpenParams = new WorldMapViewOpenParams();
		MapMark value = val.Value;
		worldMapViewOpenParams.MarkId = value.MarkId;
		value = val.Value;
		worldMapViewOpenParams.MarkType = (EMarkType)value.ObjectType;
		worldMapViewOpenParams.OpenFogId = 0;
		WorldMapViewOpenParams data = worldMapViewOpenParams;
		WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, data);
	}
}
