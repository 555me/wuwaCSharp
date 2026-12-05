using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.ActivityAction;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolAvgAction : SolarSchoolActionBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string flowListName;

		public int flowId;

		public int stateId;

		public int solarSchoolFlowId;

		public SolarSchoolAvgAction _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolAvgAction solarSchoolAvgAction = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = SolarSchoolVisualNovelEntry.PlayAsync(flowListName, flowId, stateId, solarSchoolFlowId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayAsync_003Ed__5>(ref val, ref this);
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
				solarSchoolAvgAction.MarkDone();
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

	private int FlowId;

	public override bool NeedPrepareFirstScreen => true;

	protected override void OnParse(IReadOnlyDictionary<string, string> parameters)
	{
		FlowId = ActivityActionBase.GetParamInt(parameters, "SolarSchoolFlow", FlowId);
	}

	protected override void OnStart()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		Nullable flow = SolarSchoolConfig.Instance.GetFlow(FlowId);
		if (!flow.HasValue)
		{
			MarkFailed();
			return;
		}
		SolarSchoolFlow value = flow.Value;
		string flowListName = value.FlowListName;
		if (string.IsNullOrEmpty(flowListName))
		{
			Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] AvgAction Flow 配置缺少 FlowListName", new ReadOnlySpan<(string, object)>(("flowId", (object)FlowId)));
			MarkFailed();
			return;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("flowId", FlowId);
		buffer[1] = ("flowListName", flowListName);
		buffer[2] = ("innerFlowId", value.FlowId);
		buffer[3] = ("stateId", value.StateId);
		instance.Info((ELogModule)352, (ELogAuthor)79, "[SolarSchool] AvgAction 播放", (ReadOnlySpan<(string, object)>)buffer);
		UniTaskExtensions.Forget(PlayAsync(flowListName, value.FlowId, value.StateId, FlowId));
	}

	[AsyncStateMachine(typeof(_003CPlayAsync_003Ed__5))]
	private UniTask PlayAsync(string flowListName, int flowId, int stateId, int solarSchoolFlowId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.flowListName = flowListName;
		obj.flowId = flowId;
		obj.stateId = stateId;
		obj.solarSchoolFlowId = solarSchoolFlowId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
