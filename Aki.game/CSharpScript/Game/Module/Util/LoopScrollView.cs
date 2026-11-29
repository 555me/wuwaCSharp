using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Util;

public class LoopScrollView<TProxy, TData> : IGridPreserver where TProxy : class, IGridProxy<TData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshByDataAsync_003Ed__58 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IReadOnlyList<TData> data;

		public LoopScrollView<TProxy, TData> _003C_003E4__this;

		public bool keepContentPosition;

		public bool playGridAnim;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LoopScrollView<TProxy, TData> loopScrollView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (data.Count == loopScrollView.Delegate.GetDataLength())
					{
						loopScrollView.UpdateData(data);
						goto IL_00c5;
					}
					loopScrollView.Delegate.ClearSelectInfo();
					loopScrollView.Delegate.SetData(data);
					UniTask val = loopScrollView.UpdateDataInternalAsync(data.Count, keepContentPosition);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshByDataAsync_003Ed__58>(ref val2, ref this);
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
				goto IL_00c5;
				IL_00c5:
				if (playGridAnim && loopScrollView.GridsController != null)
				{
					loopScrollView.GridsController.PlayGridAnim(loopScrollView.DisplayGridNum, isScrollViewItem: true);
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
	private struct _003CUpdateDataInternalAsync_003Ed__60 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LoopScrollView<TProxy, TData> _003C_003E4__this;

		public int gridNum;

		public bool keepContentPosition;

		private AUIBaseActor _003Cgrid_003E5__2;

		private Awaiter<TProxy[]> _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LoopScrollView<TProxy, TData> loopScrollView = _003C_003E4__this;
			try
			{
				Awaiter<TProxy[]> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0118;
				}
				if (loopScrollView.TargetScroll == null)
				{
					Log.Instance.Error((ELogModule)88, (ELogAuthor)44, "更新数据错误，UUILoopScrollViewComponent组件为空!", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					_003Cgrid_003E5__2 = loopScrollView.TemplateGridActor;
					if (_003Cgrid_003E5__2 != null)
					{
						loopScrollView.StartGridIndex = -1;
						loopScrollView.EndGridIndex = -1;
						loopScrollView.GridNum = gridNum;
						loopScrollView.IsInRefreshAsync = true;
						loopScrollView.TempGridCreatePromiseList.Clear();
						loopScrollView.TargetScroll.RefreshByData(_003Cgrid_003E5__2, gridNum, keepContentPosition);
						val = (Awaiter<TProxy[]>)((UniTask<TProxy[][]>)UniTask.WhenAll<TProxy>((IEnumerable<UniTask<TProxy>>)loopScrollView.TempGridCreatePromiseList)).GetAwaiter();
						if (!((Awaiter<TProxy[][]>*)(&val))->IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<TProxy[]>, _003CUpdateDataInternalAsync_003Ed__60>(ref val, ref this);
							return;
						}
						goto IL_0118;
					}
					Log.Instance.Error((ELogModule)88, (ELogAuthor)44, "更新数据错误，TemplateGrid为空!", default(ReadOnlySpan<(string, object)>));
				}
				goto end_IL_000e;
				IL_0118:
				((Awaiter<TProxy[][]>*)(&val))->GetResult();
				if (loopScrollView.TempGridCreatePromiseList.Count > 0)
				{
					loopScrollView.TempGridCreatePromiseList.Clear();
					loopScrollView.TargetScroll.RefreshByData(_003Cgrid_003E5__2, gridNum, keepContentPosition);
				}
				loopScrollView.IsInRefreshAsync = false;
				loopScrollView.DataInitedInternal = true;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cgrid_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cgrid_003E5__2 = null;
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

	public const bool IS_DEBUG = false;

	private readonly UUILoopScrollViewComponent? TargetScroll;

	private readonly ScrollViewDelegate<TProxy, TData>? Delegate;

	private readonly GridAppearAnimationBase? GridsController;

	private readonly List<UniTask<TProxy>> TempGridCreatePromiseList = new List<UniTask<TProxy>>();

	private int GridNum;

	private int PrivateStartGridIndex = -1;

	private int PrivateEndGridIndex = -1;

	private readonly AUIBaseActor? TemplateGridActor;

	private bool DataInitedInternal;

	private bool Operating;

	private readonly Queue<OperationParam<TData>> OperationQueue = (Queue<OperationParam<TData>>)(object)new Queue<OperationParam<_003F>>(4);

	private Action AnimFinishDelegate;

	private bool IsInRefreshAsync;

	private int LineCount = -1;

	private int DisplayGridNum
	{
		get
		{
			if (IsEmpty)
			{
				return 0;
			}
			return EndGridIndex - StartGridIndex + 1;
		}
	}

	public int StartGridIndex
	{
		get
		{
			return PrivateStartGridIndex;
		}
		set
		{
			PrivateStartGridIndex = value;
		}
	}

	public int EndGridIndex
	{
		get
		{
			return PrivateEndGridIndex;
		}
		set
		{
			PrivateEndGridIndex = value;
		}
	}

	private bool IsEmpty
	{
		get
		{
			if (EndGridIndex == -1)
			{
				return StartGridIndex == -1;
			}
			return false;
		}
	}

	public bool DataInited => DataInitedInternal;

	private bool IsLock => Operating;

	private void Lock()
	{
		Operating = true;
	}

	private void Unlock()
	{
		Operating = false;
		if (((Queue<OperationParam<_003F>>)(object)OperationQueue).Size > 0)
		{
			OperationParam<TData> operationParam = (OperationParam<TData>)(object)((Queue<OperationParam<_003F>>)(object)OperationQueue).Pop();
			RefreshByData(operationParam.Data, operationParam.KeepContentPosition, operationParam.CallBack, operationParam.PlayGridAnim);
		}
	}

	public LoopScrollView(UUILoopScrollViewComponent scrollView, AUIBaseActor? gridActor, Func<TProxy> gridProxyCreateFunction, bool isAsync = false)
	{
		if (gridActor == null)
		{
			Log.Instance.Error((ELogModule)88, (ELogAuthor)16, "设置格子模板错误，grid为空!", default(ReadOnlySpan<(string, object)>));
			return;
		}
		gridActor.GetUIItem().SetUIActive(false);
		((UActorComponent)scrollView).SetTickableWhenPaused(true);
		AActor owner = ((UActorComponent)scrollView).GetOwner();
		AActor obj = ((owner is AUIBaseActor) ? owner : null);
		if (obj != null)
		{
			((AUIBaseActor)obj).OnPreDestroyed.Add((Action<AActor>)OnDestroy);
		}
		if (isAsync)
		{
			scrollView.OnGridCreate.Bind((Action<int, AUIBaseActor>)OnGridCreateAsync);
		}
		else
		{
			scrollView.OnGridCreate.Bind((Action<int, AUIBaseActor>)OnGridCreate);
		}
		scrollView.OnGridsUpdate.Bind((Action<int, int>)OnGridsUpdate);
		TargetScroll = scrollView;
		TemplateGridActor = gridActor;
		Delegate = new ScrollViewDelegate<TProxy, TData>(gridProxyCreateFunction);
		GridsController = new InTurnGridAppearAnimation(this);
		GridsController.RegisterAnimController();
	}

	public int GetDisplayGridNum()
	{
		return DisplayGridNum;
	}

	public int GetPreservedGridNum()
	{
		UUILoopScrollViewComponent? targetScroll = TargetScroll;
		if (targetScroll == null)
		{
			return 0;
		}
		return targetScroll.GridArray.Num();
	}

	public int GetDisplayGridStartIndex()
	{
		return StartGridIndex;
	}

	public int GetDisplayGridEndIndex()
	{
		return EndGridIndex;
	}

	public float GetGridAnimationInterval()
	{
		return TargetScroll.GetGridAnimationInterval();
	}

	public float GetGridAnimationStartTime()
	{
		return TargetScroll.GetGridAnimationStartTime();
	}

	public void NotifyAnimationStart()
	{
		TargetScroll.SetInAnimation(true);
	}

	public void NotifyAnimationEnd()
	{
		TargetScroll.SetInAnimation(false);
		AnimFinishDelegate?.Invoke();
	}

	public void SetAnimFinishDelegate(Action @delegate)
	{
		AnimFinishDelegate = @delegate;
	}

	public UUIItem? GetGrid(int gridIndex)
	{
		AUIBaseActor grid = TargetScroll.GetGrid(gridIndex);
		if (grid == null)
		{
			return null;
		}
		return grid.GetUIItem();
	}

	public UUIItem? GetGridByDisplayIndex(int displayIndex)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (TargetScroll.GridArray.Num() <= 0)
		{
			return null;
		}
		TWeakObjectPtr<AUIBaseActor> val = TargetScroll.GridArray[displayIndex];
		if (val.Get() == null)
		{
			Log.Instance.Error((ELogModule)89, (ELogAuthor)25, "Grid is NULL!", new ReadOnlySpan<(string, object)>(("DisplayIndex", (object)displayIndex)));
			return null;
		}
		return val.Get().GetUIItem();
	}

	public TProxy? UnsafeGetGridProxy(int gridIndex, bool logError = false)
	{
		int gridDisplayIndex = GetGridDisplayIndex(gridIndex, logError: true);
		if (gridDisplayIndex == -1)
		{
			return null;
		}
		if (GridsController != null && !GridsController.IsGridControlValid())
		{
			if (logError)
			{
				Log.Instance.Error((ELogModule)89, (ELogAuthor)25, $"动画还在播放时非法获取格子, gridIndex: {gridIndex}", default(ReadOnlySpan<(string, object)>));
			}
			return null;
		}
		return Delegate.GetGridProxy(gridDisplayIndex);
	}

	public void ReloadGrids(int length)
	{
		if (length != Delegate.GetDataLength())
		{
			UpdateDataInternal(length, keepContentPosition: false);
		}
	}

	[Obsolete("请使用RefreshByData或 RefreshByDataAsync")]
	public void ReloadProxyData(Func<int, TData> dataProxyFunction, int dataLength, bool cacheData = true, bool keepContentPosition = false)
	{
		Delegate.ClearSelectInfo();
		Delegate.SetDataProxy(dataProxyFunction, dataLength, cacheData);
		UpdateDataInternal(dataLength, keepContentPosition);
	}

	[Obsolete("请使用RefreshByData或 RefreshByDataAsync")]
	public void ReloadData(IReadOnlyList<TData> data, bool keepContentPosition = false)
	{
		if (data.Count == Delegate.GetDataLength())
		{
			UpdateData(data);
			GridsController?.PlayGridAnim(DisplayGridNum, isScrollViewItem: true);
		}
		else
		{
			Delegate.ClearSelectInfo();
			Delegate.SetData(data);
			UpdateDataInternal(data.Count, keepContentPosition);
		}
	}

	public void UpdateData(IReadOnlyList<TData> data)
	{
		if (data.Count != Delegate.GetDataLength())
		{
			Log.Instance.Error((ELogModule)89, (ELogAuthor)25, $"UpdateData要求新的数据长度必须跟旧的数据长度相等. 新长度: {data.Count}, 旧长度：{Delegate.GetDataLength()}", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			Delegate.SetData(data);
			RefreshAllGridProxies();
		}
	}

	public void RefreshAllGridProxies()
	{
		if (!IsEmpty)
		{
			for (int i = StartGridIndex; i <= EndGridIndex; i++)
			{
				RefreshGridProxy(i);
			}
		}
	}

	public void RefreshGridProxy(int gridIndex)
	{
		if (gridIndex >= StartGridIndex && gridIndex <= EndGridIndex)
		{
			int gridDisplayIndex = GetGridDisplayIndex(gridIndex);
			Delegate.RefreshGridProxy(gridIndex, gridDisplayIndex);
		}
	}

	public void ClearGridProxies()
	{
		Delegate.ClearData();
		if (EndGridIndex >= 0)
		{
			for (int i = StartGridIndex; i <= EndGridIndex; i++)
			{
				Delegate.ClearGridProxy(i, GetGridDisplayIndex(i));
			}
		}
	}

	public void ClearSelectInfo()
	{
		Delegate.ClearSelectInfo();
	}

	public TData TryGetCachedData(int gridIndex)
	{
		return Delegate.TryGetCachedData(gridIndex);
	}

	public void SelectGridProxy(int gridIndex, bool fireEvent = false)
	{
		Delegate.SelectGridProxy(gridIndex, GetGridDisplayIndex(gridIndex), fireEvent);
	}

	public void DeselectCurrentGridProxy(bool fireEvent = false)
	{
		Delegate.DeselectCurrentGridProxy(fireEvent);
	}

	public int GetSelectedGridIndex()
	{
		return Delegate.GetSelectedGridIndex();
	}

	public void BindLateUpdate(Action<float> callBack)
	{
		((ULGUIBehaviour)TargetScroll).OnLateUpdate.Bind(callBack);
	}

	public void UnBindLateUpdate()
	{
		((FScriptDelegate)((ULGUIBehaviour)TargetScroll).OnLateUpdate).Unbind();
	}

	private void UpdateDataInternal(int gridNum, bool keepContentPosition)
	{
		if (TargetScroll == null)
		{
			Log.Instance.Error((ELogModule)88, (ELogAuthor)16, "更新数据错误，UUILoopScrollViewComponent组件为空!", default(ReadOnlySpan<(string, object)>));
			return;
		}
		AUIBaseActor templateGridActor = TemplateGridActor;
		if (templateGridActor == null)
		{
			Log.Instance.Error((ELogModule)88, (ELogAuthor)16, "更新数据错误，TemplateGrid为空!", default(ReadOnlySpan<(string, object)>));
			return;
		}
		StartGridIndex = -1;
		EndGridIndex = -1;
		GridNum = gridNum;
		TargetScroll.RefreshByData(templateGridActor, gridNum, keepContentPosition);
		DataInitedInternal = true;
		if (GridsController != null)
		{
			GridsController.PlayGridAnim(DisplayGridNum, isScrollViewItem: true);
		}
	}

	public void RefreshByData(IReadOnlyList<TData> data, bool keepContentPosition = false, Action? callBack = null, bool playGridAnim = false)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (IsLock)
		{
			OperationParam<TData> operationParam = new OperationParam<TData>(data, keepContentPosition, callBack, playGridAnim);
			((Queue<OperationParam<_003F>>)(object)OperationQueue).Push((OperationParam<_003F>)(object)operationParam);
			return;
		}
		Lock();
		UniTaskExtensions.ContinueWith(RefreshByDataAsync(data, keepContentPosition, playGridAnim), (Action)(() =>
		{
			callBack?.Invoke();
			Unlock();
		}));
	}

	[AsyncStateMachine(typeof(LoopScrollView<, >._003CRefreshByDataAsync_003Ed__58))]
	public UniTask RefreshByDataAsync(IReadOnlyList<TData> data, bool keepContentPosition = false, bool playGridAnim = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshByDataAsync_003Ed__58 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj.keepContentPosition = keepContentPosition;
		obj.playGridAnim = playGridAnim;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshByDataAsync_003Ed__58>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(LoopScrollView<, >._003CUpdateDataInternalAsync_003Ed__60))]
	private UniTask UpdateDataInternalAsync(int gridNum, bool keepContentPosition)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateDataInternalAsync_003Ed__60 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.gridNum = gridNum;
		obj.keepContentPosition = keepContentPosition;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateDataInternalAsync_003Ed__60>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool IsGridDisplaying(int gridIndex)
	{
		int gridDisplayIndex = GetGridDisplayIndex(gridIndex);
		if (gridDisplayIndex >= 0)
		{
			return gridDisplayIndex < DisplayGridNum;
		}
		return false;
	}

	public void ScrollToGridIndex(int gridIndex, bool playGridAnim = true)
	{
		TargetScroll.ScrollToGridIndex(gridIndex, false);
		if (playGridAnim)
		{
			ResetGridController();
		}
	}

	public void ScrollToGridIndexLate(int gridIndex, bool playGridAnim = true)
	{
		TargetScroll.ScrollToGridIndexLater(gridIndex, false);
		if (playGridAnim)
		{
			ResetGridController();
		}
	}

	public void ScrollToGridIndexWithTween(int gridIndex, bool playGridAnim = true)
	{
		TargetScroll.ScrollToGridIndex(gridIndex, true);
		if (playGridAnim)
		{
			ResetGridController();
		}
	}

	private void OnGridCreate(int displayIndex, AUIBaseActor? actor)
	{
		Delegate.CreateGridProxy(displayIndex, (AActor)(object)actor);
	}

	private void OnGridCreateAsync(int displayIndex, AUIBaseActor? actor)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		UniTask<TProxy> promise = Delegate.CreateGridProxyAsync(displayIndex, (AActor)(object)actor);
		if (IsInRefreshAsync)
		{
			TempGridCreatePromiseList.Add(promise);
			return;
		}
		TempGridCreatePromiseList.Add(promise);
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<TProxy>(promise, (Func<TProxy, UniTask>)((TProxy _) =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			TempGridCreatePromiseList.Remove(promise);
			return UniTask.CompletedTask;
		})));
	}

	private void OnGridsUpdate(int startGridIndex, int endGridIndex)
	{
		if (TempGridCreatePromiseList.Count > 0 || (StartGridIndex == startGridIndex && EndGridIndex == endGridIndex))
		{
			return;
		}
		int startGridIndex2 = StartGridIndex;
		int endGridIndex2 = EndGridIndex;
		int displayGridNum = DisplayGridNum;
		int num = endGridIndex - startGridIndex + 1;
		for (int i = startGridIndex2; i <= endGridIndex2; i++)
		{
			if (i >= 0 && i < GridNum && displayGridNum != 0 && num != 0)
			{
				int num2 = i % displayGridNum;
				int num3 = i % num;
				if (i < startGridIndex || i > endGridIndex || i > endGridIndex2 || num2 != num3)
				{
					Delegate.ClearGridProxy(i, GetGridDisplayIndex(i));
				}
			}
		}
		StartGridIndex = startGridIndex;
		EndGridIndex = endGridIndex;
		int num4 = -1;
		int num5 = -1;
		for (int j = startGridIndex; j <= endGridIndex; j++)
		{
			if (j < 0 || j >= GridNum)
			{
				continue;
			}
			if (displayGridNum == 0 || num == 0)
			{
				OnGridUpdate(j);
				continue;
			}
			int num6 = j % displayGridNum;
			int num7 = j % num;
			if (startGridIndex2 < 0 || j < startGridIndex2 || j > endGridIndex2 || num6 != num7)
			{
				OnGridUpdate(j);
			}
		}
	}

	private void OnGridUpdate(int gridIndex)
	{
		int gridDisplayIndex = GetGridDisplayIndex(gridIndex);
		Delegate.OnGridsUpdate(gridIndex, gridDisplayIndex, StartGridIndex, EndGridIndex);
	}

	private int GetGridDisplayIndex(int gridIndex, bool logError = false)
	{
		if (StartGridIndex < 0 || DisplayGridNum <= 0)
		{
			if (logError)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("this.StartGridIndex", StartGridIndex);
				buffer[1] = ("this.DisplayGridNum", DisplayGridNum);
				instance.Error((ELogModule)88, (ELogAuthor)16, "GetGridDisplayIndex: 未初始化", (ReadOnlySpan<(string, object)>)buffer);
			}
			return -1;
		}
		if (gridIndex < StartGridIndex || gridIndex >= StartGridIndex + DisplayGridNum)
		{
			if (logError)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("gridIndex", gridIndex);
				buffer2[1] = ("this.StartGridIndex", StartGridIndex);
				buffer2[2] = ("this.StartGridIndex + this.DisplayGridNum", StartGridIndex + DisplayGridNum);
				instance2.Error((ELogModule)88, (ELogAuthor)16, "GetGridDisplayIndex: 未处于展示中", (ReadOnlySpan<(string, object)>)buffer2);
			}
			return -1;
		}
		return gridIndex % DisplayGridNum;
	}

	private void OnDestroy(AActor actor)
	{
		AActor owner = ((UActorComponent)TargetScroll).GetOwner();
		((AUIBaseActor)((owner is AUIBaseActor) ? owner : null)).OnPreDestroyed.Remove((Action<AActor>)OnDestroy);
		((FScriptDelegate)TargetScroll.OnDestroyCallBack).Unbind();
		((FScriptDelegate)TargetScroll.OnGridsUpdate).Unbind();
		((FScriptDelegate)TargetScroll.OnGridCreate).Unbind();
		GridsController?.Clear();
		Delegate.Destroy();
	}

	public void BindOnScrollValueChanged(Action<FVector2D> callback)
	{
		((UUIScrollViewComponent)TargetScroll).OnScrollValueChange.Bind(callback);
	}

	public UUIItem? GetGridAndScrollToByJudge(object targetData, Func<object, TData, bool> judge, bool playGridAnim = true)
	{
		if (!DataInited)
		{
			return null;
		}
		int num = 0;
		bool flag = false;
		foreach (TData data in Delegate.GetDatas())
		{
			if (judge(targetData, data))
			{
				flag = true;
				break;
			}
			num++;
		}
		if (!flag)
		{
			num = 0;
		}
		ScrollToGridIndex(num, playGridAnim);
		return GetGrid(num);
	}

	public void ScrollToNextLine(bool bReversed = true)
	{
		TargetScroll.ScrollToNextLine(bReversed);
	}

	public void SetTargetRootComponentActive(bool value)
	{
		((ULGUIBehaviour)TargetScroll).GetRootComponent().SetUIActive(value);
	}

	public void ResetGridController()
	{
		if (GridsController != null)
		{
			GridsController.PlayGridAnim(DisplayGridNum, isScrollViewItem: true);
		}
	}

	public void ScrollToDisplayingIndex(int displayIndex)
	{
		UUIItem gridByDisplayIndex = GetGridByDisplayIndex(displayIndex);
		if (gridByDisplayIndex != null)
		{
			((UUIScrollViewWithScrollbarComponent)TargetScroll).ScrollTo(gridByDisplayIndex, false);
		}
	}

	public UUIInturnAnimController GetUiAnimController()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		UUILoopScrollViewComponent? targetScroll = TargetScroll;
		AUIBaseActor obj = ((targetScroll != null) ? ((UUIScrollViewComponent)targetScroll).GetContent() : null);
		UActorComponent obj2 = ((obj != null) ? ((AActor)obj).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass())) : null);
		return (UUIInturnAnimController)(object)((obj2 is UUIInturnAnimController) ? obj2 : null);
	}

	public int GetDisplayGridEndIndexPurely()
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		if (LineCount == -1)
		{
			UUILoopScrollViewComponent? targetScroll = TargetScroll;
			float? num;
			if (targetScroll == null)
			{
				num = null;
			}
			else
			{
				AUIBaseActor viewport = ((UUIScrollViewWithScrollbarComponent)targetScroll).GetViewport();
				if (viewport == null)
				{
					num = null;
				}
				else
				{
					UUIItem uIItem = viewport.GetUIItem();
					num = ((uIItem != null) ? new float?(uIItem.GetHeight()) : ((float?)null));
				}
			}
			float? num2 = num;
			float valueOrDefault = num2.GetValueOrDefault();
			UUILoopScrollViewComponent? targetScroll2 = TargetScroll;
			float num3 = ((targetScroll2 != null) ? targetScroll2.PaddingVertical : 0f);
			UUILoopScrollViewComponent? targetScroll3 = TargetScroll;
			float num4 = ((targetScroll3 != null) ? targetScroll3.SpacingVertical : 0f);
			float num5 = 0f;
			UUILoopScrollViewComponent? targetScroll4 = TargetScroll;
			if (targetScroll4 != null)
			{
				_ = targetScroll4.TemplateGrid;
				if (true)
				{
					UUIItem uIItem2 = TargetScroll.TemplateGrid.Get().GetUIItem();
					num5 = ((uIItem2 != null) ? uIItem2.GetHeight() : 0f);
				}
			}
			if (num5 + num4 != 0f)
			{
				LineCount = (int)Math.Ceiling((valueOrDefault - 2f * num3 + num4) / (num5 + num4));
			}
		}
		return StartGridIndex + LineCount - 1;
	}
}
