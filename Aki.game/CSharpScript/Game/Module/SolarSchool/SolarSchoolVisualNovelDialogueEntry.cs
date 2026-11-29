using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Dialogue;
using CSharpScript.Game.Module.VisualNovel;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.SolarSchool;

public static class SolarSchoolVisualNovelDialogueEntry
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayAsync_003Ed__0 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int scriptId;

		public string flowListName;

		public int flowId;

		public int stateId;

		private VisualNovelContext _003Ccontext_003E5__2;

		private VisualNovelPlayer _003Cplayer_003E5__3;

		private int? _003CviewId_003E5__4;

		private object _003C_003E7__wrap4;

		private int _003C_003E7__wrap5;

		private bool _003C_003E7__wrap6;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private Awaiter<int?> _003C_003Eu__3;

		private void MoveNext()
		{
			//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0402: Unknown result type (might be due to invalid IL or missing references)
			//IL_03da: Unknown result type (might be due to invalid IL or missing references)
			//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_024c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_0259: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0358: Unknown result type (might be due to invalid IL or missing references)
			//IL_035d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0365: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0286: Unknown result type (might be due to invalid IL or missing references)
			//IL_028b: Unknown result type (might be due to invalid IL or missing references)
			//IL_028f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0294: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_020e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0213: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_0231: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_031a: Unknown result type (might be due to invalid IL or missing references)
			//IL_031f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0323: Unknown result type (might be due to invalid IL or missing references)
			//IL_0328: Unknown result type (might be due to invalid IL or missing references)
			//IL_033d: Unknown result type (might be due to invalid IL or missing references)
			//IL_033f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result3 = default;
			try
			{
				Awaiter<bool> val;
				if ((uint)num > 3u)
				{
					if (num == 4)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0411;
					}
					int scriptId = this.scriptId;
					DialogueScript script = DialogueScript.Load(flowListName, flowId, stateId);
					int num2 = SolarSchoolGamePlayModel.Instance.ActivityId;
					if (num2 == 0)
					{
						num2 = SolarSchoolModel.Instance.GetCurrentActivityData()?.Id ?? 0;
					}
					float fastForwardRate = (float)SolarSchoolConfig.Instance.GetParamInt(num2, "VisualNovelFastForwardRate", 200) / 100f;
					int paramInt = SolarSchoolConfig.Instance.GetParamInt(num2, "VisualNovelUltraFastForwardRate", 1000);
					float readFastForwardRate = (float)SolarSchoolConfig.Instance.GetParamInt(num2, "VisualNovelReadFastForwardRate", paramInt) / 100f;
					SolarSchoolVisualNovelConfigCenter configCenter = new SolarSchoolVisualNovelConfigCenter();
					_003Ccontext_003E5__2 = new VisualNovelContext(script, default, 0, configCenter)
					{
						ActionCenter = new SolarSchoolVisualNovelActionCenter(),
						SyncReadRecord = ((scriptId > 0) ? ((Action<int>)((int plotId) =>
						{
							SolarSchoolController.Instance.RecordReadPlot(scriptId, plotId);
						})) : null),
						DateVisible = false,
						FastForwardRate = fastForwardRate,
						ReadFastForwardRate = readFastForwardRate,
						UltraFastForwardRate = (float)paramInt / 100f
					};
					if (scriptId > 0)
					{
						_003Ccontext_003E5__2.ReadRecord.Load(SolarSchoolModel.Instance.GetReadPlotIds(scriptId));
					}
					_003Cplayer_003E5__3 = new VisualNovelPlayer(_003Ccontext_003E5__2);
					_003CviewId_003E5__4 = null;
					_003C_003E7__wrap4 = null;
					_003C_003E7__wrap5 = 0;
				}
				try
				{
					Awaiter val3;
					Awaiter<int?> val2;
					int? result;
					UniTask val4;
					bool result2;
					switch (num)
					{
					default:
						val = _003Cplayer_003E5__3.PrepareAsync().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayAsync_003Ed__0>(ref val, ref this);
							return;
						}
						goto IL_01f4;
					case 0:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01f4;
					case 1:
						val3 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0268;
					case 2:
						val2 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_02e0;
					case 3:
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0374;
						}
						IL_02e0:
						result = val2.GetResult();
						_003CviewId_003E5__4 = result;
						if (!_003CviewId_003E5__4.HasValue || !_003Ccontext_003E5__2.IsReady)
						{
							_003C_003E7__wrap6 = false;
							break;
						}
						val = _003Cplayer_003E5__3.PlayAsync().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayAsync_003Ed__0>(ref val, ref this);
							return;
						}
						goto IL_0374;
						IL_01f4:
						if (!val.GetResult())
						{
							_003C_003E7__wrap6 = false;
							break;
						}
						val4 = SolarSchoolModel.Instance.WaitLoadingClosedAsync();
						val3 = val4.GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAsync_003Ed__0>(ref val3, ref this);
							return;
						}
						goto IL_0268;
						IL_0268:
						val3.GetResult();
						val2 = UiManager.Instance.OpenViewAsync(EUiViewName.SolarSchoolVisualNovelDialogueView, _003Ccontext_003E5__2, ELayerType.Pop).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__3 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003CPlayAsync_003Ed__0>(ref val2, ref this);
							return;
						}
						goto IL_02e0;
						IL_0374:
						result2 = val.GetResult();
						_003C_003E7__wrap6 = result2;
						break;
					}
					_003C_003E7__wrap5 = 1;
				}
				catch (object obj)
				{
					_003C_003E7__wrap4 = obj;
				}
				if (_003CviewId_003E5__4.HasValue)
				{
					val = UiManager.Instance.CloseViewByIdAsync(_003CviewId_003E5__4.Value).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayAsync_003Ed__0>(ref val, ref this);
						return;
					}
					goto IL_0411;
				}
				goto IL_0419;
				IL_0419:
				_003Ccontext_003E5__2.Dispose();
				object obj2 = _003C_003E7__wrap4;
				if (obj2 != null)
				{
					ExceptionDispatchInfo.Capture((obj2 as Exception) ?? throw obj2).Throw();
				}
				int num3 = _003C_003E7__wrap5;
				if (num3 == 1)
				{
					result3 = _003C_003E7__wrap6;
				}
				else
				{
					_003C_003E7__wrap4 = null;
					_003Ccontext_003E5__2 = null;
					_003Cplayer_003E5__3 = null;
				}
				goto end_IL_0007;
				IL_0411:
				val.GetResult();
				goto IL_0419;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccontext_003E5__2 = null;
				_003Cplayer_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccontext_003E5__2 = null;
			_003Cplayer_003E5__3 = null;
			_003C_003Et__builder.SetResult(result3);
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

	[AsyncStateMachine(typeof(_003CPlayAsync_003Ed__0))]
	public static UniTask<bool> PlayAsync(string flowListName, int flowId, int stateId, int scriptId = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayAsync_003Ed__0 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.flowListName = flowListName;
		obj.flowId = flowId;
		obj.stateId = stateId;
		obj.scriptId = scriptId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayAsync_003Ed__0>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
