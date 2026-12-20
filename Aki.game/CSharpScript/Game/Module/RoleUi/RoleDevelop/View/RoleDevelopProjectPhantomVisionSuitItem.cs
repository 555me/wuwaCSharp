using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

public class RoleDevelopProjectPhantomVisionSuitItem : GridProxyAbstract<RoleDevelopPhantomVisionSuitItemData>
{
	private enum EComponentType
	{
		TxtName,
		PanelDetailLayout,
		ItemBase,
		BtnConfirm,
		IconSprite,
		IconTexture,
		TxtDesc,
		ItemDouble,
		PnlNormal,
		PnlCurrentVision,
		ItemBaseCurrentVision,
		TextNameCurrentVision,
		BtnFunctionA2,
		BtnCommon
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitButtonItem_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevelopProjectPhantomVisionSuitItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevelopProjectPhantomVisionSuitItem roleDevelopProjectPhantomVisionSuitItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleDevelopProjectPhantomVisionSuitItem.ButtonConfirm = new ButtonItem();
					UniTask val = roleDevelopProjectPhantomVisionSuitItem.ButtonConfirm.CreateThenShowByActorAsync(((UActorComponent)roleDevelopProjectPhantomVisionSuitItem.GetItem(3)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitButtonItem_003Ed__14>(ref val2, ref this);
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
				roleDevelopProjectPhantomVisionSuitItem.ButtonConfirm.SetFunction(roleDevelopProjectPhantomVisionSuitItem.OnClickConfirm);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitItemBaseCurrentVision_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevelopProjectPhantomVisionSuitItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevelopProjectPhantomVisionSuitItem roleDevelopProjectPhantomVisionSuitItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleDevelopProjectPhantomVisionSuitItem.ItemBaseCurrentVision = new RoleDevelopProjectPhantomVisionSuitListItem();
					UniTask val = roleDevelopProjectPhantomVisionSuitItem.ItemBaseCurrentVision.CreateThenShowByActorAsync(((UActorComponent)roleDevelopProjectPhantomVisionSuitItem.GetItem(10)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitItemBaseCurrentVision_003Ed__15>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevelopProjectPhantomVisionSuitItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevelopProjectPhantomVisionSuitItem roleDevelopProjectPhantomVisionSuitItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleDevelopProjectPhantomVisionSuitItem.ItemLayout = new GenericLayout<RoleDevelopProjectPhantomVisionSuitListItem, RoleDevelopPhantomVisionSuitListItemData>((UUILayoutBase)(object)roleDevelopProjectPhantomVisionSuitItem.GetHorizontalLayout(1), roleDevelopProjectPhantomVisionSuitItem.CreateItem);
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						roleDevelopProjectPhantomVisionSuitItem.InitButtonItem(),
						roleDevelopProjectPhantomVisionSuitItem.InitItemBaseCurrentVision()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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

	private RoleDevelopPhantomVisionSuitItemData? Data;

	private ButtonItem ButtonConfirm;

	private GenericLayout<RoleDevelopProjectPhantomVisionSuitListItem, RoleDevelopPhantomVisionSuitListItemData> ItemLayout;

	private RoleDevelopProjectPhantomVisionSuitListItem? ItemBaseCurrentVision;

	protected override void OnRegisterComponent()
	{
		int num = 14;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (13, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (12, new Action(OnMapClick));
		num++;
		span2[num] = (13, new Action(OnMapClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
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
		if (Data != null && IsUiActiveInHierarchy())
		{
			RefreshMapButtonState();
		}
	}

	private void OnNavigationFocusChange()
	{
		if (Data != null && IsUiActiveInHierarchy())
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
		UUIButtonComponent? button = GetButton(12);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(flag && !Info.Instance.IsInGamepad());
			}
		}
		UUIButtonComponent? button2 = GetButton(13);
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

	[AsyncStateMachine(typeof(_003CInitButtonItem_003Ed__14))]
	private UniTask InitButtonItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitButtonItem_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitButtonItem_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitItemBaseCurrentVision_003Ed__15))]
	private UniTask InitItemBaseCurrentVision()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitItemBaseCurrentVision_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitItemBaseCurrentVision_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Refresh(RoleDevelopPhantomVisionSuitItemData data, bool isSelected, int gridIndex)
	{
		Data = data;
		bool showMapButton = RefreshMapButtonState();
		ButtonConfirm.SetLocalTextNew(GetConfirmButtonTextId(data, showMapButton));
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.Name);
		if (data.ItemType == EPhantomSuitItemType.Dungeon)
		{
			((UUIItem)GetSprite(4)).SetUIActive(false);
			((UUIItem)GetTexture(5)).SetUIActive(true);
			SetTextureByPath(data.TypeIcon, GetTexture(5));
			RefreshNightMareDesc(data.DungeonId);
			RefreshDoubleIcon(data.DungeonId);
			GetItem(8).SetUIActive(true);
			GetItem(9).SetUIActive(false);
		}
		else if (data.ItemType == EPhantomSuitItemType.Phantom)
		{
			((UUIItem)GetSprite(4)).SetUIActive(true);
			((UUIItem)GetTexture(5)).SetUIActive(false);
			UUIText? text = GetText(6);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
			GetItem(7).SetUIActive(false);
			GetItem(8).SetUIActive(false);
			GetItem(9).SetUIActive(true);
			ItemBaseCurrentVision.Refresh(new RoleDevelopPhantomVisionSuitListItemData
			{
				MonsterData = data.MonsterDataList[0]
			}, isSelected: false, 0);
			LguiUtil.Instance.SetLocalTextNew(GetText(11), data.Name);
		}
		List<RoleDevelopPhantomVisionSuitListItemData> list = new List<RoleDevelopPhantomVisionSuitListItemData>();
		if (data.RewardDataList != null)
		{
			foreach (DropRewardItemData rewardData in data.RewardDataList)
			{
				list.Add(new RoleDevelopPhantomVisionSuitListItemData
				{
					RewardData = rewardData
				});
			}
		}
		ItemLayout.RefreshByData(list);
	}

	private string GetConfirmButtonTextId(RoleDevelopPhantomVisionSuitItemData data, bool showMapButton)
	{
		if (data.ItemType != EPhantomSuitItemType.Dungeon)
		{
			return data.ButtonName;
		}
		if (!showMapButton)
		{
			return data.ButtonName;
		}
		return "NewSoundDetectDirectChallenge";
	}

	private RoleDevelopProjectPhantomVisionSuitListItem CreateItem()
	{
		return new RoleDevelopProjectPhantomVisionSuitListItem();
	}

	private void OnClickConfirm(int value)
	{
		if (Data != null)
		{
			if (Data.ItemType == EPhantomSuitItemType.Phantom)
			{
				CalabashController.Instance.JumpToCalabashCollectTabView(Data.MonsterDataList[0].MonsterId);
			}
			else
			{
				JumpToDungeon(Data.DungeonId);
			}
			if (Data.LogRoleId.HasValue && Data.LogMainPage.HasValue && Data.LogSubPage.HasValue)
			{
				RoleController.Instance.LogRoleDevelopClick(Data.LogRoleId.Value, Data.LogMainPage.Value, Data.LogSubPage.Value);
			}
		}
	}

	private void JumpToDungeon(int dungeonId)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		if (GameModeController.Instance.IsInInstance())
		{
			GenericPromptController.Instance.ShowPromptByCode("DungeonDetection");
			return;
		}
		SilentAreaDetectionRecord silentData = AdventureGuideModel.Instance.GetSilentAreaDetectData(dungeonId);
		if (silentData == null)
		{
			return;
		}
		bool flag = ShouldShowMapButton();
		AdventureGuideModel instance = AdventureGuideModel.Instance;
		int btnType = (flag ? 2 : 3);
		SilentAreaDetection conf = silentData.Conf;
		int id = conf.Id;
		conf = silentData.Conf;
		instance.SendAdventureGuideBtnClickLogData((EAdventureGuideBtnClickType)btnType, id, conf.Secondary, GetLogComboType(flag));
		if (AdventureGuideModel.Instance.GetIsDetectionPreOpenByRecord(silentData))
		{
			if (OnlineModel.Instance.GetIsTeamModel())
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("CantUseInMultiplayerMode");
				return;
			}
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PreOpenSpoilConfirmBoxFromRoleDev);
			confirmBoxDataNew.FunctionMap.Add(2, () =>
			{
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_001f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0024: Unknown result type (might be due to invalid IL or missing references)
				AdventureGuideController instance5 = AdventureGuideController.Instance;
				SilentAreaDetection conf2 = silentData.Conf;
				int id2 = conf2.Id;
				conf2 = silentData.Conf;
				instance5.HandlePreOpenDetection(id2, ESoundAreaDataType.SilentArea, conf2.PreOpenId);
			});
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			if (AdventureGuideModel.Instance.TryAdventureJumpBySilent(silentData))
			{
				return;
			}
			conf = silentData.Conf;
			if (conf.JumpType == 2)
			{
				AdventureGuideModel.Instance.SetFromManualDetect(fromManual: true);
				AdventureGuideController instance2 = AdventureGuideController.Instance;
				conf = silentData.Conf;
				instance2.RequestForDetection((DetectionType)2, conf.LevelPlayList(), dungeonId);
				ScrollingTipsController.Instance.ShowTipsByTextId("TeleportMarkNotUnlock");
				return;
			}
			AdventureGuideController instance3 = AdventureGuideController.Instance;
			conf = silentData.Conf;
			if (instance3.IsMarkUnlock(conf.MarkId))
			{
				AdventureGuideModel.Instance.SetFromManualDetect(fromManual: true);
				AdventureGuideController instance4 = AdventureGuideController.Instance;
				conf = silentData.Conf;
				instance4.RequestForDetection((DetectionType)2, conf.LevelPlayList(), dungeonId);
			}
		}
	}

	private void RefreshDoubleIcon(int dungeonId)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		SilentAreaDetectionRecord silentAreaDetectData = AdventureGuideModel.Instance.GetSilentAreaDetectData(dungeonId);
		int num;
		if (silentAreaDetectData != null)
		{
			SilentAreaDetection conf = silentAreaDetectData.Conf;
			num = (RoleDevelopUtil.IsDungeonShowDouble((EDungeonType)conf.Secondary) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		bool uIActive = (byte)num != 0;
		GetItem(7).SetUIActive(uIActive);
	}

	private void RefreshNightMareDesc(int dungeonId)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(6);
		SilentAreaDetectionRecord silentAreaDetectData = AdventureGuideModel.Instance.GetSilentAreaDetectData(dungeonId);
		if (silentAreaDetectData != null)
		{
			SilentAreaDetection conf = silentAreaDetectData.Conf;
			if (conf.Secondary != 63)
			{
				conf = silentAreaDetectData.Conf;
				if (conf.Secondary != 64)
				{
					goto IL_003d;
				}
			}
			AdventureGuideModel instance = AdventureGuideModel.Instance;
			(long, int) tuple;
			if (instance.GetIsDetectionPreOpenByRecord(silentAreaDetectData))
			{
				conf = silentAreaDetectData.Conf;
				int id = conf.Id;
				conf = silentAreaDetectData.Conf;
				Nullable preOpenDetectionConf = instance.GetPreOpenDetectionConf(id, ESoundAreaDataType.SilentArea, conf.PreOpenId);
				PreOpenDetection value = preOpenDetectionConf.Value;
				tuple = instance.GetNightMarePreOpenTarget(value.InstanceID);
			}
			else
			{
				conf = silentAreaDetectData.Conf;
				int[] array = conf.LevelPlayList();
				conf = silentAreaDetectData.Conf;
				(int, int) nightMareTarget = instance.GetNightMareTarget(conf.MapId, (array != null && array.Length != 0) ? new int?(array[0]) : ((int?)null));
				tuple = (nightMareTarget.Item1, nightMareTarget.Item2);
			}
			if (tuple.Item2 < 0)
			{
				if (text != null)
				{
					((UUIItem)text).SetUIActive(false);
				}
				return;
			}
			if (text != null)
			{
				((UUIItem)text).SetUIActive(true);
			}
			LguiUtil.Instance.SetLocalTextNew(text, "NightMareLeftTimes", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { tuple.Item1, tuple.Item2 }));
			return;
		}
		goto IL_003d;
		IL_003d:
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
	}

	private bool ShouldShowMapButton()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (Data == null)
		{
			return false;
		}
		SilentAreaDetectionRecord silentAreaDetectData = AdventureGuideModel.Instance.GetSilentAreaDetectData(Data.DungeonId);
		if (silentAreaDetectData == null)
		{
			return false;
		}
		bool isDetectionPreOpenByRecord = AdventureGuideModel.Instance.GetIsDetectionPreOpenByRecord(silentAreaDetectData);
		if (!isDetectionPreOpenByRecord && silentAreaDetectData.IsLock)
		{
			return false;
		}
		SilentAreaDetection conf = silentAreaDetectData.Conf;
		switch ((EDetectionJumpType)conf.JumpType)
		{
		case EDetectionJumpType.MapMark:
			return false;
		case EDetectionJumpType.DirectEntrance:
			return true;
		default:
		{
			conf = silentAreaDetectData.Conf;
			int markId = conf.MarkId;
			if (markId != 0 && MapModel.Instance.MapMarkIsCanTeleport(markId))
			{
				return true;
			}
			return isDetectionPreOpenByRecord;
		}
		}
	}

	private EAdventureGuideBtnComboType GetLogComboType(bool showMapButton)
	{
		if (!showMapButton)
		{
			return EAdventureGuideBtnComboType.OnlyGoTo;
		}
		return EAdventureGuideBtnComboType.ChallengeAndMapJump;
	}

	private void OnMapClick()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		if (Data == null)
		{
			return;
		}
		if (GameModeController.Instance.IsInInstance())
		{
			GenericPromptController.Instance.ShowPromptByCode("DungeonDetection");
			return;
		}
		SilentAreaDetectionRecord silentAreaDetectData = AdventureGuideModel.Instance.GetSilentAreaDetectData(Data.DungeonId);
		if (silentAreaDetectData == null)
		{
			return;
		}
		AdventureGuideModel instance = AdventureGuideModel.Instance;
		SilentAreaDetection conf = silentAreaDetectData.Conf;
		int id = conf.Id;
		conf = silentAreaDetectData.Conf;
		instance.SendAdventureGuideBtnClickLogData(EAdventureGuideBtnClickType.MapJump, id, conf.Secondary, GetLogComboType(ShouldShowMapButton()));
		conf = silentAreaDetectData.Conf;
		int markId = conf.MarkId;
		if (markId == 0)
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
