using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.Controller;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark.Misc;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Map.View.BaseMap;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Module.WorldMap.SubViews;
using CSharpScript.Game.Module.WorldMap.SubViews.Common;
using CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Geograph;

public class GeographMapTipsContent : UiPanelBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass12_0
	{
		public RewardItemBar panel;

		public UUIItem template;

		internal UniTask _003CInitRewardPanelAsync_003Eb__0()
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			return panel.CreateThenShowByActorAsync(((UActorComponent)template).GetOwner());
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitRewardPanelAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GeographMapTipsContent _003C_003E4__this;

		private _003C_003Ec__DisplayClass12_0 _003C_003E8__1;

		private UiAsyncTask _003Ctask_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GeographMapTipsContent geographMapTipsContent = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d9;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass12_0();
				_003C_003E8__1.template = geographMapTipsContent.GetItem(8);
				if (_003C_003E8__1.template != null)
				{
					_003C_003E8__1.panel = new RewardItemBar
					{
						SkipDestroyActor = true
					};
					_003Ctask_003E5__2 = new UiAsyncTask("GeographMapTipsContent.InitReward", () =>
					{
						//IL_0013: Unknown result type (might be due to invalid IL or missing references)
						return _003C_003E8__1.panel.CreateThenShowByActorAsync(((UActorComponent)_003C_003E8__1.template).GetOwner());
					});
					UniTask val2 = geographMapTipsContent.RunAsyncTask(_003Ctask_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRewardPanelAsync_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_00d9;
				}
				goto end_IL_000e;
				IL_00d9:
				val.GetResult();
				if (geographMapTipsContent.IsDestroyOrDestroying || geographMapTipsContent.WaitToDestroy)
				{
					_003C_003E8__1.panel.Destroy();
				}
				else if (_003Ctask_003E5__2.Status != EUiAsyncTaskStatus.Completed)
				{
					_003C_003E8__1.panel.Destroy();
					_003C_003E8__1.template.SetUIActive(false);
					Log.Instance.Error((ELogModule)202, (ELogAuthor)124, "图寻侧栏奖励初始化失败", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					_003C_003E8__1.panel.SetTitleNewTxt("FirstPassReward");
					_003C_003E8__1.panel.SetUiActive(visibility: false);
					geographMapTipsContent.RewardPanel = _003C_003E8__1.panel;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003Ctask_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003Ctask_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GeographMapTipsContent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GeographMapTipsContent geographMapTipsContent = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0207;
					}
					geographMapTipsContent.TrackButton = new ButtonItem(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)geographMapTipsContent.GetButton(28)).RootUIComp));
					geographMapTipsContent.TrackButton.SetFunction(geographMapTipsContent.OnTrackBtnClick);
					geographMapTipsContent.GotoButton = new ButtonItem(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)geographMapTipsContent.GetButton(29)).RootUIComp));
					geographMapTipsContent.GotoButton.SetFunction(geographMapTipsContent.OnGotoBtnClick);
					geographMapTipsContent.LayoutContext = new WorldMapSecondaryUiContext
					{
						SetSpriteByPathAction = geographMapTipsContent.SetSpriteByPath,
						Icon = geographMapTipsContent.GetSprite(0),
						Title = geographMapTipsContent.GetText(1),
						AreaText = geographMapTipsContent.GetText(3),
						AreaIconItem = geographMapTipsContent.GetItem(22),
						DescriptionText = geographMapTipsContent.GetText(4),
						TrackButtonItem = geographMapTipsContent.TrackButton
					};
					geographMapTipsContent.ActivateTipPanel = new MapTipsActivateTipPanel();
					geographMapTipsContent.PhotoItem = new GeographPhotoItem();
					UUIItem item = geographMapTipsContent.GetItem(43);
					item.SetUIActive(true);
					val2 = UniTask.WhenAll(new UniTask[2]
					{
						geographMapTipsContent.ActivateTipPanel.CreateByActorAsync(((UActorComponent)geographMapTipsContent.GetItem(31)).GetOwner()),
						geographMapTipsContent.PhotoItem.InitAsync("UiItem_MapTipsAPic", item)
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				val2 = geographMapTipsContent.InitRewardPanelAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
					return;
				}
				goto IL_0207;
				IL_0207:
				val.GetResult();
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

	private int LevelId;

	private BaseMap? CurrentMap;

	private MarkItem? AnswerMarkItem;

	private ButtonItem? TrackButton;

	private ButtonItem? GotoButton;

	private MapTipsActivateTipPanel? ActivateTipPanel;

	private GeographPhotoItem? PhotoItem;

	private RewardItemBar? RewardPanel;

	private WorldMapSecondaryUiContext? LayoutContext;

	public Action? RequestCloseCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = WorldMapDefine.SecondaryUiPanelComponentsRegisterInfoA;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitRewardPanelAsync_003Ed__12))]
	private UniTask InitRewardPanelAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRewardPanelAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRewardPanelAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RootItem.SetRaycastTarget(false);
	}

	protected override void OnBeforeDestroy()
	{
		TrackButton?.Destroy();
		GotoButton?.Destroy();
		ActivateTipPanel?.Destroy();
		RewardPanel?.Destroy();
		RewardPanel = null;
	}

	public void Refresh(int levelId, BaseMap? map, MarkItem? answerMarkItem)
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		LevelId = levelId;
		CurrentMap = map;
		AnswerMarkItem = answerMarkItem;
		ActivityGeographModel.Instance.SetPendingPhotoLevelId(levelId);
		SetupLayout();
		LayoutContext.MarkItem = answerMarkItem;
		if (answerMarkItem != null)
		{
			WorldMapSecondaryUiLayoutHelper.UpdateIconAndTitle(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateAreaAndIconByConfigOrDynamicConfigMarkItem(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateTrackButtonTextWithTrackStyle(LayoutContext);
		}
		GeographAnswer? answer = ActivityGeographModel.Instance.GetAnswer(levelId);
		int markId = ((answer != null) ? answer.MapMarkId : 0);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? descriptionText = LayoutContext.DescriptionText;
		MapConfig instance2 = MapConfig.Instance;
		object obj;
		if (instance2 == null)
		{
			obj = null;
		}
		else
		{
			Nullable configMark = instance2.GetConfigMark(markId);
			if (!configMark.HasValue)
			{
				obj = null;
			}
			else
			{
				MapMark valueOrDefault = configMark.GetValueOrDefault();
				obj = valueOrDefault.MarkDesc;
			}
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		instance.TrySetLocalTextNew(descriptionText, (string?)obj);
		PhotoItem?.SetLevel(levelId);
		RefreshReward();
		RefreshGoto();
	}

	private void RefreshReward()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		RewardItemBar rewardPanel = RewardPanel;
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(7);
		UUIItem val = ((verticalLayout != null) ? ((ULGUIBehaviour)verticalLayout).RootUIComp.Get() : null);
		if (rewardPanel != null && val != null)
		{
			int rewardDrop = ActivityGeographConfig.Instance.GetRewardDrop(LevelId);
			List<TItem> list = ((rewardDrop != 0) ? RewardConfig.Instance.GetDropPackagePreviewItemList(rewardDrop) : new List<TItem>());
			rewardPanel.SetUiActive(visibility: false);
			val.SetUIActive(false);
			rewardPanel.RebuildRewardsByLevelRewardData(new CommonLevelPlayPanelRewardData
			{
				ItemList = list,
				FinishRecord = ActivityGeographModel.Instance.IsRewarded(LevelId)
			});
			bool flag = list.Count > 0;
			rewardPanel.SetUiActive(flag);
			val.SetUIActive(flag);
			if (flag)
			{
				ActivateAncestors(val);
			}
		}
	}

	private void SetupLayout()
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(14);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(26);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIItem? item3 = GetItem(25);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
		UUIItem? item4 = GetItem(9);
		if (item4 != null)
		{
			item4.SetUIActive(false);
		}
		UUIItem? item5 = GetItem(12);
		if (item5 != null)
		{
			item5.SetUIActive(false);
		}
		UUIItem? item6 = GetItem(8);
		if (item6 != null)
		{
			item6.SetUIActive(false);
		}
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(7);
		if (verticalLayout != null)
		{
			UUIItem val = ((ULGUIBehaviour)verticalLayout).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(false);
			}
		}
		UUIVerticalLayout? verticalLayout2 = GetVerticalLayout(16);
		if (verticalLayout2 != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)verticalLayout2).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(false);
			}
		}
		UUISprite? sprite = GetSprite(24);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		UUISprite? sprite2 = GetSprite(23);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(false);
		}
		UUIButtonComponent? button = GetButton(39);
		if (button != null)
		{
			UUIItem val3 = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val3 != null)
			{
				val3.SetUIActive(false);
			}
		}
		UUIButtonComponent? button2 = GetButton(11);
		if (button2 != null)
		{
			UUIItem val4 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val4 != null)
			{
				val4.SetUIActive(false);
			}
		}
		UUIVerticalLayout? verticalLayout3 = GetVerticalLayout(40);
		if (verticalLayout3 != null)
		{
			UUIItem val5 = ((ULGUIBehaviour)verticalLayout3).RootUIComp.Get();
			if (val5 != null)
			{
				val5.SetUIActive(false);
			}
		}
		UUIItem? item7 = GetItem(53);
		if (item7 != null)
		{
			item7.SetUIActive(false);
		}
		UUIItem? item8 = GetItem(54);
		if (item8 != null)
		{
			item8.SetUIActive(false);
		}
		UUIItem? item9 = GetItem(27);
		if (item9 != null)
		{
			item9.SetUIActive(true);
		}
		UUIButtonComponent? button3 = GetButton(28);
		ActivateAncestors((button3 != null) ? ((ULGUIBehaviour)button3).RootUIComp.Get() : null);
		UUIButtonComponent? button4 = GetButton(29);
		ActivateAncestors((button4 != null) ? ((ULGUIBehaviour)button4).RootUIComp.Get() : null);
	}

	private void ActivateAncestors(UUIItem? item)
	{
		UUIItem val = item;
		while (val != null && val != RootItem)
		{
			if (!val.IsUIActiveSelf())
			{
				val.SetUIActive(true);
			}
			val = val.GetParentAsUIItem();
		}
	}

	private void RefreshGoto()
	{
		UUIItem? item = GetItem(32);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		bool flag = CurrentMap != null && AnswerMarkItem != null;
		UUIButtonComponent? button = GetButton(28);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(flag);
		}
		if (!flag)
		{
			UUIButtonComponent? button2 = GetButton(29);
			if (button2 != null)
			{
				((UUISelectableComponent)button2).SetSelfInteractive(false);
			}
			ActivateTipPanel?.SetUiActive(visibility: false);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("hasMap", CurrentMap != null);
			ref(string, object) reference = ref buffer[1];
			GeographAnswer? answer = ActivityGeographModel.Instance.GetAnswer(LevelId);
			reference = ("answerMapMarkId", (answer != null) ? new int?(answer.MapMarkId) : ((int?)null));
			instance.Warn((ELogModule)202, (ELogAuthor)124, "图寻侧边栏拿不到正解地图标记，追踪/前往不可用", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			bool allowTeleportByUi = TeleportModel.Instance.AllowTeleportByUi;
			bool flag2 = MarkUiUtils.FindNearbyValidGotoMark(CurrentMap, AnswerMarkItem) != null;
			UUIButtonComponent? button3 = GetButton(29);
			if (button3 != null)
			{
				((UUISelectableComponent)button3).SetSelfInteractive(allowTeleportByUi & flag2);
			}
			ActivateTipPanel?.SetUiActive(!allowTeleportByUi || !flag2);
			ActivateTipPanel?.SetDistanceTips();
		}
	}

	private void OnTrackBtnClick(int index)
	{
		MarkItem answerMarkItem = AnswerMarkItem;
		if (answerMarkItem != null)
		{
			if (!answerMarkItem.IsTracked)
			{
				MapHelper.CheckAndShowCrossMapTips(answerMarkItem.MarkId, answerMarkItem.MarkType, answerMarkItem.TrackAreaId, answerMarkItem.WorldPosition);
			}
			MapController.Instance.RequestTrackMapMark(new TrackMapMarkParams
			{
				MarkType = answerMarkItem.MarkType,
				MarkId = answerMarkItem.MarkId,
				Track = !answerMarkItem.IsTracked
			});
			RequestCloseCallBack?.Invoke();
		}
	}

	private void OnGotoBtnClick(int index)
	{
		if (CurrentMap == null || AnswerMarkItem == null)
		{
			return;
		}
		MarkItem markItem = MarkUiUtils.FindNearbyValidGotoMark(CurrentMap, AnswerMarkItem);
		if (markItem != null)
		{
			MarkUiUtils.QuickGotoTeleport(AnswerMarkItem, markItem, () =>
			{
				RequestCloseCallBack?.Invoke();
			});
		}
	}
}
