using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class FriendApplyData
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializeFriendApply_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FriendApplyData _003C_003E4__this;

		public FriendApply friendApply;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FriendApplyData friendApplyData = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					friendApplyData.PlayerData = new FriendData();
					UniTask val = friendApplyData.PlayerData.SetPlayerBasicInfo(friendApply.Info);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeFriendApply_003Ed__4>(ref val2, ref this);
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
				friendApplyData.CreatedTime = MathUtils.Instance.LongToBigInt(friendApply.CreatedTime);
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

	private FriendData? PlayerData;

	private long CreatedTime;

	public bool Fresh = true;

	private double ApplyTimeUpTime;

	public long ApplyCreatedTime
	{
		get
		{
			return CreatedTime;
		}
		set
		{
			CreatedTime = value;
		}
	}

	public FriendData? ApplyPlayerData
	{
		get
		{
			return PlayerData;
		}
		set
		{
			PlayerData = value;
		}
	}

	public double ApplyTimeLeftTime
	{
		get
		{
			return ApplyTimeUpTime - TimeUtil.Instance.GetServerTime();
		}
		set
		{
			ApplyTimeUpTime = value + (double)FriendModel.Instance.ApplyCdTime;
		}
	}

	[AsyncStateMachine(typeof(_003CInitializeFriendApply_003Ed__4))]
	public UniTask InitializeFriendApply(FriendApply friendApply)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeFriendApply_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.friendApply = friendApply;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeFriendApply_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
