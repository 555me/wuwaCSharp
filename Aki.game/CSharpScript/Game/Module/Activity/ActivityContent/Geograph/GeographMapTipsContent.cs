using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.Controller;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark.Misc;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Map.View.BaseMap;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Module.WorldMap.SubViews.Common;
using CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Geograph;

public class GeographMapTipsContent : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GeographMapTipsContent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GeographMapTipsContent geographMapTipsContent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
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
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						geographMapTipsContent.ActivateTipPanel.CreateByActorAsync(((UActorComponent)geographMapTipsContent.GetItem(31)).GetOwner()),
						geographMapTipsContent.PhotoItem.InitAsync("UiItem_MapTipsAPic", item)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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

	private int LevelId;

	private BaseMap? CurrentMap;

	private MarkItem? AnswerMarkItem;

	private ButtonItem? TrackButton;

	private ButtonItem? GotoButton;

	private MapTipsActivateTipPanel? ActivateTipPanel;

	private GeographPhotoItem? PhotoItem;

	private WorldMapSecondaryUiContext? LayoutContext;

	public Action? RequestCloseCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = WorldMapDefine.SecondaryUiPanelComponentsRegisterInfoA;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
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
	}

	public void Refresh(int levelId, BaseMap? map, MarkItem? answerMarkItem)
	{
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
		LguiUtil.Instance.TrySetLocalTextNew(LayoutContext.DescriptionText, ActivityGeographConfig.Instance.GetDescriptionTextId(levelId));
		PhotoItem?.SetLevel(levelId);
		RefreshGoto();
	}

	private void SetupLayout()
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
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
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(16);
		if (verticalLayout != null)
		{
			UUIItem val = ((ULGUIBehaviour)verticalLayout).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(false);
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
			UUIItem val2 = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(false);
			}
		}
		UUIButtonComponent? button2 = GetButton(11);
		if (button2 != null)
		{
			UUIItem val3 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val3 != null)
			{
				val3.SetUIActive(false);
			}
		}
		UUIVerticalLayout? verticalLayout2 = GetVerticalLayout(40);
		if (verticalLayout2 != null)
		{
			UUIItem val4 = ((ULGUIBehaviour)verticalLayout2).RootUIComp.Get();
			if (val4 != null)
			{
				val4.SetUIActive(false);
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
