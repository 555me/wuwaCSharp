using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Plot;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class PlotUiAssetManager
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPreloadPlotUiAssetAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string flowListName;

		public int flowId;

		public int stateId;

		public PlotUiAssetManager _003C_003E4__this;

		private string _003CplotId_003E5__2;

		private PlotUiAsset _003CnewPlotUiAsset_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotUiAssetManager plotUiAssetManager = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0141;
				}
				if (num == 1)
				{
					goto IL_0182;
				}
				_003CplotId_003E5__2 = $"{flowListName},{flowId},{stateId}";
				UniTask val2;
				if (GameModeModel.Instance.LoadingPhase <= ELoadingPhase.Finished)
				{
					if (plotUiAssetManager.PlotIdUiAssetMap.TryGetValue(_003CplotId_003E5__2, out PlotUiAsset value))
					{
						plotUiAssetManager.PendingRemovePlotIdSet.Remove(_003CplotId_003E5__2);
						val2 = value.WaitForLoadAsync();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreloadPlotUiAssetAsync_003Ed__6>(ref val, ref this);
							return;
						}
						goto IL_0141;
					}
					_003CnewPlotUiAsset_003E5__3 = new PlotUiAsset(flowListName, flowId, stateId);
					plotUiAssetManager.PlotIdUiAssetMap[_003CplotId_003E5__2] = _003CnewPlotUiAsset_003E5__3;
					goto IL_0182;
				}
				plotUiAssetManager.HangingPlotIdSet.Add(_003CplotId_003E5__2);
				Log.Instance.Info((ELogModule)25, (ELogAuthor)75, "[预加载][Plot] 当前正在加载场景，剧情预加载任务挂起", new ReadOnlySpan<(string, object)>(("PlotId", (object)_003CplotId_003E5__2)));
				goto end_IL_000e;
				IL_0141:
				val.GetResult();
				goto end_IL_000e;
				IL_0182:
				try
				{
					if (num != 1)
					{
						val2 = _003CnewPlotUiAsset_003E5__3.LoadAsync();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreloadPlotUiAssetAsync_003Ed__6>(ref val, ref this);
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
				}
				finally
				{
					if (num < 0 && plotUiAssetManager.PlotIdUiAssetMap.TryGetValue(_003CplotId_003E5__2, out PlotUiAsset value2) && value2 == _003CnewPlotUiAsset_003E5__3 && plotUiAssetManager.PendingRemovePlotIdSet.Remove(_003CplotId_003E5__2))
					{
						Log.Instance.Info((ELogModule)25, (ELogAuthor)75, "[预加载][Plot] PlotUiAsset加载结束，执行延迟移除", new ReadOnlySpan<(string, object)>(("PlotId", (object)_003CplotId_003E5__2)));
						plotUiAssetManager.RemovePlotUiAssetImp(_003CplotId_003E5__2, plotUiAssetManager.PlotIdUiAssetMap.Count <= 1 && !PlotModel.Instance.IsInPlot);
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CplotId_003E5__2 = null;
				_003CnewPlotUiAsset_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CplotId_003E5__2 = null;
			_003CnewPlotUiAsset_003E5__3 = null;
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
	private struct _003CWaitForPlotUiAsset_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotUiAssetManager _003C_003E4__this;

		public string plotId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotUiAssetManager plotUiAssetManager = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007b;
				}
				if (plotUiAssetManager.PlotIdUiAssetMap.TryGetValue(plotId, out PlotUiAsset value))
				{
					UniTask val2 = value.WaitForLoadAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitForPlotUiAsset_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_007b;
				}
				goto end_IL_000e;
				IL_007b:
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

	private readonly Dictionary<string, PlotUiAsset> PlotIdUiAssetMap = new Dictionary<string, PlotUiAsset>();

	private readonly HashSet<string> HangingPlotIdSet = new HashSet<string>();

	private readonly HashSet<string> PendingRemovePlotIdSet = new HashSet<string>();

	public void Init()
	{
		EventSystem.Instance.Add(EEventName.RestartHangingPreloadTask, (Action)RestartHangingPreloadTask);
	}

	public PlotUiAsset? GetPlotUiAsset(string plotId)
	{
		if (PlotIdUiAssetMap.TryGetValue(plotId, out PlotUiAsset value))
		{
			return value;
		}
		return null;
	}

	public void Clear()
	{
		PlotIdUiAssetMap.Clear();
		HangingPlotIdSet.Clear();
		PendingRemovePlotIdSet.Clear();
		EventSystem.Instance.Remove(EEventName.RestartHangingPreloadTask, (Action)RestartHangingPreloadTask);
	}

	[AsyncStateMachine(typeof(_003CPreloadPlotUiAssetAsync_003Ed__6))]
	public UniTask PreloadPlotUiAssetAsync(string flowListName, int flowId, int stateId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadPlotUiAssetAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.flowListName = flowListName;
		obj.flowId = flowId;
		obj.stateId = stateId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadPlotUiAssetAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RemovePlotUiAsset(string plotId)
	{
		if (PlotIdUiAssetMap.TryGetValue(plotId, out PlotUiAsset value) && value.IsLoading())
		{
			PendingRemovePlotIdSet.Add(plotId);
			Log.Instance.Info((ELogModule)25, (ELogAuthor)75, "[预加载][Plot] PlotUiAsset尚未加载完毕，延迟到加载结束后移除", new ReadOnlySpan<(string, object)>(("PlotId", (object)plotId)));
		}
		else
		{
			RemovePlotUiAssetImp(plotId, clearQte: true);
		}
	}

	private void RemovePlotUiAssetImp(string plotId, bool clearQte)
	{
		List<int> qteIds = new List<int>();
		if (PlotIdUiAssetMap.TryGetValue(plotId, out PlotUiAsset value))
		{
			qteIds = value.GetPreloadQteIds();
			value.Clear();
		}
		PlotIdUiAssetMap.Remove(plotId);
		if (clearQte)
		{
			CommonQteController.Instance.ClearPreloadQteRes(qteIds);
		}
	}

	[AsyncStateMachine(typeof(_003CWaitForPlotUiAsset_003Ed__9))]
	public UniTask WaitForPlotUiAsset(string plotId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitForPlotUiAsset_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.plotId = plotId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitForPlotUiAsset_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool IsLoading(string plotId)
	{
		if (PlotIdUiAssetMap.TryGetValue(plotId, out PlotUiAsset value))
		{
			return value.IsLoading();
		}
		return false;
	}

	public bool IsHanging(string plotId)
	{
		return HangingPlotIdSet.Contains(plotId);
	}

	public bool HasPreloadQte(List<int> qteIds)
	{
		foreach (PlotUiAsset value in PlotIdUiAssetMap.Values)
		{
			if (value.HasPreloadQte(qteIds))
			{
				return true;
			}
		}
		return false;
	}

	public void CancelHangingTask(string plotId)
	{
		if (IsHanging(plotId))
		{
			HangingPlotIdSet.Remove(plotId);
			Log.Instance.Warn((ELogModule)25, (ELogAuthor)75, "[预加载][Plot] 挂起的剧情预加载任务取消", new ReadOnlySpan<(string, object)>(("PlotId", (object)plotId)));
		}
	}

	private void RestartHangingPreloadTask()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		List<UniTask> list = new List<UniTask>();
		foreach (string item in HangingPlotIdSet)
		{
			string[] array = item.Split(',');
			list.Add(PreloadPlotUiAssetAsync(array[0], int.Parse(array[1]), int.Parse(array[2])));
			Log.Instance.Info((ELogModule)25, (ELogAuthor)75, "[预加载][Plot] 场景加载完成，重启挂起的剧情预加载任务", new ReadOnlySpan<(string, object)>(("PlotId", (object)item)));
		}
		HangingPlotIdSet.Clear();
		UniTaskExtensions.Forget(UniTask.WhenAll((IEnumerable<UniTask>)list));
	}
}
