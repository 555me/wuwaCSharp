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
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MapExploreDetailView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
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
	private struct _003CCreateExploreDetailLockItem_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapExploreDetailView _003C_003E4__this;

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
			MapExploreDetailView mapExploreDetailView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mapExploreDetailView.ExploreDetailLockItem = new ExploreDetailLockItem();
					UniTask val = mapExploreDetailView.ExploreDetailLockItem.CreateThenShowByActorAsync(((UActorComponent)mapExploreDetailView.GetItem(28)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateExploreDetailLockItem_003Ed__16>(ref val2, ref this);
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
				mapExploreDetailView.ExploreDetailLockItem.SetUiActive(visibility: false);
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
	private struct _003CCreateExploreTrackButton_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapExploreDetailView _003C_003E4__this;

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
			MapExploreDetailView mapExploreDetailView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = mapExploreDetailView.ExploreTrackButton.CreateByActorAsync(((UActorComponent)mapExploreDetailView.GetButton(18)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateExploreTrackButton_003Ed__17>(ref val2, ref this);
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
				mapExploreDetailView.ExploreTrackButton.SetFunction(mapExploreDetailView.OnExploreTrackBtn);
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
	private struct _003CCreatePlayProgressPanel_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapExploreDetailView _003C_003E4__this;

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
			MapExploreDetailView mapExploreDetailView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mapExploreDetailView.PlayProgressPanel = new MapExplorePlayProgressPanel();
					UniTask val = mapExploreDetailView.PlayProgressPanel.Init(mapExploreDetailView.GetItem(16));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreatePlayProgressPanel_003Ed__15>(ref val2, ref this);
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
	private struct _003CCreateStageRewardPanel_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapExploreDetailView _003C_003E4__this;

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
			MapExploreDetailView mapExploreDetailView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mapExploreDetailView.StageRewardPanel = new MapAreaRewardPanel();
					UniTask val = mapExploreDetailView.StageRewardPanel.CreateThenShowByActorAsync(((UActorComponent)mapExploreDetailView.GetItem(7)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateStageRewardPanel_003Ed__14>(ref val2, ref this);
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
				mapExploreDetailView.StageRewardPanel.InitCommonRewardPopup(mapExploreDetailView.RootItem);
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
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapExploreDetailView _003C_003E4__this;

		private MapExploreDetailViewParams _003Cparameters_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapExploreDetailView mapExploreDetailView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d7;
				}
				_003Cparameters_003E5__2 = mapExploreDetailView.OpenParam as MapExploreDetailViewParams;
				int areaId = _003Cparameters_003E5__2?.AreaId ?? 0;
				if (mapExploreDetailView.UpdateAreaDataByAreaId(areaId))
				{
					UniTask val2 = UniTask.WhenAll(new UniTask[4]
					{
						mapExploreDetailView.CreateStageRewardPanel(),
						mapExploreDetailView.CreatePlayProgressPanel(),
						mapExploreDetailView.CreateExploreDetailLockItem(),
						mapExploreDetailView.CreateExploreTrackButton()
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_00d7;
				}
				goto end_IL_000e;
				IL_00d7:
				val.GetResult();
				mapExploreDetailView.PopupCaption = new PopupCaptionItem(mapExploreDetailView.GetItem(0));
				mapExploreDetailView.PopupCaption.SetCloseCallBack(mapExploreDetailView.OnCloseBtn);
				MapExploreDetailViewParams mapExploreDetailViewParams = _003Cparameters_003E5__2;
				if (mapExploreDetailViewParams != null && mapExploreDetailViewParams.ExploreType.HasValue)
				{
					mapExploreDetailView.CurAreaItemData = mapExploreDetailView.CurAreaData.GetExploreAreaItemData(_003Cparameters_003E5__2.ExploreType.Value);
				}
				mapExploreDetailView.InitExploreScroll();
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

	private ExploreAreaData? CurAreaData;

	private List<ExploreAreaData> AreaDataList = new List<ExploreAreaData>();

	private int CurAreaDataIndex;

	private MapAreaRewardPanel? StageRewardPanel;

	protected LoopScrollView<MapExploreDetailItem, ExploreAreaItemData>? ExploreScroll;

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
		span2[num] = (1, new Action(OnAreaChangeLeftBtn));
		num++;
		span2[num] = (2, new Action(OnAreaChangeRightBtn));
		num++;
		span2[num] = (4, new Action(OnStoryBtn));
		num++;
		span2[num] = (6, new Action(OnAreaBtn));
		num++;
		span2[num] = (15, new Action(OnExploreToolTips));
		num++;
		span2[num] = (10, new Action(OnAreaTaskBtn));
		num++;
		span2[num] = (17, new Action(OnExploreProgressBarDetailBtn));
		BtnBindInfo = list2;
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

	[AsyncStateMachine(typeof(_003CCreateStageRewardPanel_003Ed__14))]
	private UniTask CreateStageRewardPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateStageRewardPanel_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateStageRewardPanel_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreatePlayProgressPanel_003Ed__15))]
	private UniTask CreatePlayProgressPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreatePlayProgressPanel_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreatePlayProgressPanel_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateExploreDetailLockItem_003Ed__16))]
	private UniTask CreateExploreDetailLockItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateExploreDetailLockItem_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateExploreDetailLockItem_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateExploreTrackButton_003Ed__17))]
	private UniTask CreateExploreTrackButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateExploreTrackButton_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateExploreTrackButton_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUIText? text = GetText(25);
		if (text != null)
		{
			text.SetText("0", true);
		}
	}

	private void GetRewardCallback()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		int[] rewardIds = NoLinq.WhereSelectToArray<DailyActivityDefine.IActivityGoalData, int>((IEnumerable<DailyActivityDefine.IActivityGoalData>)CurAreaData.GetStageRewardDataList(), (Func<DailyActivityDefine.IActivityGoalData, bool>)((DailyActivityDefine.IActivityGoalData reward) => reward.State == EDailyActiveState.FinishedAndNotTaken), (Func<DailyActivityDefine.IActivityGoalData, int>)((DailyActivityDefine.IActivityGoalData reward) => reward.Id));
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

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<IReadOnlyList<int>>(EEventName.OnReceiveAreaStageRewardResponse, EventReceiveAreaStageRewardResponse);
		EventSystem.Instance.Add(EEventName.OnAreaExploreProgressUpdate, (Delegate)new Action<int>(EventAreaExploreProgressUpdate));
		EventSystem.Instance.Add(EEventName.MapExploreDetailItemClick, (Delegate)new Action<ExploreAreaItemData>(EventMapExploreDetailItemClick));
		EventSystem.Instance.Add(EEventName.AreaPlayPointUpdate, (Delegate)new Action<int>(EventAreaPlayPointUpdate));
		EventSystem.Instance.Add(EEventName.AreaStoryProgressSave, (Action)EventAreaStoryProgressSave);
		EventSystem.Instance.Add(EEventName.OpenExploreAreaDetailViewFromMap, (Delegate)new _003C_003Ef__AnonymousDelegate6<int, EExploreType?>(EventOpenExploreAreaDetailViewFromMap));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnReceiveAreaStageRewardResponse, (Delegate)new Action<IReadOnlyList<int>>(EventReceiveAreaStageRewardResponse));
		EventSystem.Instance.Remove(EEventName.OnAreaExploreProgressUpdate, (Delegate)new Action<int>(EventAreaExploreProgressUpdate));
		EventSystem.Instance.Remove(EEventName.MapExploreDetailItemClick, (Delegate)new Action<ExploreAreaItemData>(EventMapExploreDetailItemClick));
		EventSystem.Instance.Remove(EEventName.AreaPlayPointUpdate, (Delegate)new Action<int>(EventAreaPlayPointUpdate));
		EventSystem.Instance.Remove(EEventName.AreaStoryProgressSave, (Action)EventAreaStoryProgressSave);
		EventSystem.Instance.Remove(EEventName.OpenExploreAreaDetailViewFromMap, (Delegate)new _003C_003Ef__AnonymousDelegate6<int, EExploreType?>(EventOpenExploreAreaDetailViewFromMap));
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

	protected void InitExploreScroll()
	{
		UUILoopScrollViewComponent loopScrollViewComponent = GetLoopScrollViewComponent(3);
		AActor owner = ((UActorComponent)GetItem(20)).GetOwner();
		ExploreScroll = new LoopScrollView<MapExploreDetailItem, ExploreAreaItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), InitHandExploreDetailItem);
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
		MapExploreDetailItem mapExploreDetailItem = ExploreScroll?.UnsafeGetGridProxy(selectAreaItemIndex);
		if (mapExploreDetailItem != null)
		{
			UiNavigationNewController.Instance.SetNavigationFocusForView(mapExploreDetailItem.GetBtnRootItem(), checkDirty: true);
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
		if (num == -1)
		{
			num = 0;
			CurAreaItemData = allExploreAreaItemData[num];
		}
		return num;
	}

	private MapExploreDetailItem InitHandExploreDetailItem()
	{
		return new MapExploreDetailItem();
	}

	private void OnAreaBtn()
	{
		UiManager.Instance.OpenView(EUiViewName.MapAreaShowView, new MapAreaShowViewParams
		{
			CountryId = CurAreaData.CountryId,
			AreaId = CurAreaData.AreaId,
			OnClickArea = OnMapAreaShowClickArea
		});
	}

	private void OnStoryBtn()
	{
		UiManager.Instance.OpenView(EUiViewName.MapExploreStoryView, new MapExploreStoryViewParams
		{
			AreaData = CurAreaData
		}, AddViewToChild);
	}

	private void OnExploreToolTips()
	{
		int? num = CurAreaItemData?.GetPhantomSkillHelpId();
		if (num.HasValue)
		{
			HelpController.Instance.OpenHelpById(num.Value);
		}
	}

	private void OnAreaTaskBtn()
	{
		if (CurAreaItemData != null)
		{
			UiManager.Instance.OpenView(EUiViewName.ExploreMissionView, CurAreaItemData.AreaId, AddViewToChild);
		}
	}

	private void OnExploreProgressBarDetailBtn()
	{
		UiManager.Instance.OpenView(EUiViewName.MapPlayPointDetailView, new MapPlayPointDetailViewParams
		{
			ExploreAreaItemData = CurAreaItemData
		}, AddViewToChild);
	}

	private void AddViewToChild(bool success, int viewId)
	{
		if (success)
		{
			UiModel.Instance.NormalStack.Peek()?.AddChildViewById(viewId);
		}
	}

	private void OnExploreTrackBtn(int index)
	{
		if (CurAreaItemData != null && !CurAreaItemData.IsUnlocked())
		{
			SkipTaskManager.RunByConfigId(CurAreaItemData.AccessPathId);
			return;
		}
		if (UiManager.Instance.IsViewShow(EUiViewName.WorldMapView))
		{
			CurAreaItemData?.TrackPoint();
		}
		else
		{
			ExploreProgressModel.Instance.SetTrackExploreAreaItemData(CurAreaItemData);
		}
		CloseMe();
	}

	private void OnCloseBtn()
	{
		CloseMe();
	}

	private void OnAreaChangeLeftBtn()
	{
		ChangeAreaDataByAddIndex(-1);
		PlaySequence("SwitchLeft");
	}

	private void OnAreaChangeRightBtn()
	{
		ChangeAreaDataByAddIndex(1);
		PlaySequence("SwitchRight");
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
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (CurAreaData == null)
		{
			return false;
		}
		UUIButtonComponent? button = GetButton(1);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(CurAreaDataIndex > 0);
		}
		UUIButtonComponent? button2 = GetButton(2);
		if (button2 != null)
		{
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(CurAreaDataIndex < AreaDataList.Count - 1);
		}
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

	private void UpdateAreaBase()
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		UUIText? text = GetText(5);
		if (text != null)
		{
			text.ShowTextNew(CurAreaData.GetNameId());
		}
		float num = CurAreaData.GetProgress();
		string text2 = $"{num}%";
		UUIText? text3 = GetText(8);
		if (text3 != null)
		{
			text3.SetText(text2, true);
		}
		UUIText text4 = GetText(25);
		if (text4 != null)
		{
			bool flag = num > 0f;
			Nullable val = ((UUIItem)text4).changeColor;
			((UUIItem)text4).SetChangeColor(flag, ref val);
		}
	}

	private void OnMapAreaShowClickArea(int areaId)
	{
		if (!IsDestroyOrDestroying)
		{
			UiManager.Instance.CloseView(EUiViewName.MapAreaShowView);
			ExploreAreaData? curAreaData = CurAreaData;
			if ((curAreaData == null || curAreaData.AreaId != areaId) && UpdateAreaDataByAreaId(areaId) && IsShow)
			{
				UpdateViewByAreaData();
			}
		}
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
		if (AreaDataList.Count <= 0)
		{
			AreaDataList = ExploreProgressModel.Instance.GetAllAreaDataListSortCountryState();
			foreach (ExploreAreaData areaData in AreaDataList)
			{
				areaData.ClearFlagUpdatePlayPointData();
			}
		}
		CurAreaDataIndex = AreaDataList.FindIndex((ExploreAreaData value) => value.AreaId == CurAreaData.AreaId);
		return true;
	}

	protected override void OnTick(float delta)
	{
		StageRewardPanel?.OnTickRefresh(delta);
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

	private void EventMapExploreDetailItemClick(ExploreAreaItemData areaItemData)
	{
		CurAreaItemData = areaItemData;
		UpdateExploreDetail();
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

	private void EventOpenExploreAreaDetailViewFromMap(int areaId, EExploreType? exploreType = null)
	{
		ExploreAreaData? curAreaData = CurAreaData;
		if (curAreaData != null && curAreaData.AreaId == areaId)
		{
			ForceChangeAreaItem(exploreType);
		}
		else
		{
			ForceChangeArea(areaId, exploreType);
		}
	}

	private void ForceChangeAreaItem(EExploreType? exploreType, bool isUpdate = true)
	{
		if (!exploreType.HasValue || exploreType.Value == CurAreaItemData?.ExploreType)
		{
			return;
		}
		ExploreAreaItemData exploreAreaItemData = CurAreaData.GetExploreAreaItemData(exploreType.Value);
		if (exploreAreaItemData != null)
		{
			CurAreaItemData = exploreAreaItemData;
			if (isUpdate)
			{
				ExploreScrollSelectIndex();
			}
		}
	}

	private void ForceChangeArea(int areaId, EExploreType? exploreType = null)
	{
		if (UpdateAreaDataByAreaId(areaId))
		{
			ForceChangeAreaItem(exploreType, isUpdate: false);
			UpdateViewByAreaData();
		}
	}

	private void UpdateExploreDetail()
	{
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		bool flag = CurAreaItemData?.IsUnlocked() ?? false;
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
		if (!string.IsNullOrEmpty(text4))
		{
			text3.ShowTextNew(text4);
		}
		((UUIItem)text3).SetUIActive(!string.IsNullOrEmpty(text4));
		bool uIActive = CurAreaItemData.ExploreType == EExploreType.AreaMission;
		((ULGUIBehaviour)GetButton(10)).RootUIComp.Get().SetUIActive(uIActive);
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
		bool flag = CurAreaItemData?.IsShowProgressBar ?? false;
		UUIItem? item = GetItem(19);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (flag)
		{
			PlayProgressPanel?.UpdateData(CurAreaItemData.GetPlayProgressDataIgnoreHiddenList());
			EventSystem.Instance.Emit(EEventName.OnUpdateExploreProgressBar);
		}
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

	private void UpdateChangeAreaRedDot()
	{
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
		bool uIActive = CurAreaData.HasNewStoryUnlocked();
		UUIItem? item = GetItem(27);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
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
}
