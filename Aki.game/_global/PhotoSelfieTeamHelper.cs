using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

public static class PhotoSelfieTeamHelper
{
	private class SettleWaiter
	{
		private readonly EntityHandle EntityHandle;

		private bool IsFinished;

		private ITagTask? TagTask;

		private TimerHandle? TimeoutHandle;

		public SettleWaiter(EntityHandle entityHandle)
		{
			EntityHandle = entityHandle;
		}

		public void Start()
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected Obj, but got Unknown
			if (!PhotographModel.Instance.IsOpenPhotograph)
			{
				Finish();
			}
			else if (!TryWaitLanding())
			{
				TimerSystem.Instance.Next((TTimerAction)((float _) =>
				{
					RecheckInAirBeforeFinish();
				}), (Stat)null, (string)null);
			}
		}

		private void RecheckInAirBeforeFinish()
		{
			if (TryWaitLanding())
			{
				Log.Instance.Info((ELogModule)231, (ELogAuthor)72, "自拍切主角:换人后延迟挂上空中Tag,继续等落地", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				Finish();
			}
		}

		private bool TryWaitLanding()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Expected Obj, but got Unknown
			WorldEntity? entity = EntityHandle.Entity;
			BaseTagComponent baseTagComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
			int num = GameplayTagDefine.EGameplayTagId["行为状态.位置状态.空中"];
			if (baseTagComponent == null || !baseTagComponent.HasTag(num))
			{
				return false;
			}
			TagTask = baseTagComponent.ListenForTagAddOrRemove(num, OnInAirTagSwitched);
			TimeoutHandle = TimerSystem.Instance.Delay((TTimerAction)OnSettleTimeout, (float)(ConfigCommonParamById.GetIntConfig("SELFIE_CHANGE_ROLE_SETTLE_TIMEOUT_MS") ?? 3000), (Stat)null, "PhotoSelfieTeamHelper.SettleWaiter", true, 1f);
			return true;
		}

		private void OnInAirTagSwitched(int _, bool tagExists)
		{
			if (!tagExists)
			{
				Finish("自拍切主角:新角色已落地,解除切换标记");
			}
		}

		private void OnSettleTimeout(float _)
		{
			Finish("自拍切主角:等待新角色落地超时");
		}

		private void Finish(string? reason = null)
		{
			if (IsFinished)
			{
				return;
			}
			IsFinished = true;
			TagTask?.EndTask();
			TagTask = null;
			TimerSystem.Instance.Remove(TimeoutHandle);
			TimeoutHandle = null;
			PhotographController.Instance.UnmarkSelfPortraitSwitching();
			if (!PhotographModel.Instance.IsOpenPhotograph)
			{
				return;
			}
			if (reason != null)
			{
				Log.Instance.Info((ELogModule)231, (ELogAuthor)72, reason, default(ReadOnlySpan<(string, object)>));
			}
			WorldEntity? entity = EntityHandle.Entity;
			BaseTagComponent baseTagComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
			if (baseTagComponent != null && baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.空中"]))
			{
				if (baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.悬浮.近地"]))
				{
					Log.Instance.Info((ELogModule)231, (ELogAuthor)72, "自拍切主角:解除标记时悬浮近地,忽略空中Tag", default(ReadOnlySpan<(string, object)>));
					return;
				}
				Log.Instance.Info((ELogModule)231, (ELogAuthor)72, "自拍切主角:解除标记时仍在空中,补触发未落地处理", default(ReadOnlySpan<(string, object)>));
				PhotographController.Instance.OnSelfPortraitSettleTimeout();
			}
		}
	}

	private class ChangeRoleWaiter
	{
		private readonly SelfPortraitOpState State;

		private readonly CustomPromise<bool> Promise = new CustomPromise<bool>();

		private bool IsFinished;

		private TimerHandle? TimeoutHandle;

		public ChangeRoleWaiter(SelfPortraitOpState state)
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			State = state;
		}

		public UniTask<bool> StartWait()
		{
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRoleDone);
			RestartTimeout();
			return Promise.Promise;
		}

		public void RestartTimeout()
		{
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Expected Obj, but got Unknown
			if (!IsFinished)
			{
				TimerSystem.Instance.Remove(TimeoutHandle);
				TimeoutHandle = TimerSystem.Instance.Delay((TTimerAction)OnWaitTimeout, (float)(ConfigCommonParamById.GetIntConfig("WAIT_CHANGE_ROLE_TIMEOUT_MS") ?? 60000), (Stat)null, "PhotoSelfieTeamHelper.ChangeRoleWaiter", true, 1f);
			}
		}

		public void FinishWait(bool success)
		{
			if (!IsFinished)
			{
				IsFinished = true;
				TimerSystem.Instance.Remove(TimeoutHandle);
				EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRoleDone);
				Promise.SetResult(success);
			}
		}

		private void OnChangeRoleDone(EntityHandle newEntityHandle, EntityHandle? _)
		{
			if (!IsFinished)
			{
				PhotoCamera? photoCamera = PhotographController.Instance.GetPhotoCamera();
				if (photoCamera != null)
				{
					WorldEntity? entity = newEntityHandle.Entity;
					photoCamera.ChangeCharacter((entity == null) ? null : ((Entity)entity).GetComponent<CharacterActorComponent>()?.Actor);
				}
				new SettleWaiter(newEntityHandle).Start();
				FinishWait(success: true);
			}
		}

		private void OnWaitTimeout(float _)
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			if (!IsFinished)
			{
				Log.Instance.Warn((ELogModule)231, (ELogAuthor)72, "自拍切主角:等待换人超时", new ReadOnlySpan<(string, object)>(("State", (object)State)));
				PhotographController.Instance.UnmarkSelfPortraitSwitching();
				FinishWait(success: false);
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEnterSelfPortrait_003Ed__0 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ce;
				}
				int? currentRoleId = GetCurrentRoleId();
				if (!currentRoleId.HasValue || !RoleModel.Instance.IsMainRole(currentRoleId.Value))
				{
					val = SendChangeRoleRequest((SelfPortraitOpState)0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CEnterSelfPortrait_003Ed__0>(ref val, ref this);
						return;
					}
					goto IL_00ce;
				}
				Log.Instance.Info((ELogModule)231, (ELogAuthor)72, "自拍切主角:当前已是主角,跳过切换请求", new ReadOnlySpan<(string, object)>(("CurrentRoleId", (object)currentRoleId.Value)));
				PhotographController.Instance.SetSelfPortraitSwitchedRole(switched: false);
				result = true;
				goto end_IL_0007;
				IL_00ce:
				bool result2 = val.GetResult();
				PhotographController.Instance.SetSelfPortraitSwitchedRole(result2);
				result = result2;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CExitSelfPortrait_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ed;
				}
				if (!PhotographController.Instance.GetSelfPortraitSwitchedRole())
				{
					Log.Instance.Info((ELogModule)231, (ELogAuthor)72, "自拍切主角:进入时未切人,跳过退出请求", default(ReadOnlySpan<(string, object)>));
					result = true;
				}
				else
				{
					ETeamGroupType? currentGroupType = SceneTeamModel.Instance.CurrentGroupType;
					if (currentGroupType == (ETeamGroupType)6)
					{
						val = SendChangeRoleRequest((SelfPortraitOpState)1).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExitSelfPortrait_003Ed__1>(ref val, ref this);
							return;
						}
						goto IL_00ed;
					}
					Log.Instance.Info((ELogModule)231, (ELogAuthor)72, "自拍切主角:已不在自拍编队,跳过退出请求", new ReadOnlySpan<(string, object)>(("CurrentGroupType", (object)currentGroupType)));
					PhotographController.Instance.SetSelfPortraitSwitchedRole(switched: false);
					result = true;
				}
				goto end_IL_0007;
				IL_00ed:
				bool result2 = val.GetResult();
				if (result2)
				{
					PhotographController.Instance.SetSelfPortraitSwitchedRole(switched: false);
				}
				result = result2;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CSendChangeRoleRequest_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public SelfPortraitOpState state;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val3;
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)231, (ELogAuthor)72, "自拍切主角:发送状态请求", new ReadOnlySpan<(string, object)>(("State", (object)state)));
					ChangeRoleWaiter waiter = new ChangeRoleWaiter(state);
					UniTask<bool> val = waiter.StartWait();
					SelfPortraitStateRequest val2 = SelfPortraitStateRequest.Create();
					val2.State = state;
					PhotographController.Instance.MarkSelfPortraitSwitching();
					Net.Instance.Call((ERequestMessageId)29577, (IMessage)(object)val2, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
					{
						//IL_0001: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Expected Obj, but got Unknown
						//IL_0022: Unknown result type (might be due to invalid IL or missing references)
						//IL_002f: Unknown result type (might be due to invalid IL or missing references)
						SelfPortraitStateResponse val4 = (SelfPortraitStateResponse)msg;
						if (val4 == null)
						{
							PhotographController.Instance.UnmarkSelfPortraitSwitching();
							waiter.FinishWait(success: false);
						}
						else if ((int)val4.ErrCode != 0)
						{
							ErrorCodeController.Instance.OpenErrorCodeScrollingTipsView(val4.ErrCode, Array.Empty<string>());
							PhotographController.Instance.UnmarkSelfPortraitSwitching();
							waiter.FinishWait(success: false);
						}
						else
						{
							waiter.RestartTimeout();
						}
					}), 0);
					val3 = val.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSendChangeRoleRequest_003Ed__3>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val3.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	[AsyncStateMachine(typeof(_003CEnterSelfPortrait_003Ed__0))]
	public static UniTask<bool> EnterSelfPortrait()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CEnterSelfPortrait_003Ed__0 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnterSelfPortrait_003Ed__0>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CExitSelfPortrait_003Ed__1))]
	public static UniTask<bool> ExitSelfPortrait()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CExitSelfPortrait_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExitSelfPortrait_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static int? GetCurrentRoleId()
	{
		int? num = PlayerInfoModel.Instance?.GetId();
		if (!num.HasValue)
		{
			return null;
		}
		return SceneTeamModel.Instance.GetTeamPlayerData(num.Value)?.GetCurrentGroup()?.GetCurrentRole()?.RoleId;
	}

	[AsyncStateMachine(typeof(_003CSendChangeRoleRequest_003Ed__3))]
	private static UniTask<bool> SendChangeRoleRequest(SelfPortraitOpState state)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSendChangeRoleRequest_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.state = state;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSendChangeRoleRequest_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
