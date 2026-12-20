using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleChildViewPanel : BattleUiRenderablePanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CNewDynamicChildViewAsync_003Ed__32<T> : IAsyncStateMachine where T : notnull, BattleChildView, new()
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<T> _003C_003Et__builder;

		public AActor rootActor;

		public object param;

		private T _003CbattleChildView_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			T result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CbattleChildView_003E5__2 = new T();
					UniTask val = _003CbattleChildView_003E5__2.NewByRootActorAsync(rootActor, param);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewDynamicChildViewAsync_003Ed__32<T>>(ref val2, ref this);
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
				result = _003CbattleChildView_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CbattleChildView_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CbattleChildView_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CNewDynamicChildViewByResourceId_003Ed__30<T> : IAsyncStateMachine where T : notnull, BattleChildView, new()
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<T> _003C_003Et__builder;

		public UUIItem parentItem;

		public string resourceId;

		public bool bFromPool;

		public object param;

		private T _003CbattleChildView_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			T result;
			try
			{
				if (num != 0)
				{
					_003CbattleChildView_003E5__2 = new T();
				}
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = _003CbattleChildView_003E5__2.NewByResourceId(parentItem, resourceId, bFromPool, param);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewDynamicChildViewByResourceId_003Ed__30<T>>(ref val2, ref this);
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
				catch (Exception ex)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("资源名", resourceId);
					buffer[1] = ("错误", ex.Message);
					instance.ErrorWithStack((ELogModule)40, (ELogAuthor)17, "战斗界面子界面创建失败", ex, (ReadOnlySpan<(string, object)>)buffer);
				}
				result = _003CbattleChildView_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CbattleChildView_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CbattleChildView_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CNewStaticChildViewAsync_003Ed__28<T> : IAsyncStateMachine where T : notnull, BattleChildView, new()
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<T> _003C_003Et__builder;

		public AActor rootActor;

		public object param;

		public BattleChildViewPanel _003C_003E4__this;

		private T _003CbattleChildView_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleChildViewPanel battleChildViewPanel = _003C_003E4__this;
			T result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CbattleChildView_003E5__2 = new T();
					UniTask val = _003CbattleChildView_003E5__2.NewByRootActorAsync(rootActor, param);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewStaticChildViewAsync_003Ed__28<T>>(ref val2, ref this);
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
				battleChildViewPanel.StaticChildViewList.Add(_003CbattleChildView_003E5__2);
				result = _003CbattleChildView_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CbattleChildView_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CbattleChildView_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleChildViewPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleChildViewPanel battleChildViewPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (battleChildViewPanel.OpenParam != null)
					{
						battleChildViewPanel.ChildType = (EBattleUiChild)battleChildViewPanel.OpenParam;
					}
					battleChildViewPanel.ChildViewData = BattleUiModel.Instance.ChildViewData;
					battleChildViewPanel.InitializeTemp();
					UniTask val = battleChildViewPanel.InitializeAsync();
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
				if (!battleChildViewPanel.IsDestroyOrDestroying)
				{
					battleChildViewPanel.Visible = battleChildViewPanel.ChildViewData.GetChildVisible(battleChildViewPanel.ChildType);
					battleChildViewPanel.ChildViewData.AddCallback(battleChildViewPanel.ChildType, battleChildViewPanel.OnBattleUiChildVisibleChanged);
					battleChildViewPanel.AddEvents();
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
	private struct _003CResetAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleChildViewPanel _003C_003E4__this;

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
			BattleChildViewPanel battleChildViewPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007d;
				}
				battleChildViewPanel.Reset();
				if (battleChildViewPanel.ResetStaticChildViewTask.HasValue)
				{
					UniTask value = battleChildViewPanel.ResetStaticChildViewTask.Value;
					val = value.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CResetAsync_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_007d;
				}
				goto end_IL_000e;
				IL_007d:
				val.GetResult();
				battleChildViewPanel.ResetStaticChildViewTask = null;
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

	private readonly List<BattleChildView> StaticChildViewList = new List<BattleChildView>();

	private Nullable ResetStaticChildViewTask;

	private readonly List<ITagTask> TagSignificantChangedTaskList = new List<ITagTask>();

	protected BattleUiChildViewData? ChildViewData;

	protected EBattleUiChild ChildType;

	protected bool Visible;

	protected bool IsEnable;

	protected bool IsShowOnce;

	public virtual UniTask InitializeAsync()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public virtual void InitializeTemp()
	{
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

	public void ShowBattleChildViewPanel()
	{
		if (CheckBattleChildViewPanelShowCondition())
		{
			IsEnable = true;
			SetVisibleInner(EBattleUiVisibleReason.Default, bVisible: true);
			SetActive(Visible);
			if (Visible)
			{
				CheckFirstShow();
			}
		}
	}

	public void HideBattleChildViewPanel()
	{
		IsEnable = false;
		bool visible = Visible;
		SetVisibleInner(EBattleUiVisibleReason.Default, bVisible: false);
		SetActive(Visible);
		if (visible)
		{
			OnHideBattleChildViewPanel();
		}
	}

	[AsyncStateMachine(typeof(_003CResetAsync_003Ed__13))]
	public virtual UniTask ResetAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CResetAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CResetAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public virtual void Reset()
	{
		SetVisibleInner(EBattleUiVisibleReason.Default, bVisible: false);
		ResetAllStaticChildView();
		RemoveEvents();
		ClearAllTagSignificantChangedCallback();
		if (ChildViewData != null)
		{
			ChildViewData.RemoveCallback(ChildType, OnBattleUiChildVisibleChanged);
			ChildViewData = null;
		}
	}

	public override void SetActive(bool visibility)
	{
		if (Visible != visibility)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "战斗子界面不要直接调用SetActive, 请调用SetVisible", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			base.SetActive(visibility);
		}
	}

	public bool GetVisible()
	{
		return Visible;
	}

	protected void SetVisible(EBattleUiVisibleReason visibleReason, bool bVisible)
	{
		bool visible = Visible;
		SetVisibleInner(visibleReason, bVisible);
		CheckVisibleChange(visible);
	}

	private void OnBattleUiChildVisibleChanged()
	{
		bool visible = Visible;
		Visible = ChildViewData.GetChildVisible(ChildType);
		CheckVisibleChange(visible);
	}

	private void CheckVisibleChange(bool oldVisible)
	{
		if (!IsEnable)
		{
			return;
		}
		bool visible = GetVisible();
		if (oldVisible != visible)
		{
			SetActive(visible);
			if (visible)
			{
				CheckFirstShow();
			}
			else
			{
				OnHideBattleChildViewPanel();
			}
		}
	}

	private void SetVisibleInner(EBattleUiVisibleReason visibleReason, bool bVisible)
	{
		if (ChildType != EBattleUiChild.Common)
		{
			Visible = ChildViewData.SetChildVisible(visibleReason, ChildType, bVisible, dispatchEvent: false);
		}
	}

	private void CheckFirstShow()
	{
		if (IsShowOnce)
		{
			OnShowBattleChildViewPanel(isFirst: false);
			return;
		}
		IsShowOnce = true;
		OnShowBattleChildViewPanel(isFirst: true);
	}

	protected virtual void OnShowBattleChildViewPanel(bool isFirst)
	{
	}

	protected virtual void OnHideBattleChildViewPanel()
	{
	}

	public virtual void OnTickBattleChildViewPanel(float delta)
	{
	}

	public virtual void OnAfterTickBattleChildViewPanel(float delta)
	{
	}

	protected virtual void AddEvents()
	{
	}

	protected virtual void RemoveEvents()
	{
	}

	[AsyncStateMachine(typeof(_003CNewStaticChildViewAsync_003Ed__28<>))]
	protected unsafe UniTask<T?> NewStaticChildViewAsync<T>(AActor rootActor, object? param = null) where T : BattleChildView, new()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CNewStaticChildViewAsync_003Ed__28<T> obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<T>.Create();
		obj._003C_003E4__this = this;
		obj.rootActor = rootActor;
		obj.param = param;
		obj._003C_003E1__state = -1;
		((AsyncUniTaskMethodBuilder<_003CNewStaticChildViewAsync_003Ed__28<T>>*)(&obj._003C_003Et__builder))->Start<_003CNewStaticChildViewAsync_003Ed__28<T>>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ResetAllStaticChildView()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		List<UniTask> list = new List<UniTask>(StaticChildViewList.Count);
		foreach (BattleChildView staticChildView in StaticChildViewList)
		{
			if (staticChildView != null)
			{
				staticChildView.Destroy();
				if (!staticChildView.DeadPromise.IsFulfilled)
				{
					list.Add(staticChildView.DeadPromise.Promise);
				}
			}
		}
		StaticChildViewList.Clear();
		if (list.Count > 0)
		{
			ResetStaticChildViewTask = UniTask.WhenAll((IEnumerable<UniTask>)list);
		}
	}

	[AsyncStateMachine(typeof(_003CNewDynamicChildViewByResourceId_003Ed__30<>))]
	protected unsafe UniTask<T> NewDynamicChildViewByResourceId<T>(UUIItem parentItem, string resourceId, bool bFromPool = false, object? param = null) where T : BattleChildView, new()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		_003CNewDynamicChildViewByResourceId_003Ed__30<T> obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<T>.Create();
		obj.parentItem = parentItem;
		obj.resourceId = resourceId;
		obj.bFromPool = bFromPool;
		obj.param = param;
		obj._003C_003E1__state = -1;
		((AsyncUniTaskMethodBuilder<_003CNewDynamicChildViewByResourceId_003Ed__30<T>>*)(&obj._003C_003Et__builder))->Start<_003CNewDynamicChildViewByResourceId_003Ed__30<T>>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected T NewDynamicChildViewByResourceIdWithCallback<T>(UUIItem parentItem, string resourceId, bool bFromPool = false, Action<T>? onLoadCompleted = null, object? param = null) where T : BattleChildView, new()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		T battleChildView = new T();
		try
		{
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(battleChildView.NewByResourceId(parentItem, resourceId, bFromPool, param), (Action)(() =>
			{
				onLoadCompleted?.Invoke(battleChildView);
			})));
		}
		catch (Exception ex)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("资源名", resourceId);
			buffer[1] = ("错误", ex.Message);
			instance.ErrorWithStack((ELogModule)40, (ELogAuthor)17, "战斗界面子界面创建失败", ex, (ReadOnlySpan<(string, object)>)buffer);
		}
		return battleChildView;
	}

	[AsyncStateMachine(typeof(_003CNewDynamicChildViewAsync_003Ed__32<>))]
	protected unsafe UniTask<T?> NewDynamicChildViewAsync<T>(AActor rootActor, object? param = null) where T : BattleChildView, new()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CNewDynamicChildViewAsync_003Ed__32<T> obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<T>.Create();
		obj.rootActor = rootActor;
		obj.param = param;
		obj._003C_003E1__state = -1;
		((AsyncUniTaskMethodBuilder<_003CNewDynamicChildViewAsync_003Ed__32<T>>*)(&obj._003C_003Et__builder))->Start<_003CNewDynamicChildViewAsync_003Ed__32<T>>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected EOperationType GetOperationType()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		return Info.Instance.OperationType;
	}

	protected void ListenForTagSignificantChanged(EntityHandle handle, int gameplayTag, BaseTagComponent.TTagSwitchedCallback callback)
	{
		BaseTagComponent component = ((Entity)handle.Entity).GetComponent<BaseTagComponent>();
		if (component != null)
		{
			ITagTask item = component.ListenForTagAddOrRemove(gameplayTag, callback);
			TagSignificantChangedTaskList.Add(item);
		}
	}

	protected void ClearAllTagSignificantChangedCallback()
	{
		foreach (ITagTask tagSignificantChangedTask in TagSignificantChangedTaskList)
		{
			tagSignificantChangedTask.EndTask();
		}
		TagSignificantChangedTaskList.Clear();
	}

	protected bool ContainsTag(EntityHandle handle, int gameplayTag)
	{
		return ((Entity)handle.Entity).GetComponent<BaseTagComponent>()?.HasTag(gameplayTag) ?? false;
	}

	public new UUIItem? GetItem(int index)
	{
		return base.GetItem(index);
	}

	public virtual AActor? GetUiActorForGuide()
	{
		return null;
	}

	public virtual void OnSeamlessTravelFinish()
	{
	}

	public void RefreshPureMode(bool isOpen)
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetAlpha((float)((!isOpen) ? 1 : 0));
		}
	}

	public bool IsChildType(EBattleUiChild childType)
	{
		return ChildType == childType;
	}

	public bool CheckBattleChildViewPanelShowCondition()
	{
		return OnCheckBattleChildViewPanelShowCondition();
	}

	protected virtual bool OnCheckBattleChildViewPanelShowCondition()
	{
		return true;
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		Log.Instance.Warn((ELogModule)52, (ELogAuthor)75, "主界面子面板聚焦引导获取方法未实现", default(ReadOnlySpan<(string, object)>));
		return null;
	}
}
