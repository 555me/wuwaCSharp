using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Data.Fight.Enum;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Utils.Command;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

public class PlayerFollowerFollowShooterHandler : PlayerFollowerSwallowHandler, IPlayerFollowerFollowShooterHandler, IPlayerFollowerHandler
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CWaitFollowShooterEntityFinish_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EntityHandle entityHandle;

		public long creatureDataId;

		public PlayerFollowerFollowShooterHandler _003C_003E4__this;

		private FollowShooterComponent _003CfollowerComp_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlayerFollowerFollowShooterHandler playerFollowerFollowShooterHandler = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ba;
				}
				WorldEntity? entity = entityHandle.Entity;
				_003CfollowerComp_003E5__2 = ((entity != null) ? ((Entity)entity).GetComponent<FollowShooterComponent>() : null);
				if (_003CfollowerComp_003E5__2 != null)
				{
					CustomPromise? loadPromise = _003CfollowerComp_003E5__2.LoadPromise;
					if (loadPromise != null)
					{
						_ = loadPromise.Promise;
						if (true)
						{
							UniTask promise = _003CfollowerComp_003E5__2.LoadPromise.Promise;
							val = promise.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitFollowShooterEntityFinish_003Ed__14>(ref val, ref this);
								return;
							}
							goto IL_00ba;
						}
					}
					goto IL_00c1;
				}
				goto end_IL_000e;
				IL_00c1:
				if (entityHandle.Valid && creatureDataId == playerFollowerFollowShooterHandler.CurrentFollowerCreatureDataId)
				{
					playerFollowerFollowShooterHandler.CurrentFollowerHandle = entityHandle;
					playerFollowerFollowShooterHandler.CurrentFollower = _003CfollowerComp_003E5__2;
					if (playerFollowerFollowShooterHandler.IsAutonomousProxy == true)
					{
						_003CfollowerComp_003E5__2.Possessed();
						EventSystem.Instance.Emit(EEventName.OnPlayerFollowerPossessed, entityHandle);
					}
				}
				goto end_IL_000e;
				IL_00ba:
				val.GetResult();
				goto IL_00c1;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CfollowerComp_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CfollowerComp_003E5__2 = null;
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

	private long CurrentFollowerCreatureDataId;

	private readonly bool? IsAutonomousProxy;

	private readonly int PlayerId;

	private EntityHandle? CurrentFollowerHandle;

	private IFollower? CurrentFollower;

	private WaitEntityTask? WaitEntityTask;

	private readonly PriorityQueue<PlayerFollowerInfo> FollowShooters = new PriorityQueue<PlayerFollowerInfo>((Comparison<PlayerFollowerInfo>)PlayerFollowerInfo.Compare);

	public PlayerFollowerFollowShooterHandler(int playerId)
	{
		PlayerId = playerId;
		IsAutonomousProxy = playerId == CreatureModel.Instance.GetPlayerId();
	}

	public override IReceiver<ICommandTypeAddFollower> AddFollowerReceiver()
	{
		return new Receiver<ICommandTypeAddFollower>
		{
			ReceiveExecute = (TCommandHandleParams<ICommandTypeAddFollower> @params) =>
			{
				TCommandHandleParamsAddFollower tCommandHandleParamsAddFollower = (TCommandHandleParamsAddFollower)@params;
				FollowShooters.Push(tCommandHandleParamsAddFollower.PlayerFollowerInfo);
			}
		};
	}

	public override IReceiver<ICommandTypeFlushFollower> FlushFollowerReceiver()
	{
		return new Receiver<ICommandTypeFlushFollower>
		{
			ReceiveExecute = (TCommandHandleParams<ICommandTypeFlushFollower> @params) =>
			{
				if (FollowShooters.Empty)
				{
					UnPossessFollower();
				}
				else
				{
					PlayerFollowerInfo top = FollowShooters.Top;
					if (top.CreatureDataId != CurrentFollowerCreatureDataId)
					{
						UnPossessFollower();
						WaitFollower(top.CreatureDataId);
					}
					FollowShooters.Clear();
				}
			}
		};
	}

	public override bool HasFollower(long creatureDataId)
	{
		return CurrentFollowerCreatureDataId == creatureDataId;
	}

	public override void OnClear()
	{
		UnPossessFollower();
		FollowShooters.Clear();
	}

	private void WaitFollower(long creatureDataId)
	{
		WaitEntityTask?.Cancel();
		WaitEntityTask = null;
		WaitEntityTask = global::WaitEntityTask.Create("PlayerFollowerFollowShooterHandler.WaitFollower", creatureDataId, (bool? result) =>
		{
			WaitEntityTask = null;
			if (result == true)
			{
				EntityHandle entity = CreatureModel.Instance.GetEntity(creatureDataId);
				if (entity != null && entity.Valid && FollowUtils.IsFollowShooter(entity))
				{
					PossessFollower(creatureDataId, entity);
				}
			}
		}, 90000, checkExist: false, waitUntil: true);
	}

	private void PossessFollower(long creatureDataId, EntityHandle entityHandle)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		CurrentFollowerCreatureDataId = creatureDataId;
		UniTaskExtensions.Forget(WaitFollowShooterEntityFinish(creatureDataId, entityHandle));
	}

	[AsyncStateMachine(typeof(_003CWaitFollowShooterEntityFinish_003Ed__14))]
	private UniTask WaitFollowShooterEntityFinish(long creatureDataId, EntityHandle entityHandle)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitFollowShooterEntityFinish_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.creatureDataId = creatureDataId;
		obj.entityHandle = entityHandle;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitFollowShooterEntityFinish_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void UnPossessFollower()
	{
		WaitEntityTask?.Cancel();
		WaitEntityTask = null;
		if (CurrentFollower != null && IsAutonomousProxy == true)
		{
			CurrentFollower.UnPossessed();
			EventSystem.Instance.Emit(EEventName.OnPlayerFollowerUnPossessed);
		}
		CurrentFollowerCreatureDataId = 0L;
		CurrentFollowerHandle = null;
		CurrentFollower = null;
	}

	public bool SetFollowShooterEnable(bool enable, BPEEnableFollowShooter enableType, string reason = "")
	{
		if (CurrentFollower == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Reason", reason);
			buffer[1] = ("PlayerId", PlayerId);
			instance.Warn((ELogModule)35, (ELogAuthor)73, "SetFollowShooterEnable: CurrentFollower is undefined", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		return CurrentFollower.SetEnable(enable, enableType, reason);
	}

	public EntityHandle? GetFollowShooter()
	{
		return CurrentFollowerHandle;
	}

	public bool IsFollowShooterEnable()
	{
		return CurrentFollower?.GetEnable() ?? false;
	}

	public void AddFollowShooterCustomEntityId(string customKey, int entityId)
	{
		BulletModel.Instance.SetCustomBulletAttacker(customKey, entityId);
	}

	public bool RemoveFollowShooterCustomEntityId(string customKey)
	{
		return BulletModel.Instance.RemoveCustomBulletAttacker(customKey);
	}

	public int? GetFollowShooterCustomEntityId(string customKey)
	{
		return BulletModel.Instance.GetCustomBulletAttacker(customKey);
	}
}
