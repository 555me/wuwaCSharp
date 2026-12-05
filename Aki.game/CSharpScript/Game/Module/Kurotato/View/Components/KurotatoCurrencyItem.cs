using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.Components;

public class KurotatoCurrencyItem : CommonCurrencyItem
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoCurrencyItem _003C_003E4__this;

		public EKurotatoSystemVarType currencyType;

		public UUIItem item;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoCurrencyItem kurotatoCurrencyItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					kurotatoCurrencyItem.CurrencyType = currencyType;
					UniTask val = kurotatoCurrencyItem.CreateThenShowByResourceIdAsync("UIItem_CommonCurrencyItem", item);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__2>(ref val2, ref this);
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
				kurotatoCurrencyItem.SetButtonActive(bActive: false);
				kurotatoCurrencyItem.SetCount(KurotatoModel.Instance.BattleData.GetCurrencyCount());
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

	private EKurotatoSystemVarType? CurrencyType;

	private LevelSequencePlayer SeqPlayer;

	[AsyncStateMachine(typeof(_003CInit_003Ed__2))]
	public UniTask Init(UUIItem item, EKurotatoSystemVarType currencyType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.item = item;
		obj.currencyType = currencyType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		SeqPlayer = new LevelSequencePlayer(GetRootItem());
		base.OnStart();
	}

	public override void AddEventListener()
	{
		KurotatoModel.Instance.BattleData.BehaviorDelegate.AddTreeVarUpdateDelegate(CurrencyType.Value.ToEnumString(), OnSurvivorsCurrencyUpdate);
	}

	public override void RemoveEventListener()
	{
		KurotatoModel.Instance.BattleData.BehaviorDelegate.RemoveTreeVarUpdateDelegate(CurrencyType.Value.ToEnumString(), OnSurvivorsCurrencyUpdate);
	}

	public void OnSurvivorsCurrencyUpdate(VarDefinePb? lastVarDefine, VarDefinePb newVarDefine)
	{
		int num = (int)MathUtils.Instance.LongToNumber(newVarDefine.Int);
		SetCount(num);
		if (lastVarDefine != null)
		{
			int num2 = (int)MathUtils.Instance.LongToNumber(lastVarDefine.Int);
			if (num > num2)
			{
				SeqPlayer.PlayOrReplaySequenceByName("Acquire");
			}
			else if (num < num2)
			{
				SeqPlayer.PlayOrReplaySequenceByName("Lose");
			}
		}
	}
}
