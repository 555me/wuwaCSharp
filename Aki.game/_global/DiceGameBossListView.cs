using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public sealed class DiceGameBossListView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBossListView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBossListView diceGameBossListView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					diceGameBossListView.EnablePanelBackgroundRaycast();
					diceGameBossListView.Content = new DiceGameBossListPanel();
					UniTask val = diceGameBossListView.Content.OnlyCreateByPathAsync(UiResourceConfig.Instance.GetResourcePath("UiItem_DiceReceivePopup"), diceGameBossListView.GetItem(1));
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
				diceGameBossListView.AddChild(diceGameBossListView.Content);
				UUIHorizontalLayout? horizontalLayout = diceGameBossListView.GetHorizontalLayout(3);
				if (horizontalLayout != null)
				{
					UUIItem val3 = ((ULGUIBehaviour)horizontalLayout).RootUIComp.Get();
					if (val3 != null)
					{
						val3.SetUIActive(false);
					}
				}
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
	private struct _003CReloadAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBossListView _003C_003E4__this;

		public int generation;

		private Awaiter<DiceGameViewData?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBossListView diceGameBossListView = _003C_003E4__this;
			try
			{
				Awaiter<DiceGameViewData> val;
				if (num != 0)
				{
					val = DiceGameEntryController.RefreshNpcListAsync(diceGameBossListView.ActivityId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DiceGameViewData>, _003CReloadAsync_003Ed__14>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				DiceGameViewData result = val.GetResult();
				if (diceGameBossListView.Visible && !diceGameBossListView.IsDestroyOrDestroying && generation == diceGameBossListView.RequestGeneration)
				{
					diceGameBossListView.Refresh(result);
				}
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

	private DiceGameBossListPanel? Content;

	private int ActivityId;

	private int RequestGeneration;

	private bool Visible;

	public DiceGameBossListView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, (Action)(() =>
		{
			CloseMe();
		}));
		num++;
		span2[num] = (2, (Action)(() =>
		{
			CloseMe();
		}));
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

	private void EnablePanelBackgroundRaycast()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		UUIText? text = GetText(4);
		USceneComponent obj = ((text != null) ? ((USceneComponent)text).GetAttachParent() : null);
		Enumerator<UUIItem> enumerator = ((UUIItem)(((obj is UUIItem) ? obj : null) ?? throw new InvalidOperationException("DiceGameBossListView 缺少标题背景节点 PnlBg"))).GetAttachUIChildren().GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				UUIItem current = enumerator.Current;
				if (!(((current != null) ? current.GetDisplayName() : null) != "TexPopupB"))
				{
					current.SetRaycastTarget(true);
					return;
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		throw new InvalidOperationException("DiceGameBossListView 缺少弹窗背景 TexPopupB");
	}

	protected override void OnBeforeShow()
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		base.OnBeforeShow();
		Visible = true;
		ActivityId = ((OpenParam is int num) ? num : 0);
		DiceGameEntryController.CheckActivityId(ActivityId, "DiceGameBossListView");
		Refresh();
		UniTaskExtensions.Forget(ReloadAsync(++RequestGeneration));
	}

	protected override void OnAfterShow()
	{
		Refresh();
	}

	protected override void OnAfterHideImplementImplement()
	{
		Visible = false;
		RequestGeneration++;
	}

	protected override void OnAddEventListener()
	{
		DiceGameModel.Instance.ViewDataChanged += OnSnapshotChanged;
	}

	protected override void OnRemoveEventListener()
	{
		DiceGameModel.Instance.ViewDataChanged -= OnSnapshotChanged;
	}

	private void OnSnapshotChanged(int activityId)
	{
		if (Visible && !IsDestroyOrDestroying && activityId == ActivityId)
		{
			Refresh();
		}
	}

	[AsyncStateMachine(typeof(_003CReloadAsync_003Ed__14))]
	private UniTask ReloadAsync(int generation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CReloadAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.generation = generation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CReloadAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void Refresh(DiceGameViewData? supplied = null)
	{
		DiceGameViewData snapshot = supplied ?? DiceGameModel.Instance.GetViewData(ActivityId);
		List<DiceGameBossRowData> rows = DiceGameBossData.BuildRows(ActivityId, snapshot);
		LguiUtil.Instance.SetLocalTextNew(GetText(4), "PrefabTextItem_3010007692_Text");
		Content?.Refresh(rows);
	}

	protected override void OnBeforeDestroy()
	{
		Visible = false;
		RequestGeneration++;
	}
}
