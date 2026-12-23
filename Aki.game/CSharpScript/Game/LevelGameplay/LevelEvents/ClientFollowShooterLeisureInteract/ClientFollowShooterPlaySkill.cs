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

		private WorldEntity _003CfollowShooterEntity_003E5__2;

		private CharacterSkillComponent _003CskillComponent_003E5__3;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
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
					goto IL_0171;
				}
				_003CfollowShooterEntity_003E5__2 = clientFollowShooterPlaySkill.FollowShooterHandle?.Entity;
				WorldEntity worldEntity = _003CfollowShooterEntity_003E5__2;
				_003CskillComponent_003E5__3 = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<CharacterSkillComponent>() : null);
				EntityHandle? followShooterHandle = clientFollowShooterPlaySkill.FollowShooterHandle;
				if (followShooterHandle != null && followShooterHandle.Valid && _003CfollowShooterEntity_003E5__2 != null && _003CskillComponent_003E5__3 != null)
				{
					val = _003CskillComponent_003E5__3.BeginSkillAsync(skillId, new SkillParam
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
					goto IL_0171;
				}
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("EntityId", clientFollowShooterPlaySkill.FollowShooterHandle?.Id);
				buffer[1] = ("SkillId", skillId);
				instance.Error((ELogModule)122, (ELogAuthor)10, "辅助机释放技能失败，CharacterSkillComponent缺失", (ReadOnlySpan<(string, object)>)buffer);
				clientFollowShooterPlaySkill.Finish(result: false);
				goto end_IL_000e;
				IL_0171:
				bool result = val.GetResult();
				if (result && !((Entity)_003CfollowShooterEntity_003E5__2).Active)
				{
					_003CskillComponent_003E5__3.EndSkill(skillId, "辅助机在加载表现技能期间被禁用");
				}
				clientFollowShooterPlaySkill.Finish(result);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CfollowShooterEntity_003E5__2 = null;
				_003CskillComponent_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CfollowShooterEntity_003E5__2 = null;
			_003CskillComponent_003E5__3 = null;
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
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle? followShooterHandle = FollowShooterHandle;
		if (followShooterHandle != null && followShooterHandle.Valid)
		{
			WorldEntity? entity = FollowShooterHandle.Entity;
			if (entity != null && ((Entity)entity).Active)
			{
				if (parameters.SkillId <= 0)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("EntityId", FollowShooterHandle?.Id);
					buffer[1] = ("SkillId", parameters.SkillId);
					instance.Error((ELogModule)122, (ELogAuthor)10, "辅助机释放技能失败，SkillId无效", (ReadOnlySpan<(string, object)>)buffer);
					Finish(result: false);
				}
				else
				{
					UniTaskExtensions.Forget(PlaySkill(parameters.SkillId));
				}
				return;
			}
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
		buffer2[0] = ("EntityId", FollowShooterHandle?.Id);
		buffer2[1] = ("SkillId", parameters.SkillId);
		instance2.Info((ELogModule)122, (ELogAuthor)10, "跳过辅助机表现技能，辅助机不存在或已禁用", (ReadOnlySpan<(string, object)>)buffer2);
		Finish(result: true);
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
