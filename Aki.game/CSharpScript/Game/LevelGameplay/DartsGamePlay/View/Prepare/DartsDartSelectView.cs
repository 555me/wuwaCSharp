using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.View.Prepare;

public class DartsDartSelectView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEquipPreviewDart_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsDartSelectView _003C_003E4__this;

		private Awaiter<DartsResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsDartSelectView dartsDartSelectView = _003C_003E4__this;
			try
			{
				Awaiter<DartsResult> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0087;
				}
				DartsDartDisplayData previewDart = dartsDartSelectView.GetPreviewDart();
				if (previewDart != null && previewDart.IsUnlocked)
				{
					val = DartsController.Instance.EquipPreparedDart(previewDart.DartItemId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsResult>, _003CEquipPreviewDart_003Ed__22>(ref val, ref this);
						return;
					}
					goto IL_0087;
				}
				goto end_IL_000e;
				IL_0087:
				if (val.GetResult().Success)
				{
					dartsDartSelectView.CloseMe();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsDartSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsDartSelectView dartsDartSelectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dartsDartSelectView.Caption = new PopupCaptionItem();
					dartsDartSelectView.Detail = new DartsDartDetailPanel
					{
						SelectCallback = dartsDartSelectView.OnSelect,
						AccessPathCallback = dartsDartSelectView.OnAccessPath
					};
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						dartsDartSelectView.Caption.CreateThenShowByActorAsync(((UActorComponent)dartsDartSelectView.GetItem(0)).GetOwner()),
						dartsDartSelectView.Detail.CreateThenShowByActorAsync(((UActorComponent)dartsDartSelectView.GetItem(5)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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
				UUILoopScrollViewComponent? loopScrollViewComponent = dartsDartSelectView.GetLoopScrollViewComponent(1);
				AActor owner = ((UActorComponent)dartsDartSelectView.GetItem(3)).GetOwner();
				dartsDartSelectView.DartList = new LoopScrollView<DartsDartItem, DartsDartDisplayData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), dartsDartSelectView.CreateDartItem);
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

	private const string SWITCH_SEQUENCE = "Switch";

	private PopupCaptionItem? Caption;

	private LoopScrollView<DartsDartItem, DartsDartDisplayData>? DartList;

	private DartsDartDetailPanel? Detail;

	private DartsPrepareSnapshot? Snapshot;

	private int? PreviewDartId;

	private bool HasInitializedList;

	public DartsDartSelectView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		Caption?.SetCloseCallBack(() =>
		{
			CloseMe();
		});
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<DartsPrepareSnapshot>(EEventName.DartsPrepareSnapshotChanged, OnSnapshotChanged);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<DartsPrepareSnapshot>(EEventName.DartsPrepareSnapshotChanged, OnSnapshotChanged);
	}

	protected override void OnBeforeShow()
	{
		PreviewDartId = null;
		HasInitializedList = false;
		DartsController.Instance.AcknowledgePreparedDartSelectionOpened();
		DartsPrepareSnapshot prepareSnapshot = DartsController.Instance.GetPrepareSnapshot();
		if (prepareSnapshot != null)
		{
			RefreshSnapshot(prepareSnapshot);
		}
	}

	private DartsDartItem CreateDartItem()
	{
		DartsDartItem dartsDartItem = new DartsDartItem();
		dartsDartItem.SetIsEquippedCallback(IsDartEquipped);
		dartsDartItem.SetSelectCallback(SelectPreview);
		return dartsDartItem;
	}

	private bool IsDartEquipped(int dartItemId)
	{
		DartsPrepareSnapshot? snapshot = Snapshot;
		if (snapshot == null)
		{
			return false;
		}
		return snapshot.SelectedDartId == dartItemId;
	}

	private void SelectPreview(int dartItemId)
	{
		int num = Snapshot?.Darts.FindIndex((DartsDartDisplayData dart) => dart.DartItemId == dartItemId) ?? (-1);
		if (num >= 0)
		{
			int? previewDartId = PreviewDartId;
			PreviewDartId = dartItemId;
			DartList?.SelectGridProxy(num);
			if (Snapshot.Darts[num].IsNew)
			{
				DartsController.Instance.AcknowledgePreparedDartNew(dartItemId);
			}
			RefreshPreview();
			if (previewDartId != dartItemId)
			{
				PlayOrReplaySequence("Switch");
			}
		}
	}

	private void RefreshSnapshot(DartsPrepareSnapshot snapshot)
	{
		Snapshot = snapshot;
		if (!snapshot.Darts.Exists((DartsDartDisplayData dart) => dart.DartItemId == PreviewDartId))
		{
			PreviewDartId = snapshot.SelectedDartId ?? ((snapshot.Darts.Count > 0) ? new int?(snapshot.Darts[0].DartItemId) : ((int?)null));
		}
		int firstNewIndex = (HasInitializedList ? (-1) : snapshot.Darts.FindIndex((DartsDartDisplayData dart) => dart.IsNew));
		HasInitializedList = true;
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(snapshot.Darts.Count > 0);
		}
		DartList?.RefreshByData(snapshot.Darts, keepContentPosition: false, () =>
		{
			int num = snapshot.Darts.FindIndex((DartsDartDisplayData dart) => dart.DartItemId == PreviewDartId);
			if (num >= 0)
			{
				DartList?.SelectGridProxy(num);
			}
			if (firstNewIndex >= 0)
			{
				DartList?.ScrollToGridIndex(firstNewIndex, playGridAnim: false);
			}
		});
		RefreshPreview();
	}

	private void RefreshPreview()
	{
		DartsDartDisplayData previewDart = GetPreviewDart();
		Detail?.Refresh(previewDart, previewDart != null && Snapshot?.SelectedDartId == previewDart.DartItemId);
	}

	private DartsDartDisplayData? GetPreviewDart()
	{
		return Snapshot?.Darts.Find((DartsDartDisplayData dart) => dart.DartItemId == PreviewDartId);
	}

	private void OnSnapshotChanged(DartsPrepareSnapshot snapshot)
	{
		RefreshSnapshot(snapshot);
	}

	private void OnSelect()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(EquipPreviewDart());
	}

	[AsyncStateMachine(typeof(_003CEquipPreviewDart_003Ed__22))]
	private UniTask EquipPreviewDart()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CEquipPreviewDart_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEquipPreviewDart_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnAccessPath()
	{
		int? num = GetPreviewDart()?.AccessPathId;
		if (num.HasValue && num.GetValueOrDefault() > 0)
		{
			SkipTaskManager.RunByConfigId(num.Value);
			DartsController.Instance.ClosePrepare();
		}
	}
}
