using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Activity;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.View;

public class MatchThreePopupInfoView : UiViewBase
{
	private enum EPopupInfoTab
	{
		Tile,
		Env
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreePopupInfoView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreePopupInfoView matchThreePopupInfoView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					matchThreePopupInfoView.Params = (matchThreePopupInfoView.OpenParam as MatchThreePopupInfoViewParams) ?? new MatchThreePopupInfoViewParams();
					UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = matchThreePopupInfoView.GetScrollViewWithScrollbar(3);
					Func<MatchThreePopupTileInfoItem> gridProxyCreateFunction = () => new MatchThreePopupTileInfoItem();
					AActor owner = ((UActorComponent)matchThreePopupInfoView.GetItem(4)).GetOwner();
					matchThreePopupInfoView.TileScroll = new GenericScrollViewNew<MatchThreePopupTileInfoItem, MatchThreeInfoItemData>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar2 = matchThreePopupInfoView.GetScrollViewWithScrollbar(5);
					Func<MatchThreePopupEnvInfoItem> gridProxyCreateFunction2 = () => new MatchThreePopupEnvInfoItem();
					AActor owner2 = ((UActorComponent)matchThreePopupInfoView.GetItem(6)).GetOwner();
					matchThreePopupInfoView.EnvScroll = new GenericScrollViewNew<MatchThreePopupEnvInfoItem, MatchThreeInfoItemData>(scrollViewWithScrollbar2, gridProxyCreateFunction2, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null));
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						matchThreePopupInfoView.TileScroll.RefreshByDataAsync(matchThreePopupInfoView.Params.TileList),
						matchThreePopupInfoView.EnvScroll.RefreshByDataAsync(matchThreePopupInfoView.Params.EnvList)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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

	private MatchThreePopupInfoViewParams? Params;

	private GenericScrollViewNew<MatchThreePopupTileInfoItem, MatchThreeInfoItemData>? TileScroll;

	private GenericScrollViewNew<MatchThreePopupEnvInfoItem, MatchThreeInfoItemData>? EnvScroll;

	private EPopupInfoTab CurrentTab;

	private bool NeedPlayItemStartOnAfterShow;

	public MatchThreePopupInfoView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (2, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (7, new Action(OnClickClose));
		num++;
		span2[num] = (8, new Action(OnClickClose));
		num++;
		span2[num] = (1, new Action<EToggleState>(OnClickTabTile));
		num++;
		span2[num] = (2, new Action<EToggleState>(OnClickTabEnv));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		RefreshView();
		MatchThreePopupInfoViewParams? matchThreePopupInfoViewParams = Params;
		if (matchThreePopupInfoViewParams != null && matchThreePopupInfoViewParams.HasFocus)
		{
			ApplyFocusScroll(useLateScroll: true);
		}
		NeedPlayItemStartOnAfterShow = true;
	}

	protected override UniTask OnPlayingStartSequenceAsync()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		PlayCurrentTabItemsStart();
		NeedPlayItemStartOnAfterShow = false;
		return UniTask.CompletedTask;
	}

	protected override void OnAfterPlayStartSequence()
	{
		if (!IsDestroyOrDestroying)
		{
			MatchThreePopupInfoViewParams? matchThreePopupInfoViewParams = Params;
			if (matchThreePopupInfoViewParams != null && matchThreePopupInfoViewParams.HasFocus)
			{
				ApplyFocusScroll(useLateScroll: false);
				PlayFocusHighlight();
				ApplyNavigationFocus();
			}
		}
	}

	protected override void OnAfterShow()
	{
		if (NeedPlayItemStartOnAfterShow && !IsDestroyOrDestroying)
		{
			NeedPlayItemStartOnAfterShow = false;
			PlayCurrentTabItemsStart();
		}
	}

	private void PlayCurrentTabItemsStart()
	{
		if (CurrentTab == EPopupInfoTab.Tile)
		{
			if (TileScroll == null)
			{
				return;
			}
			{
				foreach (MatchThreePopupTileInfoItem scrollItem in TileScroll.GetScrollItemList())
				{
					scrollItem.PlayStartSequence();
				}
				return;
			}
		}
		if (EnvScroll == null)
		{
			return;
		}
		foreach (MatchThreePopupEnvInfoItem scrollItem2 in EnvScroll.GetScrollItemList())
		{
			scrollItem2.PlayStartSequence();
		}
	}

	private void RefreshView()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if (Params == null)
		{
			return;
		}
		bool hasTile = Params.HasTile;
		bool hasEnv = Params.HasEnv;
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			UUIItem val = ((ULGUIBehaviour)extendToggle).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(hasTile);
			}
		}
		UUIExtendToggle? extendToggle2 = GetExtendToggle(2);
		if (extendToggle2 != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)extendToggle2).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(hasEnv);
			}
		}
		SwitchTab(ResolveDefaultTab(), fireEvent: false);
	}

	private EPopupInfoTab ResolveDefaultTab()
	{
		if (Params == null)
		{
			return EPopupInfoTab.Tile;
		}
		if (Params.FocusEnvIndex >= 0 && Params.HasEnv)
		{
			return EPopupInfoTab.Env;
		}
		if (Params.FocusTileIndex >= 0 && Params.HasTile)
		{
			return EPopupInfoTab.Tile;
		}
		if (!Params.HasTile)
		{
			return EPopupInfoTab.Env;
		}
		return EPopupInfoTab.Tile;
	}

	private void ApplyFocusScroll(bool useLateScroll)
	{
		if (Params != null)
		{
			if (CurrentTab == EPopupInfoTab.Tile)
			{
				ScrollToTile(Params.FocusTileIndex, useLateScroll);
			}
			else
			{
				ScrollToEnv(Params.FocusEnvIndex, useLateScroll);
			}
		}
	}

	private void ScrollToTile(int focusIndex, bool useLateScroll)
	{
		if (TileScroll == null || Params == null || focusIndex < 0 || focusIndex >= Params.TileList.Count)
		{
			return;
		}
		UUIItem val = TileScroll.GetScrollItemByIndex(focusIndex)?.GetRootItem();
		if (val != null)
		{
			if (useLateScroll)
			{
				TileScroll.LateScrollTo(val);
			}
			else
			{
				TileScroll.ScrollTo(val);
			}
		}
	}

	private void ScrollToEnv(int focusIndex, bool useLateScroll)
	{
		if (EnvScroll == null || Params == null || focusIndex < 0 || focusIndex >= Params.EnvList.Count)
		{
			return;
		}
		UUIItem val = EnvScroll.GetScrollItemByIndex(focusIndex)?.GetRootItem();
		if (val != null)
		{
			if (useLateScroll)
			{
				EnvScroll.LateScrollTo(val);
			}
			else
			{
				EnvScroll.ScrollTo(val);
			}
		}
	}

	private void PlayFocusHighlight()
	{
		if (Params != null && !IsDestroyOrDestroying)
		{
			if (CurrentTab == EPopupInfoTab.Tile)
			{
				PlaySingleTileHighlight(Params.FocusTileIndex);
			}
			else
			{
				PlaySingleEnvHighlight(Params.FocusEnvIndex);
			}
		}
	}

	private void ApplyNavigationFocus()
	{
		if (Params == null || IsDestroyOrDestroying)
		{
			return;
		}
		UUIItem val = null;
		if (CurrentTab == EPopupInfoTab.Tile)
		{
			if (TileScroll == null || Params.FocusTileIndex < 0 || Params.FocusTileIndex >= Params.TileList.Count)
			{
				return;
			}
			val = TileScroll.GetScrollItemByIndex(Params.FocusTileIndex)?.GetNavigationItem();
		}
		else
		{
			if (EnvScroll == null || Params.FocusEnvIndex < 0 || Params.FocusEnvIndex >= Params.EnvList.Count)
			{
				return;
			}
			val = EnvScroll.GetScrollItemByIndex(Params.FocusEnvIndex)?.GetNavigationItem();
		}
		if (val != null && ((UnrealObject)val).IsValid())
		{
			UiNavigationNewController.Instance.SetNavigationFocusForView(val, checkDirty: true);
		}
	}

	private void PlaySingleTileHighlight(int focusIndex)
	{
		if (TileScroll != null && Params != null && !IsDestroyOrDestroying && focusIndex >= 0 && focusIndex < Params.TileList.Count)
		{
			TileScroll.GetScrollItemByIndex(focusIndex)?.PlayHighlight();
		}
	}

	private void PlaySingleEnvHighlight(int focusIndex)
	{
		if (EnvScroll != null && Params != null && !IsDestroyOrDestroying && focusIndex >= 0 && focusIndex < Params.EnvList.Count)
		{
			EnvScroll.GetScrollItemByIndex(focusIndex)?.PlayHighlight();
		}
	}

	private void SwitchTab(EPopupInfoTab tab, bool fireEvent)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		bool flag = Params?.HasTile ?? false;
		bool flag2 = Params?.HasEnv ?? false;
		if (tab == EPopupInfoTab.Tile && !flag)
		{
			tab = EPopupInfoTab.Env;
		}
		if (tab == EPopupInfoTab.Env && !flag2)
		{
			tab = EPopupInfoTab.Tile;
		}
		bool flag3 = tab == EPopupInfoTab.Tile;
		CurrentTab = ((!flag3) ? EPopupInfoTab.Env : EPopupInfoTab.Tile);
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(flag3 ? 1 : 0), fireEvent, false, false);
		}
		UUIExtendToggle? extendToggle2 = GetExtendToggle(2);
		if (extendToggle2 != null)
		{
			extendToggle2.SetToggleState((EToggleState)(!flag3), fireEvent, false, false);
		}
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(3);
		if (scrollViewWithScrollbar != null)
		{
			UUIItem val = ((ULGUIBehaviour)scrollViewWithScrollbar).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(flag3 & flag);
			}
		}
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar2 = GetScrollViewWithScrollbar(5);
		if (scrollViewWithScrollbar2 != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)scrollViewWithScrollbar2).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(!flag3 & flag2);
			}
		}
	}

	private void OnClickTabTile(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			if (Params == null || !Params.HasTile)
			{
				SwitchTab(EPopupInfoTab.Env, fireEvent: false);
				return;
			}
			SwitchTab(EPopupInfoTab.Tile, fireEvent: false);
			PlayCurrentTabItemsStart();
		}
	}

	private void OnClickTabEnv(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			if (Params == null || !Params.HasEnv)
			{
				SwitchTab(EPopupInfoTab.Tile, fireEvent: false);
				return;
			}
			SwitchTab(EPopupInfoTab.Env, fireEvent: false);
			PlayCurrentTabItemsStart();
		}
	}

	private void OnClickClose()
	{
		CloseMe();
	}
}
