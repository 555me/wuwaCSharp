using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents.ClientFollowShooterLeisureInteract;

public sealed class ClientFollowShooterPlaySkill : ClientFollowShooterLeisureInteractBase<IClientFollowShooterPlaySkill>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlaySkill_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ClientFollowShooterPlaySkill _003C_003E4__this;

		public int skillId;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ClientFollowShooterPlaySkill clientFollowShooterPlaySkill = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_014f;
				}
				WorldEntity worldEntity = clientFollowShooterPlaySkill.FollowShooterHandle?.Entity;
				CharacterSkillComponent characterSkillComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<CharacterSkillComponent>() : null);
				EntityHandle? followShooterHandle = clientFollowShooterPlaySkill.FollowShooterHandle;
				if (followShooterHandle != null && followShooterHandle.Valid && worldEntity != null && characterSkillComponent != null)
				{
					val = characterSkillComponent.BeginSkillAsync(skillId, new SkillParam
					{
						Reason = "ClientFollowShooterLeisureInteract行为触发"
					}).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlaySkill_003Ed__2>(ref val, ref this);
						return;
					}
					goto IL_014f;
				}
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("EntityId", clientFollowShooterPlaySkill.FollowShooterHandle?.Id);
				buffer[1] = ("SkillId", skillId);
				instance.Error((ELogModule)122, (ELogAuthor)10, "辅助机释放技能失败，CharacterSkillComponent缺失", (ReadOnlySpan<(string, object)>)buffer);
				clientFollowShooterPlaySkill.Finish(result: false);
				goto end_IL_000e;
				IL_014f:
				bool result = val.GetResult();
				clientFollowShooterPlaySkill.Finish(result);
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

	public ClientFollowShooterPlaySkill(LevelEventClientFollowShooterLeisureInteract eventBase)
		: base(eventBase)
	{
	}

	protected override void Execute(IClientFollowShooterPlaySkill parameters)
	{
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle? followShooterHandle = FollowShooterHandle;
		if (followShooterHandle == null || !followShooterHandle.Valid || FollowShooterHandle.Entity == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", FollowShooterHandle?.Id);
			buffer[1] = ("SkillId", parameters.SkillId);
			instance.Info((ELogModule)122, (ELogAuthor)10, "辅助机释放技能跳过，当前辅助机不存在，视为执行成功", (ReadOnlySpan<(string, object)>)buffer);
			Finish(result: true);
		}
		else if (parameters.SkillId <= 0)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("EntityId", FollowShooterHandle?.Id);
			buffer2[1] = ("SkillId", parameters.SkillId);
			instance2.Error((ELogModule)122, (ELogAuthor)10, "辅助机释放技能失败，SkillId无效", (ReadOnlySpan<(string, object)>)buffer2);
			Finish(result: false);
		}
		else
		{
			UniTaskExtensions.Forget(PlaySkill(parameters.SkillId));
		}
	}

	[AsyncStateMachine(typeof(_003CPlaySkill_003Ed__2))]
	private UniTask PlaySkill(int skillId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySkill_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.skillId = skillId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySkill_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
