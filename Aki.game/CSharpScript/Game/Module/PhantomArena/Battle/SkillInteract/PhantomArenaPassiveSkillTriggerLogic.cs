using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Module.PhantomArena.Battle.View;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.PhantomArena.Battle.SkillInteract;

public class PhantomArenaPassiveSkillTriggerLogic : ISkillInteractMainInterface
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecute_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaPassiveSkillTriggerLogic _003C_003E4__this;

		private Awaiter<EPhantomArenaSkillInteractExecuteResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaPassiveSkillTriggerLogic phantomArenaPassiveSkillTriggerLogic = _003C_003E4__this;
			try
			{
				Awaiter<EPhantomArenaSkillInteractExecuteResult> val;
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "触发被动技能选择", default(ReadOnlySpan<(string, object)>));
					val = PhantomArenaSkillInteractFactory.GetSkillInteract((int)phantomArenaPassiveSkillTriggerLogic.Data.InteractType).Execute(phantomArenaPassiveSkillTriggerLogic.ViewProxy, phantomArenaPassiveSkillTriggerLogic).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<EPhantomArenaSkillInteractExecuteResult>, _003CExecute_003Ed__3>(ref val, ref this);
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

	protected SkillTriggerInfo Data;

	protected PhantomArenaBattleProxy ViewProxy;

	public PhantomArenaPassiveSkillTriggerLogic(PhantomBattleSelectTargetEffectNotify notify, PhantomArenaBattleProxy viewProxy)
	{
		ViewProxy = viewProxy;
		Data = new SkillTriggerInfo
		{
			InteractType = (EPhantomArenaBuffEffectType)notify.EffectType,
			SelectFightIdList = new List<int>((IEnumerable<int>)notify.FighterUId),
			SelectNum = notify.Num,
			IsRole = false,
			IsPassive = true,
			IsFight = false,
			IsClickInteract = false,
			DataId = notify.OwnerUid
		};
	}

	[AsyncStateMachine(typeof(_003CExecute_003Ed__3))]
	public UniTask Execute()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecute_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecute_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public ISkillTriggerInfo GetData()
	{
		return Data;
	}

	public UniTask StartSkillInteract()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public void CancelSkillInteract()
	{
	}

	public void FinishSkillInteract()
	{
	}
}
