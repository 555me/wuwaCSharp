using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Teleport;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.ComboTimeline;

public class ComboTimelineTeleporter
{
	private enum EState
	{
		Idle,
		Running,
		Succeeded,
		Failed,
		Cancelled
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRunTeleport_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public float x;

		public float y;

		public float z;

		public float yaw;

		public ComboTimelineTeleporter _003C_003E4__this;

		private bool _003Csucceeded_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ComboTimelineTeleporter comboTimelineTeleporter = _003C_003E4__this;
			try
			{
				Vector val = default;
				Rotator val2 = default;
				if (num != 0)
				{
					val = Vector.Create();
					val.X = x;
					val.Y = y;
					val.Z = z;
					val2 = Rotator.Create();
					val2.Set(0f, yaw, 0f);
					_003Csucceeded_003E5__2 = false;
				}
				try
				{
					Awaiter<bool> val3;
					if (num != 0)
					{
						val3 = TeleportController.Instance.TeleportPlayer(new ITeleportContextParam
						{
							ClientReason = "ComboTimeline.Rollback",
							TargetPosition = val.ToUeVector(false),
							TargetRotation = (IRotator?)(object)val2,
							TeleportMode = (TeleportController.Instance.QueryCanTeleportNoLoading(val.ToUeVector(false)) ? ETeleportMode.NoLoading : ETeleportMode.Loading),
							NeedRequestToServer = false,
							KeepCameraRelativeRotation = true
						}).GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRunTeleport_003Ed__8>(ref val3, ref this);
							return;
						}
					}
					else
					{
						val3 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					bool result = val3.GetResult();
					_003Csucceeded_003E5__2 = result;
				}
				finally
				{
					if (num < 0 && comboTimelineTeleporter.State == EState.Running)
					{
						comboTimelineTeleporter.State = (_003Csucceeded_003E5__2 ? EState.Succeeded : EState.Failed);
					}
				}
				if (comboTimelineTeleporter.State == EState.Cancelled)
				{
					Log.Instance.Warn((ELogModule)354, (ELogAuthor)96, "[ComboTimeline] 回退传送在准备流程结束后完成,已忽略完成结果", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray5<(string, object)> buffer = default;
					buffer[0] = ("成功", _003Csucceeded_003E5__2);
					buffer[1] = ("X", x);
					buffer[2] = ("Y", y);
					buffer[3] = ("Z", z);
					buffer[4] = ("偏航角", yaw);
					instance.Info((ELogModule)354, (ELogAuthor)96, "[ComboTimeline] 回退传送结束", (ReadOnlySpan<(string, object)>)buffer);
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

	private EState State;

	public bool IsDone
	{
		get
		{
			if (State != EState.Succeeded && State != EState.Failed)
			{
				return State == EState.Cancelled;
			}
			return true;
		}
	}

	public bool IsSucceeded => State == EState.Succeeded;

	public void Start(float x, float y, float z, float yaw)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (State == EState.Idle)
		{
			State = EState.Running;
			RunTeleport(x, y, z, yaw);
		}
	}

	public void Cancel()
	{
		if (State == EState.Running)
		{
			State = EState.Cancelled;
		}
	}

	[AsyncStateMachine(typeof(_003CRunTeleport_003Ed__8))]
	private UniTask RunTeleport(float x, float y, float z, float yaw)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CRunTeleport_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.x = x;
		obj.y = y;
		obj.z = z;
		obj.yaw = yaw;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunTeleport_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
