using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class PlotUiAssetManager
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPreloadPlotUiAssetAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string flowListName;

		public int flowId;

		public int stateId;

		public PlotUiAssetManager _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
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
					goto IL_011c;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a8;
				}
				string text = $"{flowListName},{flowId},{stateId}";
				if (GameModeModel.Instance.LoadingPhase <= ELoadingPhase.Finished)
				{
					UniTask val2;
					if (plotUiAssetManager.PlotIdUiAssetMap.TryGetValue(text, out PlotUiAsset value))
					{
						val2 = value.WaitForLoadAsync();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreloadPlotUiAssetAsync_003Ed__5>(ref val, ref this);
							return;
						}
						goto IL_011c;
					}
					PlotUiAsset plotUiAsset = new PlotUiAsset(flowListName, flowId, stateId);
					plotUiAssetManager.PlotIdUiAssetMap[text] = plotUiAsset;
					val2 = plotUiAsset.LoadAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreloadPlotUiAssetAsync_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_01a8;
				}
				plotUiAssetManager.HangingPlotIdSet.Add(text);
				Log.Instance.Info((ELogModule)25, (ELogAuthor)75, "[预加载][Plot] 当前正在加载场景，剧情预加载任务挂起", new ReadOnlySpan<(string, object)>(("PlotId", (object)text)));
				goto end_IL_000e;
				IL_01a8:
				val.GetResult();
				goto end_IL_000e;
				IL_011c:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CWaitForPlotUiAsset_003Ed__7 : IAsyncStateMachine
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitForPlotUiAsset_003Ed__7>(ref val, ref this);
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
		EventSystem.Instance.Remove(EEventName.RestartHangingPreloadTask, (Action)RestartHangingPreloadTask);
	}

	[AsyncStateMachine(typeof(_003CPreloadPlotUiAssetAsync_003Ed__5))]
	public UniTask PreloadPlotUiAssetAsync(string flowListName, int flowId, int stateId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadPlotUiAssetAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.flowListName = flowListName;
		obj.flowId = flowId;
		obj.stateId = stateId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadPlotUiAssetAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RemovePlotUiAsset(string plotId)
	{
		foreach (var (text2, plotUiAsset2) in PlotIdUiAssetMap)
		{
			if (text2 == plotId)
			{
				if (plotUiAsset2.IsLoading())
				{
					Log.Instance.Error((ELogModule)25, (ELogAuthor)75, "[预加载][Plot] PlotUiAsset被移除时尚未加载完毕", new ReadOnlySpan<(string, object)>(("PlotId", (object)plotId)));
					return;
				}
				plotUiAsset2.Clear();
				break;
			}
		}
		PlotIdUiAssetMap.Remove(plotId);
		CommonQteController.Instance.ClearPreloadQteRes();
	}

	[AsyncStateMachine(typeof(_003CWaitForPlotUiAsset_003Ed__7))]
	public UniTask WaitForPlotUiAsset(string plotId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitForPlotUiAsset_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.plotId = plotId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitForPlotUiAsset_003Ed__7>(ref obj);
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
