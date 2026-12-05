using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.Controller;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark.Misc;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Map.Misc;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.Module.WorldMap.SubViews.Common;
using CSharpScript.Game.Module.WorldMap.ViewComponent;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;

public class WorldMapSecondaryUiLayoutA : WorldMapSecondaryUi
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapSecondaryUiLayoutA _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapSecondaryUiLayoutA worldMapSecondaryUiLayoutA = _003C_003E4__this;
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
						goto IL_01f2;
					}
					val2 = ((WorldMapSecondaryUi)worldMapSecondaryUiLayoutA).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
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
				worldMapSecondaryUiLayoutA.ConfirmButton = new ButtonItem(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)worldMapSecondaryUiLayoutA.GetButton(11)).RootUIComp));
				worldMapSecondaryUiLayoutA.ConfirmButton.SetActive(visibility: true);
				worldMapSecondaryUiLayoutA.ConfirmButton.SetFunction(worldMapSecondaryUiLayoutA.OnConfirmBtnClick);
				worldMapSecondaryUiLayoutA.TrackBtn = new ButtonItem(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)worldMapSecondaryUiLayoutA.GetButton(28)).RootUIComp));
				worldMapSecondaryUiLayoutA.TrackBtn.SetFunction(worldMapSecondaryUiLayoutA.OnTrackBtnClick);
				worldMapSecondaryUiLayoutA.GotoBtn = new ButtonItem(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)worldMapSecondaryUiLayoutA.GetButton(29)).RootUIComp));
				worldMapSecondaryUiLayoutA.GotoBtn.SetFunction(worldMapSecondaryUiLayoutA.OnGotoBtnClick);
				worldMapSecondaryUiLayoutA.MapTipsActivateTipPanel = new MapTipsActivateTipPanel();
				worldMapSecondaryUiLayoutA.InitContext();
				List<UniTask> list = new List<UniTask> { worldMapSecondaryUiLayoutA.MapTipsActivateTipPanel.CreateByActorAsync(((UActorComponent)worldMapSecondaryUiLayoutA.GetItem(31)).GetOwner()) };
				worldMapSecondaryUiLayoutA.DeliveryPropView = new MediumItemListPanel();
				list.Add(worldMapSecondaryUiLayoutA.DeliveryPropView.CreateThenShowByActorAsync(((UActorComponent)worldMapSecondaryUiLayoutA.GetVerticalLayout(40)).GetOwner()));
				if (worldMapSecondaryUiLayoutA.AutoPilotContext != null)
				{
					list.Add(worldMapSecondaryUiLayoutA.AutoPilotContext.InitAutoPilotUi());
				}
				val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
					return;
				}
				goto IL_01f2;
				IL_01f2:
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

	private const float SCROLL_ARROW_TOLERANCE = 0.001f;

	private ButtonItem? ConfirmButton;

	protected ButtonItem? TrackBtn;

	protected ButtonItem? GotoBtn;

	protected MapTipsActivateTipPanel? MapTipsActivateTipPanel;

	protected MediumItemListPanel? DeliveryPropView;

	protected WorldMapSecondaryUiAutoPilotContext? AutoPilotContext;

	protected WorldMapSecondaryUiContext? LayoutContext;

	private Action? UpdateTopRightIconHandle;

	private (EMarkType, int)? LastScrollMark;

	private float LastScrollProgress;

	private float LastContentHeight = -1f;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = WorldMapDefine.SecondaryUiPanelComponentsRegisterInfoA;
		int num = 3;
		List<(int, Delegate)> list = new List<(int, Delegate)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Delegate)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (15, new Action(OnDetailBtnClick));
		num2++;
		span[num2] = (18, new Action(OnStripBtnClick));
		num2++;
		span[num2] = (39, new Action(OnDelBtnClick));
		BtnBindInfo = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RootItem.SetRaycastTarget(false);
		UpdateTopRightIconHandle = UpdateTopRightIconActive;
		EventSystem.Instance.Add(EEventName.OnMarkTopRightIconUpdate, UpdateTopRightIconHandle);
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(55);
		if (scrollViewWithScrollbar != null)
		{
			((ULGUIBehaviour)scrollViewWithScrollbar).OnLateUpdate.Bind((Action<float>)((float _) =>
			{
				RefreshScrollArrow();
			}));
		}
	}

	private void InitContext()
	{
		LayoutContext = new WorldMapSecondaryUiContext
		{
			SetSpriteByPathAction = SetSpriteByPath,
			Icon = GetSprite(0),
			Title = GetText(1),
			AreaText = GetText(3),
			AreaIconItem = GetItem(22),
			DescriptionText = GetText(4)
		};
		if (ConfirmButton != null)
		{
			LayoutContext.SetConfirmBtnItem(ConfirmButton);
		}
		LayoutContext.TrackButtonItem = TrackBtn;
		LayoutContext.DownStateIcon = GetSprite(23);
		LayoutContext.PanelProgressItem = GetItem(14);
		LayoutContext.PanelListLayout = GetVerticalLayout(5);
		LayoutContext.DelButton = GetButton(39);
		LayoutContext.MapTipsActivateTipPanel = MapTipsActivateTipPanel;
		AutoPilotContext = new WorldMapSecondaryUiAutoPilotContext(LayoutContext);
		AutoPilotContext.SetCloseSecondaryUiFunction(Close);
		AutoPilotContext.SetDownStateBtnRoot(GetItem(27));
		AutoPilotContext.SetUiParent(GetItem(47));
		AutoPilotContext.RefreshPanelCallback = RefreshPanel;
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnMarkTopRightIconUpdate, UpdateTopRightIconHandle);
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(55);
		if (scrollViewWithScrollbar != null)
		{
			((FScriptDelegate)((ULGUIBehaviour)scrollViewWithScrollbar).OnLateUpdate).Unbind();
		}
		ConfirmButton?.Destroy();
		TrackBtn?.Destroy();
		GotoBtn?.Destroy();
		MapTipsActivateTipPanel?.Destroy();
		base.OnBeforeDestroy();
	}

	protected override void SetupWorldMapSecondaryUiLayout()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		GetItem(14).SetUIActive(true);
		GetItem(26).SetUIActive(false);
		((ULGUIBehaviour)GetVerticalLayout(5)).RootUIComp.Get().SetUIActive(true);
		GetItem(25).SetUIActive(false);
		GetItem(9).SetUIActive(false);
		GetItem(12).SetUIActive(false);
		GetItem(8).SetUIActive(false);
		((ULGUIBehaviour)GetVerticalLayout(16)).RootUIComp.Get().SetUIActive(false);
		((UUIItem)GetSprite(24)).SetUIActive(false);
		MapTipsActivateTipPanel?.SetUiActive(visibility: false);
		((ULGUIBehaviour)GetButton(39)).RootUIComp.Get().SetUIActive(false);
		((ULGUIBehaviour)GetVerticalLayout(40)).RootUIComp.Get().SetUIActive(false);
		AutoPilotContext?.SetMap(Map);
		AutoPilotContext?.SetDownStateBtnRootActive(isActive: true);
		AutoPilotContext?.SetAutoPilotNavBtnActive(isActive: false);
		AutoPilotContext?.RefreshAutoPilotTrackBtnGroup(isAutoPilotTrack: false);
		UUIItem? item = GetItem(53);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(54);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	private void RefreshScrollArrow()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(55);
		if (scrollViewWithScrollbar == null)
		{
			return;
		}
		bool flag = !((UUIScrollViewComponent)scrollViewWithScrollbar).CheckContentUnderSize();
		float num = ((UUIScrollViewComponent)scrollViewWithScrollbar).Progress.Y;
		MarkItem markItem = LayoutContext?.MarkItem;
		(EMarkType, int)? tuple = ((markItem != null) ? new (EMarkType, int)?((markItem.MarkType, markItem.MarkId)) : (((EMarkType, int)?)null));
		(EMarkType, int)? tuple2 = tuple;
		(EMarkType, int)? lastScrollMark = LastScrollMark;
		bool hasValue = tuple2.HasValue;
		if (hasValue != lastScrollMark.HasValue)
		{
			goto IL_00c1;
		}
		if (hasValue)
		{
			(EMarkType, int) valueOrDefault = tuple2.GetValueOrDefault();
			(EMarkType, int) valueOrDefault2 = lastScrollMark.GetValueOrDefault();
			if (valueOrDefault.Item1 != valueOrDefault2.Item1 || valueOrDefault.Item2 != valueOrDefault2.Item2)
			{
				goto IL_00c1;
			}
		}
		goto IL_00df;
		IL_00c1:
		LastScrollMark = tuple;
		LastScrollProgress = 0f;
		LastContentHeight = -1f;
		goto IL_00df;
		IL_00df:
		AUIBaseActor content = ((UUIScrollViewComponent)scrollViewWithScrollbar).GetContent();
		float? num2;
		if (content == null)
		{
			num2 = null;
		}
		else
		{
			UUIItem uIItem = content.GetUIItem();
			num2 = ((uIItem != null) ? new float?(uIItem.GetHeight()) : ((float?)null));
		}
		float? num3 = num2;
		float valueOrDefault3 = num3.GetValueOrDefault();
		if (Math.Abs(valueOrDefault3 - LastContentHeight) > 0.0001f)
		{
			LastContentHeight = valueOrDefault3;
			scrollViewWithScrollbar.ScrollToEnd();
			((UUIScrollViewComponent)scrollViewWithScrollbar).SetScrollProgress(LastScrollProgress);
			num = LastScrollProgress;
		}
		if (flag)
		{
			LastScrollProgress = Math.Clamp(num, 0f, 1f);
		}
		UUIItem? item = GetItem(53);
		if (item != null)
		{
			item.SetUIActive(flag && num > 0.001f);
		}
		UUIItem? item2 = GetItem(54);
		if (item2 != null)
		{
			item2.SetUIActive(flag && num < 0.999f);
		}
	}

	protected bool UpdateQuickGoto()
	{
		bool flag = MarkUiUtils.IsShowGoto(LayoutContext.MarkItem);
		UpdateQuickGotoActive(flag);
		return flag;
	}

	protected void UpdateQuickGotoActive(bool showGoto)
	{
		MarkItem markItem = LayoutContext.MarkItem;
		GetItem(32).SetUIActive(showGoto);
		if (showGoto)
		{
			UUIButtonComponent? button = GetButton(29);
			bool allowTeleportByUi = TeleportModel.Instance.AllowTeleportByUi;
			bool flag = MarkUiUtils.FindNearbyValidGotoMark(Map, markItem) != null || IsFastReturnAvailable();
			((UUISelectableComponent)button).SetSelfInteractive(allowTeleportByUi & flag);
			bool flag2 = markItem.IsMarkDisabled();
			MapTipsActivateTipPanel?.SetUiActive(((!allowTeleportByUi || !flag) | flag2) && !HonamiStoryUtil.CheckInHonamiStoryDungeon());
			if (flag2)
			{
				UpdateHidePlayMapTipPanel();
			}
			else
			{
				MapTipsActivateTipPanel?.SetDistanceTips();
			}
		}
		else
		{
			UpdateHidePlayMapTipPanel();
		}
	}

	protected virtual bool IsFastReturnAvailable()
	{
		return false;
	}

	protected void UpdateHidePlayMapTipPanel()
	{
		MarkItem markItem = LayoutContext.MarkItem;
		bool flag = markItem.IsMarkDisabled();
		MapTipsActivateTipPanel?.SetUiActive(flag);
		if (flag)
		{
			MapTipsActivateTipPanel?.SetHideTip(markItem.GetMarkHideReason());
		}
	}

	protected virtual void UpdateEnableFastMoveLayout()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Invalid comparison between Unknown and I4
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		MarkItem markItem = LayoutContext.MarkItem;
		ConfigMarkItem configMarkItem = LayoutContext.MarkItem as ConfigMarkItem;
		bool flag = (int)MapModel.Instance.GetMarkExtraShowState(markItem.MarkId).ShowFlag != 2;
		bool flag2 = !(configMarkItem?.IsLocked ?? false);
		int num;
		MapMark val;
		if (configMarkItem == null)
		{
			num = 0;
		}
		else
		{
			Nullable markConfig = configMarkItem.MarkConfig;
			int? num2;
			if (!markConfig.HasValue)
			{
				num2 = null;
			}
			else
			{
				val = markConfig.GetValueOrDefault();
				num2 = val.EnableQuickTransfer;
			}
			num = ((num2 == 1) ? 1 : 0);
		}
		bool flag3 = (byte)num != 0;
		LayoutContext?.SetConfirmBtnActive(flag3 & flag2);
		ConfirmButton?.SetEnableClick(flag2);
		UpdateQuickGotoActive(!flag3 || !flag2);
		Nullable configMark = MapConfig.Instance.GetConfigMark(markItem.MarkId);
		if (configMark.HasValue)
		{
			val = configMark.Value;
			if (val.IsDisableBtnGoto)
			{
				GetItem(27).SetUIActive(false);
			}
		}
		if (!flag)
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_MarkBlock");
			UpdateTopRightIcon(active: true, resourcePath);
		}
		else
		{
			UpdateTopRightIconActive();
		}
	}

	protected void UpdateMarkItemRelativeLayout()
	{
		UpdateMultiMap();
		UpdateTopRightIconActive();
	}

	protected void UpdateMultiMap()
	{
		bool flag = LayoutContext.MarkItem.ShowSecondaryUiMultiMapIcon();
		((UUIItem)GetSprite(23)).SetUIActive(flag);
		if (flag)
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_MarkMultiMapSelect");
			SetSpriteByPath(resourcePath, GetSprite(23), setSize: false);
		}
	}

	protected void UpdateTopRightIconActive()
	{
		MarkItem markItem = LayoutContext.MarkItem;
		if (markItem != null)
		{
			bool showTopRightIcon = markItem.ShowTopRightIcon;
			string topRightIconPath = markItem.TopRightIconPath;
			UpdateTopRightIcon(showTopRightIcon, topRightIconPath);
		}
	}

	protected void UpdateTopRightIconByTeleportState()
	{
		MarkItem markItem = LayoutContext.MarkItem;
		if (!MapModel.Instance.IsMarkDisable(markItem.MarkId, markItem.IsMarkDisabled()))
		{
			UpdateTopRightIcon(active: false);
			return;
		}
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_MarkBlock");
		UpdateTopRightIcon(active: true, resourcePath);
	}

	protected void UpdateTopRightIcon(bool active, string? iconPath = null)
	{
		((UUIItem)GetSprite(24)).SetUIActive(active);
		if (active && !StringUtils.IsEmpty(iconPath))
		{
			SetSpriteByPath(iconPath, GetSprite(24), setSize: false);
		}
	}

	protected void UpdateRightDownIconActive()
	{
		UpdateMultiMapIconActive();
	}

	protected void UpdateMultiMapIconActive()
	{
		bool flag = LayoutContext.MarkItem.ShowSecondaryUiMultiMapIcon();
		if (flag)
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_MarkMultiMapSelect");
			UpdateDownStateIcon(flag, resourcePath);
		}
		else
		{
			UpdateDownStateIcon(flag);
		}
	}

	protected void UpdateDownStateIcon(bool active, string? iconPath = null)
	{
		((UUIItem)GetSprite(23)).SetUIActive(active);
		if (active && !StringUtils.IsEmpty(iconPath))
		{
			SetSpriteByPath(iconPath, GetSprite(23), setSize: false);
		}
	}

	protected bool UpdateDeliveryPropLayout()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		Nullable markConfig = (LayoutContext.MarkItem as ConfigMarkItem).MarkConfig;
		List<TItem> list = null;
		MapMark value = markConfig.Value;
		if (value.DeliveryPropLength > 0)
		{
			list = new List<TItem>();
			int num = 0;
			while (true)
			{
				int num2 = num;
				value = markConfig.Value;
				if (num2 >= value.DeliveryPropLength)
				{
					break;
				}
				value = markConfig.Value;
				Nullable val = value.DeliveryProp(num);
				TItem tItem = default;
				DicIntInt value2 = val.Value;
				tItem.ItemData = new InventoryDefine.GetItemData(value2.Key, 0);
				value2 = val.Value;
				tItem.Count = value2.Value;
				TItem item = tItem;
				list.Add(item);
				num++;
			}
		}
		if ((list?.Count ?? 0) > 0)
		{
			UpdateRewardLayoutByList(list, "Mark_Submit_Material_Text");
			return true;
		}
		((ULGUIBehaviour)GetVerticalLayout(40)).RootUIComp.Get().SetUIActive(false);
		return false;
	}

	public void UpdateRewardLayout(int dropId, string titleKey)
	{
		List<TItem> itemListByDropId = GetItemListByDropId(dropId);
		UpdateRewardLayoutByList(itemListByDropId, titleKey);
	}

	public List<TItem> GetItemListByDropId(int dropId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		List<TItem> list = new List<TItem>();
		Nullable dropPackage = RewardConfig.Instance.GetDropPackage(dropId);
		if (dropPackage.HasValue)
		{
			DropPackage val = dropPackage.GetValueOrDefault();
			if (val.DropPreviewLength > 0)
			{
				int num = 0;
				while (true)
				{
					int num2 = num;
					val = dropPackage.Value;
					if (num2 >= val.DropPreviewLength)
					{
						break;
					}
					val = dropPackage.Value;
					Nullable val2 = val.DropPreview(num);
					TItem item = default;
					DicIntInt value = val2.Value;
					item.ItemData = new InventoryDefine.GetItemData(value.Key, 0);
					value = val2.Value;
					item.Count = value.Value;
					list.Add(item);
					num++;
				}
			}
		}
		return list;
	}

	public void UpdateRewardLayoutByList(List<TItem> list, string titleKey)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (list.Count != 0)
		{
			((ULGUIBehaviour)GetVerticalLayout(40)).RootUIComp.Get().SetUIActive(true);
			DeliveryPropView.SetTitleNewTxt(titleKey);
			DeliveryPropView.Refresh(list);
		}
	}

	protected virtual void OnConfirmBtnClick(int index)
	{
		HandleTeleportAndTrack();
	}

	protected virtual void OnTrackBtnClick(int index)
	{
		HandleTrack();
	}

	protected virtual void OnGotoBtnClick(int index)
	{
		HandleQuickGoto();
	}

	protected virtual void OnDetailBtnClick()
	{
	}

	protected virtual void OnStripBtnClick()
	{
	}

	protected virtual void OnDelBtnClick()
	{
	}

	protected virtual void HandleTeleportAndTrack()
	{
		if (!HandleTeleport())
		{
			HandleTrack();
		}
	}

	protected virtual void HandleFastMoveAndTrack()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		ConfigMarkItem configMarkItem = LayoutContext.MarkItem as ConfigMarkItem;
		bool num = configMarkItem == null || !configMarkItem.IsLocked;
		int num2;
		if (configMarkItem == null)
		{
			num2 = 0;
		}
		else
		{
			Nullable markConfig = configMarkItem.MarkConfig;
			int? num3;
			if (!markConfig.HasValue)
			{
				num3 = null;
			}
			else
			{
				MapMark valueOrDefault = markConfig.GetValueOrDefault();
				num3 = valueOrDefault.EnableQuickTransfer;
			}
			num2 = ((num3 == 1) ? 1 : 0);
		}
		bool flag = (byte)num2 != 0;
		if (num & flag)
		{
			HandleTeleportAndTrack();
		}
		else
		{
			HandleTrack();
		}
	}

	protected virtual bool HandleTeleport()
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		if (!(LayoutContext.MarkItem is ConfigMarkItem configMarkItem))
		{
			return false;
		}
		if (configMarkItem.IsLocked)
		{
			return false;
		}
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("markId", configMarkItem.MarkId);
		buffer[1] = ("IsTracked", configMarkItem.IsTracked);
		MapLogger.Debug((ELogAuthor)87, "[地图系统]->传送", buffer);
		Nullable markConfig = configMarkItem.MarkConfig;
		if (markConfig.HasValue)
		{
			MapMark valueOrDefault = markConfig.GetValueOrDefault();
			if (valueOrDefault.InstanceDungeonId != 0)
			{
				WorldMapController.Instance.TryEntityTeleport(configMarkItem.MarkConfigId);
				goto IL_00c8;
			}
		}
		WorldMapController.Instance.TryTeleport(configMarkItem.MarkConfigId);
		goto IL_00c8;
		IL_00c8:
		return true;
	}

	protected virtual void HandleTrack()
	{
		MarkItem markItem = LayoutContext.MarkItem;
		if (markItem != null)
		{
			CheckAndShowCrossMapTips(markItem);
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("markId", markItem.MarkId);
			buffer[1] = ("IsTracked", markItem.IsTracked);
			MapLogger.Debug((ELogAuthor)64, "[地图系统]->追踪", buffer);
			MapController.Instance.RequestTrackMapMark(new TrackMapMarkParams
			{
				MarkType = markItem.MarkType,
				MarkId = markItem.MarkId,
				Track = !markItem.IsTracked
			});
			Close();
		}
	}

	protected virtual void HandleQuickGoto()
	{
		MarkItem markItem = LayoutContext.MarkItem;
		MarkItem markItem2 = MarkUiUtils.FindNearbyValidGotoMark(Map, markItem);
		if (markItem2 != null)
		{
			MarkUiUtils.QuickGotoTeleport(markItem, markItem2, Close);
		}
	}

	protected override void OnAfterShowWorldMapSecondaryUi()
	{
		AutoPilotContext?.UpdateAutoPilotState();
	}

	private void RefreshPanel(MarkItem? markItem)
	{
		OnRefreshPanel();
	}

	protected virtual void OnRefreshPanel()
	{
		WorldMapSecondaryUiLayoutHelper.UpdateTrackButtonTextWithTrackStyle(LayoutContext);
	}
}
