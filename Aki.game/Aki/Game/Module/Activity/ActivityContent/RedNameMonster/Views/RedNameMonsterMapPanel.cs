using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Data.PathLine.FogLine;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Map.View.BaseMap;
using CSharpScript.Game.Module.Map.View.BaseMap.Assistant;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Module.WorldMap.SubViews;
using CSharpScript.Game.Module.WorldMap.ViewComponent;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.RedNameMonster.Views;

public class RedNameMonsterMapPanel : WorldMapExtraUiPanel
{
	private enum EComponents
	{
		ItemCaption,
		ItemBtnEntrance,
		PnlMapControl,
		BtnMapAdd,
		BtnMapDec,
		SliderMap,
		ArtTxtLeft,
		ArtTxtRight,
		TogNpcArea,
		PnlNpcArea,
		ContentNpcArea,
		ItemNpcArea,
		PnlHallEntrance,
		SprLevelColor01,
		SprLevelColor02
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCloseMapViewAsync_003Ed__62 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RedNameMonsterMapPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RedNameMonsterMapPanel redNameMonsterMapPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0091;
				}
				if (!redNameMonsterMapPanel.IsMapViewClosing)
				{
					redNameMonsterMapPanel.IsMapViewClosing = true;
					if (!redNameMonsterMapPanel.IsDestroyOrDestroying)
					{
						redNameMonsterMapPanel.ExtraUiPanelComponent.ClearClickItem();
					}
					UniTask val2 = redNameMonsterMapPanel.PlayMapViewSeqAsync("Close");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseMapViewAsync_003Ed__62>(ref val, ref this);
						return;
					}
					goto IL_0091;
				}
				goto end_IL_000e;
				IL_0091:
				val.GetResult();
				if (!redNameMonsterMapPanel.IsDestroyOrDestroying)
				{
					redNameMonsterMapPanel.CloseMe();
				}
				WorldMapController.Instance.CloseWorldMap();
				end_IL_000e:;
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
	private struct _003CCreateCaptionItem_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RedNameMonsterMapPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RedNameMonsterMapPanel redNameMonsterMapPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0096;
				}
				UUIItem? item = redNameMonsterMapPanel.GetItem(0);
				AActor val2 = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
				if (val2 != null)
				{
					redNameMonsterMapPanel.CaptionItem = new PopupCaptionItem();
					UniTask val3 = redNameMonsterMapPanel.CaptionItem.CreateThenShowByActorAsync(val2);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCaptionItem_003Ed__42>(ref val, ref this);
						return;
					}
					goto IL_0096;
				}
				goto end_IL_000e;
				IL_0096:
				val.GetResult();
				redNameMonsterMapPanel.CaptionItem.SetCloseCallBack(redNameMonsterMapPanel.OnClickClose);
				redNameMonsterMapPanel.CaptionItem.CreateHomeBtn(EUiViewName.WorldMapView);
				end_IL_000e:;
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
	private struct _003CCreateDetailPanel_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RedNameMonsterMapPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RedNameMonsterMapPanel redNameMonsterMapPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					redNameMonsterMapPanel.DetailPanel = new RedNameMonsterMapDetailPanel();
					UniTask val = redNameMonsterMapPanel.DetailPanel.CreateThenShowByResourceIdAsync("UiItem_MapTips", redNameMonsterMapPanel.RootItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateDetailPanel_003Ed__41>(ref val2, ref this);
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
				redNameMonsterMapPanel.DetailPanel.DataInit(redNameMonsterMapPanel.OnDetailPanelHide, redNameMonsterMapPanel.OnClickDetailPanelGo);
				redNameMonsterMapPanel.DetailPanel.SetUiActive(visibility: false);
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
	private struct _003CCreateHallEntrance_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RedNameMonsterMapPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RedNameMonsterMapPanel redNameMonsterMapPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0095;
				}
				UUIItem? item = redNameMonsterMapPanel.GetItem(1);
				AActor val2 = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
				if (val2 != null)
				{
					redNameMonsterMapPanel.HallEntrance = new RedNameMonsterHallEntrance();
					UniTask val3 = redNameMonsterMapPanel.HallEntrance.CreateThenShowByActorAsync(val2);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateHallEntrance_003Ed__43>(ref val, ref this);
						return;
					}
					goto IL_0095;
				}
				goto end_IL_000e;
				IL_0095:
				val.GetResult();
				redNameMonsterMapPanel.HallEntrance.DataInit();
				redNameMonsterMapPanel.RefreshHallEntranceLevelColor();
				end_IL_000e:;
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
	private struct _003COnBeforeStartAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RedNameMonsterMapPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RedNameMonsterMapPanel redNameMonsterMapPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						redNameMonsterMapPanel.CreateDetailPanel(),
						redNameMonsterMapPanel.CreateCaptionItem(),
						redNameMonsterMapPanel.CreateHallEntrance()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__24>(ref val2, ref this);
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
	private struct _003CPlayMapViewSeqAsync_003Ed__61 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RedNameMonsterMapPanel _003C_003E4__this;

		public string seqKey;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RedNameMonsterMapPanel redNameMonsterMapPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008e;
				}
				if (redNameMonsterMapPanel.MapViewSeqPlayer != null)
				{
					UniTask val2 = redNameMonsterMapPanel.MapViewSeqPlayer.PlaySequenceAsync(seqKey, new CustomPromise<bool>());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayMapViewSeqAsync_003Ed__61>(ref val, ref this);
						return;
					}
					goto IL_008e;
				}
				goto end_IL_000e;
				IL_008e:
				val.GetResult();
				end_IL_000e:;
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

	private int CurrentSelectedMonsterId;

	private int CurrentExpandedNpcAreaId;

	private PopupCaptionItem? CaptionItem;

	private RedNameMonsterMapDetailPanel? DetailPanel;

	private RedNameMonsterHallEntrance? HallEntrance;

	private GenericLayoutNew<RedNameMonsterNpcAreaItem>? NpcAreaLayout;

	private LongPressButton? ZoomInButton;

	private LongPressButton? ZoomOutButton;

	private UiSequencePlayer? NpcListSeqPlayer;

	private UiSequencePlayer? MapViewSeqPlayer;

	private TimerHandle? CdRefreshTimer;

	private bool IsMapViewFirstShow = true;

	private bool IsMapViewClosing;

	private bool IsGuideShownEventPending;

	private bool IsOwnerViewShowCompleted;

	private UDataTable? DtFogToArea;

	private WorldMapView? MapView => ExtraUiPanelComponent.WorldMapUiComponent?.OwnerView as WorldMapView;

	public override EMarkType[] GetExtraMarkTypes()
	{
		return new EMarkType[1] { EMarkType.RedNameMonster };
	}

	public override int[] GetExtraMarkIds()
	{
		return NoLinq.ToArray<int>((IEnumerable<int>)RedNameMonsterConfig.Instance.GetAllMapMarkId());
	}

	public override UUISliderComponent? GetScaleSlider()
	{
		return GetSlider(5);
	}

	public override bool GetIsEnableMapCursorButton()
	{
		return CurrentSelectedMonsterId == 0;
	}

	public RedNameMonsterMapPanel(EWorldMapExtraUiPanelName panelName, WorldMapExtraUiPanelComponent extraUiPanelComponent)
		: base(panelName, extraUiPanelComponent)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 15;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUISliderComponent));
		num2++;
		span[num2] = (6, typeof(UUIArtText));
		num2++;
		span[num2] = (7, typeof(UUIArtText));
		num2++;
		span[num2] = (8, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUISprite));
		num2++;
		span[num2] = (14, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (8, new Action<EToggleState>(OnToggleNpcArea));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__24))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitZoomButtons();
		InitNpcAreaLayout();
		InitNpcAreaView();
		InitNpcListSequencePlayer();
		InitMapViewSequencePlayer();
		BindEvents();
	}

	protected override void OnBeforeShow()
	{
		IsGuideShownEventPending = false;
		IsOwnerViewShowCompleted = MapView?.IsShow ?? false;
		BindVisibleEvents();
		ApplyFogLight();
		RefreshProgress();
		RefreshHallEntrance();
		ActivityRedNameMonsterController.Instance.RequestAllMonsterCycleStates();
	}

	protected override void OnAfterShow()
	{
		PlayMapViewSeq(IsMapViewFirstShow ? "Start" : "ShowView");
		IsMapViewFirstShow = false;
		RefreshCdItems();
		IsGuideShownEventPending = true;
		TryEmitGuideShownEvent();
	}

	public override void OnOwnerViewAfterShow()
	{
		IsOwnerViewShowCompleted = true;
		TryEmitGuideShownEvent();
	}

	private void TryEmitGuideShownEvent()
	{
		if (!IsGuideShownEventPending)
		{
			return;
		}
		if (!IsOwnerViewShowCompleted)
		{
			WorldMapView? mapView = MapView;
			if (mapView == null || !mapView.IsShow)
			{
				return;
			}
		}
		IsGuideShownEventPending = false;
		EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "RedNameMonsterMapPanelShown");
	}

	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		IsGuideShownEventPending = false;
		IsOwnerViewShowCompleted = false;
		UnBindVisibleEvents();
		StopCdRefreshTimer();
		if (!IsMapViewClosing)
		{
			SetHideOpenParams();
			PlayMapViewSeq("HideView");
		}
		return UniTask.CompletedTask;
	}

	protected override void OnBeforeDestroy()
	{
		UnBindEvents();
		StopCdRefreshTimer();
		ClearSequencePlayer();
		ZoomInButton?.OnDestroy();
		ZoomOutButton?.OnDestroy();
		MapView?.SetMapCursorSelected(selected: false);
	}

	private void BindEvents()
	{
		EventSystem.Instance.Add(EEventName.RedNameMonsterLocateMonster, (Delegate)new Action<int>(LocateAndSelectMonster));
		EventSystem.Instance.Add(EEventName.RedNameMonsterCycleRefresh, (Delegate)new Action<int[]>(OnCycleStateChange));
	}

	private void UnBindEvents()
	{
		EventSystem.Instance.Remove(EEventName.RedNameMonsterLocateMonster, (Delegate)new Action<int>(LocateAndSelectMonster));
		EventSystem.Instance.Remove(EEventName.RedNameMonsterCycleRefresh, (Delegate)new Action<int[]>(OnCycleStateChange));
	}

	private void BindVisibleEvents()
	{
		EventSystem.Instance.Add(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(OnMapInputControllerChange));
		EventSystem.Instance.Add(EEventName.MapOpenFogFullUpdate, (Delegate)new Action<IReadOnlyDictionary<int, bool>>(OnMapOpenFogFullUpdate));
	}

	private void UnBindVisibleEvents()
	{
		EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(OnMapInputControllerChange));
		EventSystem.Instance.Remove(EEventName.MapOpenFogFullUpdate, (Delegate)new Action<IReadOnlyDictionary<int, bool>>(OnMapOpenFogFullUpdate));
	}

	private void RefreshCdItems()
	{
		EventSystem.Instance.Emit(EEventName.RedNameMonsterCycleRefresh, Array.Empty<int>());
	}

	private void RefreshCdTimer()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected Obj, but got Unknown
		bool flag = false;
		foreach (RedNameMonster item in RedNameMonsterConfig.Instance.GetAllMonsterConfig())
		{
			RedNameMonster current = item;
			if ((RedNameMonsterUtil.GetMonsterViewState(current.Id) & ERedNameMonsterViewState.InCd) != 0)
			{
				flag = true;
				break;
			}
		}
		if (flag && CdRefreshTimer == null)
		{
			CdRefreshTimer = TimerSystem.Instance.Forever((TTimerAction)OnCdRefreshTimer, (float)TimeUtil.Instance.InverseMillisecond, 1f, (Stat)null, (string)null, true);
		}
		else if (!flag)
		{
			StopCdRefreshTimer();
		}
	}

	private void StopCdRefreshTimer()
	{
		if (CdRefreshTimer != null)
		{
			TimerSystem.Instance.Remove(CdRefreshTimer);
			CdRefreshTimer = null;
		}
	}

	private void SetHideOpenParams()
	{
		WorldMapUiEntity worldMapUiComponent = ExtraUiPanelComponent.WorldMapUiComponent;
		WorldMapMoveComponent worldMapMoveComponent = worldMapUiComponent?.MoveComponent;
		if (worldMapUiComponent != null && worldMapMoveComponent != null && worldMapUiComponent.Map != null)
		{
			worldMapUiComponent.OpenParams = new WorldMapViewOpenParams
			{
				MapId = worldMapUiComponent.MapId,
				StartWorldPosition = worldMapMoveComponent.MapUiPosition,
				SkipToExtraUiName = EWorldMapExtraUiPanelName.RedNameMonsterMap
			};
		}
	}

	public override IEnumerable<string>? GetTileRange()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		int myActivityId = ActivityRedNameMonsterController.Instance.MyActivityId;
		Nullable redNameMonsterActivity = RedNameMonsterConfig.Instance.GetRedNameMonsterActivity(myActivityId);
		if (redNameMonsterActivity.HasValue)
		{
			RedNameMonsterActivity value = redNameMonsterActivity.Value;
			if (value.TileRangeLength >= 4)
			{
				string[] array = new string[2];
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
				value = redNameMonsterActivity.Value;
				defaultInterpolatedStringHandler.AppendFormatted(value.TileRange(0));
				defaultInterpolatedStringHandler.AppendLiteral("_");
				value = redNameMonsterActivity.Value;
				defaultInterpolatedStringHandler.AppendFormatted(value.TileRange(1));
				array[0] = defaultInterpolatedStringHandler.ToStringAndClear();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
				value = redNameMonsterActivity.Value;
				defaultInterpolatedStringHandler.AppendFormatted(value.TileRange(2));
				defaultInterpolatedStringHandler.AppendLiteral("_");
				value = redNameMonsterActivity.Value;
				defaultInterpolatedStringHandler.AppendFormatted(value.TileRange(3));
				array[1] = defaultInterpolatedStringHandler.ToStringAndClear();
				return new _003C_003Ez__ReadOnlyArray<string>(array);
			}
		}
		return null;
	}

	[AsyncStateMachine(typeof(_003CCreateDetailPanel_003Ed__41))]
	private UniTask CreateDetailPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateDetailPanel_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateDetailPanel_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateCaptionItem_003Ed__42))]
	private UniTask CreateCaptionItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateCaptionItem_003Ed__42 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateCaptionItem_003Ed__42>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateHallEntrance_003Ed__43))]
	private UniTask CreateHallEntrance()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateHallEntrance_003Ed__43 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateHallEntrance_003Ed__43>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitNpcAreaView()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(8);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)1, false, false, false);
		}
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			((UActorComponent)item).SetActive(true, false);
		}
		ExpandNpcAreaByMonsterId(RedNameMonsterUtil.GetInitialMapMonsterId());
	}

	private void InitNpcAreaLayout()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		UUIVerticalLayout verticalLayout = GetVerticalLayout(10);
		UUIItem item = GetItem(11);
		NpcAreaLayout = new GenericLayoutNew<RedNameMonsterNpcAreaItem>((UUILayoutBase)(object)verticalLayout, OnCreateAreaItem, item);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		IReadOnlyList<RedNameArea> allAreaConfig = RedNameMonsterConfig.Instance.GetAllAreaConfig();
		List<int> list = new List<int>(allAreaConfig.Count);
		foreach (RedNameArea item2 in allAreaConfig)
		{
			RedNameArea current = item2;
			list.Add(current.Id);
		}
		NpcAreaLayout.RebuildLayoutByDataNew(list);
	}

	private void InitZoomButtons()
	{
		UUIButtonComponent button = GetButton(3);
		if (button != null)
		{
			ZoomInButton = new LongPressButton(button, (float _) =>
			{
				OnZoomIn();
			});
		}
		UUIButtonComponent button2 = GetButton(4);
		if (button2 != null)
		{
			ZoomOutButton = new LongPressButton(button2, (float _) =>
			{
				OnZoomOut();
			});
		}
	}

	private void InitNpcListSequencePlayer()
	{
		if (NpcListSeqPlayer == null)
		{
			UUIItem item = GetItem(9);
			if (item != null)
			{
				NpcListSeqPlayer = new UiSequencePlayer(item);
			}
		}
	}

	private void InitMapViewSequencePlayer()
	{
		if (MapViewSeqPlayer == null)
		{
			UUIItem rootItem = GetRootItem();
			if (rootItem != null)
			{
				MapViewSeqPlayer = new UiSequencePlayer(rootItem);
			}
		}
	}

	private void ClearSequencePlayer()
	{
		NpcListSeqPlayer?.Clear();
		NpcListSeqPlayer = null;
		MapViewSeqPlayer?.Clear();
		MapViewSeqPlayer = null;
	}

	private void RefreshProgress()
	{
		int clearedPointCount = RedNameMonsterUtil.GetClearedPointCount();
		int count = RedNameMonsterConfig.Instance.GetAllMonsterConfig().Count;
		UUIArtText? artText = GetArtText(6);
		if (artText != null)
		{
			artText.SetText(clearedPointCount.ToString());
		}
		UUIArtText? artText2 = GetArtText(7);
		if (artText2 != null)
		{
			artText2.SetText("/" + count);
		}
	}

	private void RefreshHallEntrance()
	{
		HallEntrance?.RefreshView();
		RefreshHallEntranceLevelColor();
	}

	private void RefreshHallEntranceLevelColor()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		int lowestUncheckedBossId = RedNameMonsterUtil.GetLowestUncheckedBossId();
		bool flag = RedNameMonsterUtil.GetBossLevelAndNeedCount(lowestUncheckedBossId).Level > 1 || lowestUncheckedBossId == 0;
		int[] array = new int[2] { 13, 14 };
		foreach (int name in array)
		{
			UUISprite sprite = GetSprite(name);
			if (sprite != null)
			{
				bool flag2 = flag;
				Nullable val = ((UUIItem)sprite).changeColor;
				((UUIItem)sprite).SetChangeColor(flag2, ref val);
			}
		}
	}

	private void SetHallEntranceVisible(bool visible)
	{
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(visible);
		}
	}

	private void SetItemCaptionVisible(bool visible)
	{
		CaptionItem?.SetUiActive(visible);
	}

	private void SetSelectedMonster(RedNameMonster monster)
	{
		CurrentSelectedMonsterId = monster.Id;
		ExpandNpcArea(monster.AreaId);
		SyncNpcSelection(monster.Id);
		ShowSelectedMonsterDetail(monster.Id);
		EventSystem.Instance.Emit(EEventName.SetWorldMapCursorButtonVisible, p1: false);
	}

	public void CancelSelectedMonster()
	{
		CurrentSelectedMonsterId = 0;
		ExtraUiPanelComponent.ClearClickItem();
		ExtraUiPanelComponent.WorldMapUiComponent?.InteractComponent.SetJoystickFocus(value: true);
		DetailPanel?.HidePanel();
		SyncNpcSelection(0);
		SetHallEntranceVisible(visible: true);
		SetItemCaptionVisible(visible: true);
		EventSystem.Instance.Emit(EEventName.SetWorldMapCursorButtonVisible, p1: true);
	}

	public void LocateAndSelectMonster(int monsterId)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		Nullable redNameMonsterConfig = RedNameMonsterConfig.Instance.GetRedNameMonsterConfig(monsterId);
		if (!redNameMonsterConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)358, (ELogAuthor)107, "[LocateAndSelectMonster] : 定位失败：找不到红名配置", new ReadOnlySpan<(string, object)>(("monsterId", (object)monsterId)));
			return;
		}
		MapView?.ResetFocusInteract();
		ExtraUiPanelComponent.ClearClickItem();
		ExtraUiPanelComponent.WorldMapUiComponent?.MoveComponent.KillTweening();
		NavigateMark navigateMark = new NavigateMark();
		RedNameMonster value = redNameMonsterConfig.Value;
		navigateMark.MarkId = value.MarkId;
		navigateMark.MarkType = EMarkType.RedNameMonster;
		navigateMark.Focal = true;
		NavigateMark p = navigateMark;
		EventSystem.Instance.Emit(EEventName.WorldMapNavigate, p);
	}

	private void SyncNpcSelection(int selectedMonsterId)
	{
		if (NpcAreaLayout == null)
		{
			return;
		}
		foreach (RedNameMonsterNpcAreaItem layoutItem in NpcAreaLayout.GetLayoutItemList())
		{
			layoutItem.SyncSelection(selectedMonsterId);
		}
	}

	private void ShowSelectedMonsterDetail(int monsterId)
	{
		SetHallEntranceVisible(visible: false);
		SetItemCaptionVisible(visible: false);
		DetailPanel?.ShowPanel(monsterId);
	}

	private void PlayMapViewSeq(string seqKey)
	{
		MapViewSeqPlayer?.PlaySequencePurely(seqKey);
	}

	[AsyncStateMachine(typeof(_003CPlayMapViewSeqAsync_003Ed__61))]
	private UniTask PlayMapViewSeqAsync(string seqKey)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayMapViewSeqAsync_003Ed__61 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.seqKey = seqKey;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayMapViewSeqAsync_003Ed__61>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCloseMapViewAsync_003Ed__62))]
	private UniTask CloseMapViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseMapViewAsync_003Ed__62 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseMapViewAsync_003Ed__62>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ExpandDefaultNpcAreaIfNeeded()
	{
		if (NpcAreaLayout != null && CurrentExpandedNpcAreaId == 0)
		{
			int monsterId = ((CurrentSelectedMonsterId != 0) ? CurrentSelectedMonsterId : RedNameMonsterUtil.GetRecommendedMonsterId());
			ExpandNpcAreaByMonsterId(monsterId);
		}
	}

	private void ExpandNpcAreaByMonsterId(int monsterId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (monsterId != 0)
		{
			Nullable redNameMonsterConfig = RedNameMonsterConfig.Instance.GetRedNameMonsterConfig(monsterId);
			if (redNameMonsterConfig.HasValue)
			{
				RedNameMonster value = redNameMonsterConfig.Value;
				ExpandNpcArea(value.AreaId);
			}
		}
	}

	private void ExpandNpcArea(int areaId)
	{
		if (NpcAreaLayout == null)
		{
			return;
		}
		CurrentExpandedNpcAreaId = areaId;
		foreach (RedNameMonsterNpcAreaItem layoutItem in NpcAreaLayout.GetLayoutItemList())
		{
			layoutItem.SetExpanded(layoutItem.GetAreaId() == areaId);
		}
	}

	private UDataTable? GetDtFogToArea()
	{
		return DtFogToArea ?? (DtFogToArea = ResourceSystem.Instance.Load<UDataTable>("/Game/Aki/Data/PathLine/FogLine/DT_FogToArea.DT_FogToArea", "Ui.MapUi"));
	}

	private void ApplyFogLight()
	{
		MapTileMgr mapTileMgr = ExtraUiPanelComponent.WorldMapUiComponent?.Map?.MapTileMgr;
		if (mapTileMgr != null)
		{
			HashSet<int> playerUnlockedFogIds = GetPlayerUnlockedFogIds();
			HashSet<int> activityAreaFogIds = GetActivityAreaFogIds();
			HashSet<int> hashSet = new HashSet<int>();
			hashSet.UnionWith(playerUnlockedFogIds);
			hashSet.UnionWith(activityAreaFogIds);
			if (hashSet.Count == 0)
			{
				Log.Instance.Error((ELogModule)358, (ELogAuthor)107, "[RedNameMonsterMapPanel] 活动地图迷雾点亮失败：目标迷雾集合为空，保持原迷雾状态", default(ReadOnlySpan<(string, object)>));
				return;
			}
			mapTileMgr.OpenFogSet = hashSet;
			mapTileMgr.UpdateOpenArea();
		}
	}

	private HashSet<int> GetPlayerUnlockedFogIds()
	{
		HashSet<int> hashSet = new HashSet<int>();
		Dictionary<int, bool> allUnlockedFogs = MapModel.Instance.GetAllUnlockedFogs();
		if (allUnlockedFogs == null)
		{
			return hashSet;
		}
		foreach (var (item, _) in allUnlockedFogs)
		{
			hashSet.Add(item);
		}
		return hashSet;
	}

	private HashSet<int> GetActivityAreaFogIds()
	{
		HashSet<int> result = new HashSet<int>();
		BaseMap baseMap = ExtraUiPanelComponent.WorldMapUiComponent?.Map;
		if (baseMap == null || GetDtFogToArea() == null)
		{
			return result;
		}
		int num = 0;
		int num2 = 0;
		int[] extraMarkIds = GetExtraMarkIds();
		foreach (int markId in extraMarkIds)
		{
			num++;
			if (TryGetMarkTilePosition(markId, out var tileX, out var tileY) && CollectBlockFogIds(baseMap.MapId, tileX, tileY, result))
			{
				num2++;
			}
		}
		if (num2 == 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("mapId", baseMap.MapId);
			buffer[1] = ("markCount", num);
			instance.Warn((ELogModule)358, (ELogAuthor)107, "[RedNameMonsterMapPanel] 红名区域迷雾解析失败：没有标记匹配到迷雾地块", (ReadOnlySpan<(string, object)>)buffer);
		}
		return result;
	}

	private bool TryGetMarkTilePosition(int markId, out int tileX, out int tileY)
	{
		tileX = 0;
		tileY = 0;
		MarkItem markItem = ExtraUiPanelComponent.WorldMapUiComponent?.Map?.GetMarkItem(EMarkType.RedNameMonster, markId);
		if (markItem == null)
		{
			return false;
		}
		ITilePosition tilePositionByUiPosition = MapUtil.GetTilePositionByUiPosition(markItem.UiPosition);
		tileX = tilePositionByUiPosition.X;
		tileY = tilePositionByUiPosition.Y;
		return true;
	}

	private bool CollectBlockFogIds(int mapId, int tileX, int tileY, HashSet<int> result)
	{
		UDataTable dtFogToArea = GetDtFogToArea();
		if (dtFogToArea == null)
		{
			return false;
		}
		S_FogToAreaIDs dataTableRow = DataTableUtil.GetDataTableRow<S_FogToAreaIDs>(dtFogToArea, $"{mapId}_{tileX}_{tileY}");
		if ((UnrealScriptStructProxy)(object)dataTableRow == (UnrealScriptStructProxy)null)
		{
			return false;
		}
		TArray<int> areaFogIDs = dataTableRow.AreaFogIDs;
		for (int i = 0; i < areaFogIDs.Num(); i++)
		{
			result.Add(areaFogIDs.Get(i));
		}
		return true;
	}

	private void OnMapOpenFogFullUpdate(IReadOnlyDictionary<int, bool> _)
	{
		ApplyFogLight();
	}

	private void OnMapInputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		MapView?.SetMapCursorSelected(selected: true);
	}

	private void OnDetailPanelHide()
	{
		CancelSelectedMonster();
	}

	private void OnCycleStateChange(int[] _)
	{
		RefreshCdTimer();
	}

	private void OnCdRefreshTimer(float _)
	{
		RefreshCdItems();
	}

	private void OnZoomIn()
	{
		AudioSystem.Instance.PostEvent("play_ui_com_slider_tick");
		EventSystem.Instance.Emit(EEventName.WorldMapZoomBtnInput, 0.1f, EMapScaleSetType.ZoomButton);
	}

	private void OnZoomOut()
	{
		AudioSystem.Instance.PostEvent("play_ui_com_slider_tick");
		EventSystem.Instance.Emit(EEventName.WorldMapZoomBtnInput, -0.1f, EMapScaleSetType.ZoomButton);
	}

	private ILayoutItem<RedNameMonsterNpcAreaItem> OnCreateAreaItem(object rawData, UUIItem uiItem, int index)
	{
		int areaId = (int)rawData;
		RedNameMonsterNpcAreaItem redNameMonsterNpcAreaItem = new RedNameMonsterNpcAreaItem(uiItem);
		redNameMonsterNpcAreaItem.DataInit(areaId, LocateAndSelectMonster, OnExpandNpcArea);
		return new LayoutItem<RedNameMonsterNpcAreaItem>
		{
			Key = index,
			Value = redNameMonsterNpcAreaItem
		};
	}

	private void OnClickClose()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(CloseMapViewAsync());
	}

	private void OnExpandNpcArea(int areaId, bool expand)
	{
		if (!expand)
		{
			if (CurrentExpandedNpcAreaId == areaId)
			{
				CurrentExpandedNpcAreaId = 0;
			}
		}
		else
		{
			ExpandNpcArea(areaId);
		}
	}

	private void OnToggleNpcArea(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		bool flag = (int)state == 1;
		if (flag)
		{
			ExpandDefaultNpcAreaIfNeeded();
		}
		string sequenceName = (flag ? "Show" : "Hide");
		NpcListSeqPlayer?.PlaySequencePurely(sequenceName);
	}

	private void OnClickDetailPanelGo(int monsterId)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		Nullable redNameMonsterConfig = RedNameMonsterConfig.Instance.GetRedNameMonsterConfig(monsterId);
		if (!redNameMonsterConfig.HasValue)
		{
			Log.Instance.Warn((ELogModule)358, (ELogAuthor)107, "[OnClickDetailPanelGo] : 找不到红名配置", new ReadOnlySpan<(string, object)>(("monsterId", (object)monsterId)));
			return;
		}
		RedNameMonster value = redNameMonsterConfig.Value;
		RedNameMonsterUtil.ReportBtnClick(ERedNameMonsterBtnType.FastTravel, value.MarkId);
		value = redNameMonsterConfig.Value;
		int teleporterId = value.TeleporterId;
		if (teleporterId <= 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("monsterId", monsterId);
			ref(string, object) reference = ref buffer[1];
			value = redNameMonsterConfig.Value;
			reference = ("markId", value.MarkId);
			instance.Warn((ELogModule)358, (ELogAuthor)107, "[OnClickDetailPanelGo] : 红名表未配置 TeleporterId", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			WorldMapController.Instance.TryTeleport(teleporterId);
		}
	}

	public override bool OnClickEmpty(Vector2D clickedPosition)
	{
		CancelSelectedMonster();
		return true;
	}

	public override bool OnPointerDrag(Vector2D delta)
	{
		CancelSelectedMonster();
		return true;
	}

	public override ClickMarkItemRet OnClickMarkItem(MarkItem markItem)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		ClickMarkItemRetData.IsExtraUiLogic = true;
		ClickMarkItemRetData.IsNeedSelected = true;
		Nullable monsterConfigByMarkId = RedNameMonsterConfig.Instance.GetMonsterConfigByMarkId(markItem.MarkId);
		if (!monsterConfigByMarkId.HasValue)
		{
			Log.Instance.Error((ELogModule)358, (ELogAuthor)107, "[OnClickMarkItem] : 找不到 MarkId 对应的红名配置", new ReadOnlySpan<(string, object)>(("markId", (object)markItem.MarkId)));
			return ClickMarkItemRetData;
		}
		SetSelectedMonster(monsterConfigByMarkId.Value);
		return ClickMarkItemRetData;
	}
}
