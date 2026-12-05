using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.RacingBets;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class RacingBetsChangeDangoCameraBlendCommand : RacingBetsCommandBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnExecute_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsChangeDangoCameraBlendCommand _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Expected Obj, but got Unknown
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsChangeDangoCameraBlendCommand racingBetsChangeDangoCameraBlendCommand = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e6;
				}
				int dungeonDangoEntityId = RacingBetsModel.Instance.GetDungeonDangoEntityId(racingBetsChangeDangoCameraBlendCommand.DangoId);
				EntityHandle? entity = CreatureModel.Instance.GetEntity(dungeonDangoEntityId);
				object obj;
				if (entity == null)
				{
					obj = null;
				}
				else
				{
					WorldEntity? entity2 = entity.Entity;
					obj = ((entity2 == null) ? null : ((Entity)entity2).GetComponent<BaseActorComponent>()?.ActorLocationProxy);
				}
				Vector val2 = (Vector)obj;
				if (val2 != null)
				{
					UniTaskCompletionSource promise = new UniTaskCompletionSource();
					DangoGlobalController.Instance.ApplyDangoBeforeMoveCamera(val2, () =>
					{
						promise.TrySetResult();
					});
					UniTask task = promise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnExecute_003Ed__3>(ref val, ref this);
						return;
					}
					goto IL_00e6;
				}
				goto end_IL_000e;
				IL_00e6:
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

	private int DangoId;

	public override ERacingBetsCommandType CommandType => ERacingBetsCommandType.CameraBlend;

	[AsyncStateMachine(typeof(_003COnExecute_003Ed__3))]
	public override UniTask OnExecute()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnExecute_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnExecute_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetDangoId(int dangoId)
	{
		DangoId = dangoId;
	}

	public override string LogInfo()
	{
		return "RacingBetsChangeDangoCameraBlendCommand";
	}
}
