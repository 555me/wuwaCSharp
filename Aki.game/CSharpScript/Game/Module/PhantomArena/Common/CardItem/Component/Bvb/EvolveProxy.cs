using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardItem.Component.Bvb;

public class EvolveProxy
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateEffectItem_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string resourceId;

		public UUIItem attachItem;

		public EvolveProxy _003C_003E4__this;

		private EvolveItem _003CevolveItem_003E5__2;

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
			EvolveProxy evolveProxy = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CevolveItem_003E5__2 = new EvolveItem();
					UniTask val = _003CevolveItem_003E5__2.CreateByResourceIdAsync(resourceId, attachItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateEffectItem_003Ed__2>(ref val2, ref this);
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
				evolveProxy.EffectItem = _003CevolveItem_003E5__2;
				evolveProxy.SetEvolveNum(evolveProxy.EvolveNum);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CevolveItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CevolveItem_003E5__2 = null;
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

	protected EvolveItem EffectItem;

	protected int EvolveNum;

	[AsyncStateMachine(typeof(_003CCreateEffectItem_003Ed__2))]
	public UniTask CreateEffectItem(string resourceId, UUIItem attachItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateEffectItem_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.resourceId = resourceId;
		obj.attachItem = attachItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateEffectItem_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetEvolveNum(int evolveNum)
	{
		EvolveNum = evolveNum;
		if (EffectItem != null)
		{
			EffectItem?.SetActive(EvolveNum != 0);
			EffectItem?.SetEffectActive(EvolveNum > 1);
		}
	}
}
