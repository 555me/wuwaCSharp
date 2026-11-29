using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.VillageInfr;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.Chronicle.View;

public class ChronicleExploreDetailView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private enum EChildType
	{
		ItemCaption,
		AreaChangeLeftBtn,
		AreaChangeRightBtn,
		ExploreScrollView,
		StoryBtn,
		AreaName,
		AreaBtn,
		StageReward,
		AreaPercent,
		AreaRedDot,
		AreaTaskBtn,
		ExploreItemBg,
		ExploreDesc,
		ExploreToolItem,
		ExploreToolDesc,
		ExploreToolTips,
		ExploreProgressBar,
		ExploreProgressBarDetailBtn,
		ExploreTrackBtn,
		ExploreProgressBarRoot,
		ExploreScrollItem,
		ExploreDetailRoot,
		ExploreDetailLockedRoot,
		ExploreDetailLockedDesc,
		ExploreDetailFinishedRoot,
		ExploreZero,
		StoryProgress,
		StoryRedDot,
		ExploreDetailLockRoot,
		ExploreDetailProgressImageRoot,
		PanelHighLightTips,
		TextHighLightTips
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateExploreDetailLockItem_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ChronicleExploreDetailView _003C_003E4__this;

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
			ChronicleExploreDetailView chronicleExploreDetailView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					chronicleExploreDetailView.ExploreDetailLockItem = new ExploreDetailLockItem();
					UniTask val = chronicleExploreDetailView.ExploreDetailLockItem.CreateThenShowByActorAsync(((UActorComponent)chronicleExploreDetailView.GetItem(28)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateExploreDetailLockItem_003Ed__19>(ref val2, ref this);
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
				chronicleExploreDetailView.ExploreDetailLockItem.SetUiActive(visibility: false);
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
	private struct _003CCreateExploreTrackButton_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ChronicleExploreDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ChronicleExploreDetailView chronicleExploreDetailView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = chronicleExploreDetailView.ExploreTrackButton.CreateByActorAsync(((UActorComponent)chronicleExploreDetailView.GetButton(18)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateExploreTrackButton_003Ed__20>(ref val2, ref this);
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
				chronicleExploreDetailView.ExploreTrackButton.SetFunction(chronicleExploreDetailView.OnClickExploreTrackBtn);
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
	private struct _003CCreatePlayProgressPanel_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ChronicleExploreDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ChronicleExploreDetailView chronicleExploreDetailView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					chronicleExploreDetailView.PlayProgressPanel = new MapExplorePlayProgressPanel();
					UniTask val = chronicleExploreDetailView.PlayProgressPanel.Init(chronicleExploreDetailView.GetItem(16));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreatePlayProgressPanel_003Ed__18>(ref val2, ref this);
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
	private struct _003CCreateStageRewardPanel_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ChronicleExploreDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ChronicleExploreDetailView chronicleExploreDetailView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					chronicleExploreDetailView.StageRewardPanel = new MapAreaRewardPanel();
					UniTask val = chronicleExploreDetailView.StageRewardPanel.CreateThenShowByActorAsync(((UActorComponent)chronicleExploreDetailView.GetItem(7)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateStageRewardPanel_003Ed__17>(ref val2, ref this);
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
				chronicleExploreDetailView.StageRewardPanel.InitCommonRewardPopup(chronicleExploreDetailView.RootItem);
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
	private struct _003COnBeforeStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ChronicleExploreDetailView _003C_003E4__this;

		private ChronicleExploreDetailViewParams _003Cparameters_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ChronicleExploreDetailView chronicleExploreDetailView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ef;
				}
				_003Cparameters_003E5__2 = chronicleExploreDetailView.OpenParam as ChronicleExploreDetailViewParams;
				chronicleExploreDetailView.ZoneId = _003Cparameters_003E5__2?.ZoneId ?? 0;
				int areaId = _003Cparameters_003E5__2?.AreaId ?? 0;
				if (chronicleExploreDetailView.UpdateAreaDataByAreaId(areaId))
				{
					UniTask val2 = UniTask.WhenAll(new UniTask[4]
					{
						chronicleExploreDetailView.CreateStageRewardPanel(),
						chronicleExploreDetailView.CreatePlayProgressPanel(),
						chronicleExploreDetailView.CreateExploreDetailLockItem(),
						chronicleExploreDetailView.CreateExploreTrackButton()
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val, ref this);
						return;
					}
					goto IL_00ef;
				}
				goto end_IL_000e;
				IL_00ef:
				val.GetResult();
				chronicleExploreDetailView.PopupCaption = new PopupCaptionItem(chronicleExploreDetailView.GetItem(0));
				chronicleExploreDetailView.PopupCaption.SetCloseCallBack(chronicleExploreDetailView.OnClickCloseBtn);
				ChronicleExploreDetailViewParams chronicleExploreDetailViewParams = _003Cparameters_003E5__2;
				if (chronicleExploreDetailViewParams != null && chronicleExploreDetailViewParams.ExploreType.HasValue)
				{
					chronicleExploreDetailView.CurAreaItemData = chronicleExploreDetailView.CurAreaData.GetExploreAreaItemData(_003Cparameters_003E5__2.ExploreType.Value);
				}
				chronicleExploreDetailView.InitExploreScroll();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cparameters_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cparameters_003E5__2 = null;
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
	private struct _003CTrackExploreOnMapAsync_003Ed__58 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ChronicleExploreDetailView _003C_003E4__this;

		public ExploreAreaItemData data;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ChronicleExploreDetailView chronicleExploreDetailView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00f7;
					}
					val = chronicleExploreDetailView.CloseMeAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTrackExploreOnMapAsync_003Ed__58>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				bool flag;
				if (val.GetResult())
				{
					flag = UiManager.Instance.GetViewByName(EUiViewName.ChronicleExploreView) != null;
					if (flag)
					{
						val = UiManager.Instance.CloseViewAsync(EUiViewName.ChronicleExploreView).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTrackExploreOnMapAsync_003Ed__58>(ref val, ref this);
							return;
						}
						goto IL_00f7;
					}
					goto IL_0103;
				}
				goto end_IL_000e;
				IL_00f7:
				flag = !val.GetResult();
				goto IL_0103;
				IL_0103:
				if (!flag)
				{
					if (UiManager.Instance.IsViewShow(EUiViewName.WorldMapView))
					{
						data.TrackPoint();
					}
					else
					{
						WorldMapViewOpenParams worldMapViewOpenParams = new WorldMapViewOpenParams
						{
							FocusExplorePlayPoint = new int[2]
							{
								data.AreaId,
								(int)data.ExploreType
							}
						};
						WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, worldMapViewOpenParams);
					}
				}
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

	private ExploreAreaData? CurAreaData;

	private List<ExploreAreaData> AreaDataList = new List<ExploreAreaData>();

	private int CurAreaDataIndex;

	private int ZoneId;

	private MapAreaRewardPanel? StageRewardPanel;

	protected LoopScrollView<ChronicleExploreDetailItem, ExploreAreaItemData>? ExploreScroll;

	private PopupCaptionItem? PopupCaption;

	private ExploreAreaItemData? CurAreaItemData;

	private MapExplorePlayProgressPanel? PlayProgressPanel;

	private ExploreDetailLockItem? ExploreDetailLockItem;

	private readonly ButtonItem ExploreTrackButton = new ButtonItem();

	public bool? IsShowProgressBar => CurAreaItemData?.IsShowProgressBar;

	protected override void OnRegisterComponent()
	{
		int num = 32;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (11, typeof(UUITexture));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (18, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		num2++;
		span[num2] = (23, typeof(UUIText));
		num2++;
		span[num2] = (24, typeof(UUIItem));
		num2++;
		span[num2] = (25, typeof(UUIText));
		num2++;
		span[num2] = (26, typeof(UUISprite));
		num2++;
		span[num2] = (27, typeof(UUIItem));
		num2++;
		span[num2] = (28, typeof(UUIItem));
		num2++;
		span[num2] = (29, typeof(UUIItem));
		num2++;
		span[num2] = (30, typeof(UUIItem));
		num2++;
		span[num2] = (31, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 7;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickAreaChangeLeftBtn));
		num++;
		span2[num] = (2, new Action(OnClickAreaChangeRightBtn));
		num++;
		span2[num] = (4, new Action(OnClickStoryBtn));
		num++;
		span2[num] = (6, new Action(OnClickAreaBtn));
		num++;
		span2[num] = (15, new Action(OnClickExploreToolTips));
		num++;
		span2[num] = (10, new Action(OnClickAreaTaskBtn));
		num++;
		span2[num] = (17, new Action(OnClickExploreProgressBarDetailBtn));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__16))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateStageRewardPanel_003Ed__17))]
	private UniTask CreateStageRewardPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateStageRewardPanel_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateStageRewardPanel_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreatePlayProgressPanel_003Ed__18))]
	private UniTask CreatePlayProgressPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreatePlayProgressPanel_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreatePlayProgressPanel_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateExploreDetailLockItem_003Ed__19))]
	private UniTask CreateExploreDetailLockItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateExploreDetailLockItem_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateExploreDetailLockItem_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateExploreTrackButton_003Ed__20))]
	private UniTask CreateExploreTrackButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateExploreTrackButton_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateExploreTrackButton_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		SetBackgroundAlpha();
		UUIText? text = GetText(25);
		if (text != null)
		{
			text.SetText("0", true);
		}
	}

	private void SetBackgroundAlpha()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		Enumerator<UUIItem> enumerator = RootItem.GetAttachUIChildren().GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				UUIItem current = enumerator.Current;
				if (current.GetDisplayName() != "UiItem_LayerBg_Prefab")
				{
					continue;
				}
				Enumerator<UUIItem> enumerator2 = current.GetAttachUIChildren().GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						UUIItem current2 = enumerator2.Current;
						UUISprite val = (UUISprite)(object)((current2 is UUISprite) ? current2 : null);
						if (val != null && current2.GetDisplayName() == "SprBg")
						{
							((UUIItem)val).SetAlpha(0.7f);
							return;
						}
					}
				}
				finally
				{
					((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<IReadOnlyList<int>>(EEventName.OnReceiveAreaStageRewardResponse, EventReceiveAreaStageRewardResponse);
		EventSystem.Instance.Add(EEventName.OnAreaExploreProgressUpdate, (Delegate)new Action<int>(EventAreaExploreProgressUpdate));
		EventSystem.Instance.Add(EEventName.AreaPlayPointUpdate, (Delegate)new Action<int>(EventAreaPlayPointUpdate));
		EventSystem.Instance.Add(EEventName.AreaStoryProgressSave, (Action)EventAreaStoryProgressSave);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnReceiveAreaStageRewardResponse, (Delegate)new Action<IReadOnlyList<int>>(EventReceiveAreaStageRewardResponse));
		EventSystem.Instance.Remove(EEventName.OnAreaExploreProgressUpdate, (Delegate)new Action<int>(EventAreaExploreProgressUpdate));
		EventSystem.Instance.Remove(EEventName.AreaPlayPointUpdate, (Delegate)new Action<int>(EventAreaPlayPointUpdate));
		EventSystem.Instance.Remove(EEventName.AreaStoryProgressSave, (Action)EventAreaStoryProgressSave);
	}

	protected override void OnBeforeShow()
	{
		if (!UpdateViewByAreaData())
		{
			CloseMe();
		}
	}

	protected override void OnBeforeDestroy()
	{
		StageRewardPanel = null;
		PopupCaption = null;
	}

	protected override void OnTick(float delta)
	{
		StageRewardPanel?.OnTickRefresh(delta);
	}

	private bool UpdateAreaDataByAreaId(int areaId)
	{
		ExploreAreaData exploreAreaData = ExploreProgressModel.Instance.GetExploreAreaData(areaId);
		if (exploreAreaData == null)
		{
			ScrollingTipsController.Instance.ShowTipsByText($"Area Id Cannot Be Found: {areaId}");
			return false;
		}
		CurAreaData = exploreAreaData;
		RefreshAreaDataListByState();
		CurAreaDataIndex = AreaDataList.FindIndex((ExploreAreaData value) => value.AreaId == CurAreaData.AreaId);
		return true;
	}

	private void RefreshAreaDataListByState()
	{
		AreaDataList = new List<ExploreAreaData>();
		if (CurAreaData == null)
		{
			return;
		}
		ExploreStateData exploreStateData = ExploreProgressModel.Instance.GetExploreCountryData(CurAreaData.CountryId)?.GetStateDataByStateId(CurAreaData.StateId);
		if (exploreStateData == null)
		{
			return;
		}
		AreaDataList = NoLinq.ToList<ExploreAreaData>((IEnumerable<ExploreAreaData>)exploreStateData.ExploreAreaDataList);
		foreach (ExploreAreaData areaData in AreaDataList)
		{
			areaData.ClearFlagUpdatePlayPointData();
		}
	}

	private void ChangeAreaDataByAddIndex(int add)
	{
		int count = AreaDataList.Count;
		int num = CurAreaDataIndex + add;
		num = MathUtils.Instance.Clamp(num, 0, count - 1);
		if (num != CurAreaDataIndex)
		{
			CurAreaDataIndex = num;
			CurAreaData = AreaDataList[num];
			UpdateViewByAreaData();
		}
	}

	private bool UpdateViewByAreaData()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (CurAreaData == null)
		{
			return false;
		}
		UpdateAreaChangeBtn();
		CurAreaData.CheckUpdatePlayPointData();
		UpdateAreaBase();
		UpdateStageRewardByArea();
		UpdateExploreScrollList();
		float num = CurAreaData.GetProgress();
		UUISprite? sprite = GetSprite(26);
		if (sprite != null)
		{
			sprite.SetFillAmount(num / 100f);
		}
		UpdateChangeAreaRedDot();
		UpdateStoryRedDot();
		UpdateHighLightTips();
		return true;
	}

	private void UpdateAreaChangeBtn()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(1);
		UUIButtonComponent button2 = GetButton(2);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(true);
			}
		}
		if (button2 != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(true);
			}
		}
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(CurAreaDataIndex > 0);
		}
		if (button2 != null)
		{
			((UUISelectableComponent)button2).SetSelfInteractive(CurAreaDataIndex >= 0 && CurAreaDataIndex < AreaDataList.Count - 1);
		}
	}

	private void UpdateAreaBase()
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (CurAreaData != null)
		{
			UUIText? text = GetText(5);
			if (text != null)
			{
				text.ShowTextNew(CurAreaData.GetNameId());
			}
			float num = CurAreaData.GetProgress();
			UUIText? text2 = GetText(8);
			if (text2 != null)
			{
				text2.SetText($"{num}%", true);
			}
			UUIText text3 = GetText(25);
			if (text3 != null)
			{
				bool flag = num > 0f;
				Nullable val = ((UUIItem)text3).changeColor;
				((UUIItem)text3).SetChangeColor(flag, ref val);
			}
		}
	}

	private void UpdateChangeAreaRedDot()
	{
		if (CurAreaData == null)
		{
			return;
		}
		foreach (ExploreAreaData areaData in AreaDataList)
		{
			if (areaData.AreaId != CurAreaData.AreaId && areaData.HasCanTakeStageReward())
			{
				UUIItem? item = GetItem(9);
				if (item != null)
				{
					item.SetUIActive(true);
				}
				return;
			}
		}
		UUIItem? item2 = GetItem(9);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	private void UpdateStoryRedDot()
	{
		if (CurAreaData != null)
		{
			bool uIActive = CurAreaData.HasNewStoryUnlocked();
			UUIItem? item = GetItem(27);
			if (item != null)
			{
				item.SetUIActive(uIActive);
			}
		}
	}

	protected void InitExploreScroll()
	{
		UUILoopScrollViewComponent loopScrollViewComponent = GetLoopScrollViewComponent(3);
		AActor owner = ((UActorComponent)GetItem(20)).GetOwner();
		ExploreScroll = new LoopScrollView<ChronicleExploreDetailItem, ExploreAreaItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CreateExploreDetailItem);
	}

	private void UpdateExploreScrollList()
	{
		ExploreScroll?.RefreshByData(CurAreaData.GetAllExploreAreaItemData(), keepContentPosition: false, ExploreScrollSelectIndex, playGridAnim: true);
	}

	private void ExploreScrollSelectIndex()
	{
		int selectAreaItemIndex = GetSelectAreaItemIndex();
		ExploreScroll?.ScrollToGridIndex(selectAreaItemIndex);
		ExploreScroll?.DeselectCurrentGridProxy();
		ExploreScroll?.SelectGridProxy(selectAreaItemIndex);
		UpdateExploreDetail();
		ChronicleExploreDetailItem chronicleExploreDetailItem = ExploreScroll?.UnsafeGetGridProxy(selectAreaItemIndex);
		if (chronicleExploreDetailItem != null)
		{
			UiNavigationNewController.Instance.SetNavigationFocusForView(chronicleExploreDetailItem.GetBtnRootItem(), checkDirty: true);
		}
	}

	private int GetSelectAreaItemIndex()
	{
		List<ExploreAreaItemData> allExploreAreaItemData = CurAreaData.GetAllExploreAreaItemData();
		int num = 0;
		if (CurAreaItemData != null)
		{
			num = allExploreAreaItemData.FindIndex((ExploreAreaItemData data) => data.ExploreType == CurAreaItemData.ExploreType);
		}
		if (num < 0)
		{
			num = 0;
		}
		if (num < allExploreAreaItemData.Count)
		{
			CurAreaItemData = allExploreAreaItemData[num];
		}
		return num;
	}

	private ChronicleExploreDetailItem CreateExploreDetailItem()
	{
		return new ChronicleExploreDetailItem
		{
			OnDetailItemClicked = OnClickExploreDetailItem
		};
	}

	private void OnClickExploreDetailItem(int gridIndex, ExploreAreaItemData areaItemData)
	{
		if (CurAreaItemData != areaItemData)
		{
			CurAreaItemData = areaItemData;
			ExploreScroll?.SelectGridProxy(gridIndex);
			UpdateExploreDetail();
		}
	}

	private void UpdateExploreDetail()
	{
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		if (CurAreaItemData == null)
		{
			return;
		}
		bool flag = CurAreaItemData.IsUnlocked();
		UUIItem? item = GetItem(21);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(22);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
		if (!flag)
		{
			UpdateLockState();
			return;
		}
		UUIItem? item3 = GetItem(29);
		if (item3 != null)
		{
			item3.SetUIActive(true);
		}
		UUIText? text = GetText(12);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(true);
		}
		SetTextureByPath(CurAreaItemData.DescBg, GetTexture(11));
		UUIText? text2 = GetText(12);
		if (text2 != null)
		{
			text2.ShowTextNew(CurAreaItemData.DescId);
		}
		bool flag2 = CurAreaItemData.IsCompleted();
		bool flag3 = CurAreaItemData.HasPhantomSkill();
		UUIItem? item4 = GetItem(24);
		if (item4 != null)
		{
			item4.SetUIActive(flag2);
		}
		UUIItem? item5 = GetItem(13);
		if (item5 != null)
		{
			item5.SetUIActive(!flag2 & flag3);
		}
		bool flag4 = UpdateExploreDetailLockItem();
		UpdateExploreProgressBar();
		bool active = (CurAreaItemData.IsShowTrackBtn && !flag2) & flag4;
		ExploreTrackButton.SetActive(active);
		ExploreTrackButton.SetLocalTextNew("ExploreButton_1");
		UUIText text3 = GetText(14);
		string text4 = (CurAreaItemData.GetIsPhantomSkillUnlock() ? CurAreaItemData.GetUnlockTextId() : CurAreaItemData.GetLockTextId());
		if (!string.IsNullOrEmpty(text4) && text3 != null)
		{
			text3.ShowTextNew(text4);
		}
		if (text3 != null)
		{
			((UUIItem)text3).SetUIActive(!string.IsNullOrEmpty(text4));
		}
		bool uIActive = CurAreaItemData.ExploreType == EExploreType.AreaMission;
		UUIItem val = ((ULGUIBehaviour)GetButton(10)).RootUIComp.Get();
		if (val != null)
		{
			val.SetUIActive(uIActive);
		}
		UpdateHighLightTips();
	}

	private void UpdateLockState()
	{
		UUIItem? item = GetItem(22);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		ExploreAreaItemData? curAreaItemData = CurAreaItemData;
		if (curAreaItemData != null && curAreaItemData.AccessPathId > 0)
		{
			GetItem(21).SetUIActive(true);
			GetItem(19).SetUIActive(false);
			GetItem(29).SetUIActive(false);
			((UUIItem)GetText(12)).SetUIActive(false);
			GetItem(24).SetUIActive(false);
			GetItem(13).SetUIActive(false);
			ExploreDetailLockItem?.Reset();
			ExploreTrackButton.SetActive(visibility: true);
			ExploreTrackButton.SetLocalTextNew("ExploreButton_2");
		}
		string text = CurAreaItemData?.GetLockDetailId();
		if (!string.IsNullOrEmpty(text))
		{
			UUIText? text2 = GetText(23);
			if (text2 != null)
			{
				text2.ShowTextNew(text);
			}
		}
	}

	private void UpdateExploreProgressBar()
	{
		if (CurAreaItemData == null || !CurAreaItemData.IsShowProgressBar)
		{
			UUIItem? item = GetItem(19);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			return;
		}
		UUIItem? item2 = GetItem(19);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		PlayProgressPanel?.UpdateData(CurAreaItemData.GetPlayProgressDataIgnoreHiddenList());
		EventSystem.Instance.Emit(EEventName.OnUpdateExploreProgressBar);
	}

	private bool UpdateExploreDetailLockItem()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = CurAreaItemData?.GetNearTrackMapMark();
		bool result = true;
		ExploreDetailLockItem?.Reset();
		if (val.HasValue)
		{
			MapMark value = val.Value;
			if (value.GameplayLockJumpId != 0)
			{
				value = val.Value;
				if (!string.IsNullOrEmpty(value.GameplayLockText))
				{
					ExploreAreaItemData? curAreaItemData = CurAreaItemData;
					if (curAreaItemData != null)
					{
						value = val.Value;
						if (curAreaItemData.GetPlayIdIsUnlock(value.RelativeId))
						{
							ExploreDetailLockItem?.Reset();
							goto IL_00d1;
						}
					}
					ExploreDetailLockItem? exploreDetailLockItem = ExploreDetailLockItem;
					if (exploreDetailLockItem != null)
					{
						value = val.Value;
						exploreDetailLockItem.RefreshExternalByData(value.MarkId);
					}
					result = false;
					goto IL_00d1;
				}
			}
		}
		return result;
		IL_00d1:
		return result;
	}

	private void UpdateHighLightTips()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Invalid comparison between Unknown and I4
		GetItem(30).SetUIActive(false);
		if (CurAreaItemData == null || !ExploreTrackButton.IsShowOrShowing)
		{
			return;
		}
		Nullable exploreProgressConfigById = ExploreProgressConfig.Instance.GetExploreProgressConfigById(CurAreaItemData.ConfigId);
		if (!exploreProgressConfigById.HasValue)
		{
			return;
		}
		ExploreProgress value = exploreProgressConfigById.Value;
		if (value.TagType != 1)
		{
			return;
		}
		Nullable treeConfigByAreaId = VillageInfrConfig.Instance.GetTreeConfigByAreaId(CurAreaItemData.AreaId);
		if (treeConfigByAreaId.HasValue)
		{
			VillageInfrModel instance = VillageInfrModel.Instance;
			InfrV2TreeBuild value2 = treeConfigByAreaId.Value;
			IVillageInfrTreeData? treeData = instance.GetTreeData(value2.Id);
			if (treeData == null || (int)treeData.Status != 2)
			{
				GetItem(30).SetUIActive(true);
			}
		}
	}

	private void GetRewardCallback()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		int[] rewardIds = NoLinq.WhereSelectToArray<DailyActivityDefine.IActivityGoalData, int>((IEnumerable<DailyActivityDefine.IActivityGoalData>)CurAreaData.GetStageRewardDataList(), (Func<DailyActivityDefine.IActivityGoalData, bool>)((DailyActivityDefine.IActivityGoalData data) => data.State == EDailyActiveState.FinishedAndNotTaken), (Func<DailyActivityDefine.IActivityGoalData, int>)((DailyActivityDefine.IActivityGoalData data) => data.Id));
		ExploreProgressController.Instance.ReceiveAreaStageRewardAsyncRequest(rewardIds);
	}

	private void UpdateStageRewardByArea()
	{
		StageRewardPanel?.ChangeParamData(new MapAreaRewardParam
		{
			InitValue = CurAreaData.GetProgress(),
			MaxValue = CurAreaData.MaxExploreProgress,
			RewardDataList = CurAreaData.GetStageRewardDataList(),
			GetRewardCallback = GetRewardCallback
		});
	}

	private void OnClickCloseBtn()
	{
		CloseMe();
	}

	private void OnClickAreaBtn()
	{
		int zoneId = ZoneId;
		bool flag = UiManager.Instance.IsViewOpen(EUiViewName.ChronicleExploreView);
		CloseMe();
		if (!flag)
		{
			ChronicleController.Instance.OpenExploreView((zoneId > 0) ? new int?(zoneId) : ((int?)null));
		}
	}

	private void OnClickAreaChangeLeftBtn()
	{
		ChangeAreaDataByAddIndex(-1);
		PlaySequence("SwitchLeft");
	}

	private void OnClickAreaChangeRightBtn()
	{
		ChangeAreaDataByAddIndex(1);
		PlaySequence("SwitchRight");
	}

	private void OnClickStoryBtn()
	{
		UiManager.Instance.OpenView(EUiViewName.MapExploreStoryView, new MapExploreStoryViewParams
		{
			AreaData = CurAreaData
		}, AddViewToChild);
	}

	private void OnClickExploreToolTips()
	{
		int? num = CurAreaItemData?.GetPhantomSkillHelpId();
		if (num.HasValue)
		{
			HelpController.Instance.OpenHelpById(num.Value);
		}
	}

	private void OnClickAreaTaskBtn()
	{
		if (CurAreaItemData != null)
		{
			UiManager.Instance.OpenView(EUiViewName.ExploreMissionView, CurAreaItemData.AreaId, AddViewToChild);
		}
	}

	private void OnClickExploreProgressBarDetailBtn()
	{
		UiManager.Instance.OpenView(EUiViewName.MapPlayPointDetailView, new MapPlayPointDetailViewParams
		{
			ExploreAreaItemData = CurAreaItemData
		}, AddViewToChild);
	}

	private void OnClickExploreTrackBtn(int index)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		ExploreAreaItemData curAreaItemData = CurAreaItemData;
		if (curAreaItemData != null)
		{
			if (!curAreaItemData.IsUnlocked())
			{
				SkipTaskManager.RunByConfigId(curAreaItemData.AccessPathId);
			}
			else
			{
				UniTaskExtensions.Forget(TrackExploreOnMapAsync(curAreaItemData));
			}
		}
	}

	[AsyncStateMachine(typeof(_003CTrackExploreOnMapAsync_003Ed__58))]
	private UniTask TrackExploreOnMapAsync(ExploreAreaItemData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CTrackExploreOnMapAsync_003Ed__58 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTrackExploreOnMapAsync_003Ed__58>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void AddViewToChild(bool success, int viewId)
	{
		if (success)
		{
			UiModel.Instance.NormalStack.Peek()?.AddChildViewById(viewId);
		}
	}

	private void EventReceiveAreaStageRewardResponse(IReadOnlyList<int> rewardIds)
	{
		StageRewardPanel?.UpdateRewardIds(rewardIds);
	}

	private void EventAreaExploreProgressUpdate(int areaId)
	{
		ExploreAreaData? curAreaData = CurAreaData;
		if (curAreaData != null && curAreaData.AreaId == areaId)
		{
			StageRewardPanel?.RefreshProgressBarDynamic(CurAreaData.GetProgress());
		}
	}

	private void EventAreaPlayPointUpdate(int areaId)
	{
		ExploreAreaData? curAreaData = CurAreaData;
		if (curAreaData != null && curAreaData.AreaId == areaId)
		{
			UpdateExploreDetail();
		}
	}

	private void EventAreaStoryProgressSave()
	{
		UpdateStoryRedDot();
	}
}
