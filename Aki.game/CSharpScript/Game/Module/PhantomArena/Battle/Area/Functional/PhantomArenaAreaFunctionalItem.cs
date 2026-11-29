using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.PhantomArena.Battle.Card;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Area.Functional;

public class PhantomArenaAreaFunctionalItem : PhantomArenaAreaItemBase
{
	private static class EComponentDefine
	{
		public const int BgTexture = 0;

		public const int CardRootItem = 1;

		public const int ContentItem = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSetIncreaseActive_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaAreaFunctionalItem _003C_003E4__this;

		public bool isActive;

		private PhantomArenaCardShowComponent _003Ccomponent_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaAreaFunctionalItem phantomArenaAreaFunctionalItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (phantomArenaAreaFunctionalItem.UseSkill != null)
					{
						goto IL_00c3;
					}
					phantomArenaAreaFunctionalItem.UseSkill = new PhantomArenaCardComponentLogic();
					phantomArenaAreaFunctionalItem.UseSkill.IsNeedAutoHide = false;
					_003Ccomponent_003E5__2 = new PhantomArenaCardShowComponent();
					UniTask val = _003Ccomponent_003E5__2.CreateByResourceIdAsync("PnlStateIncrease", phantomArenaAreaFunctionalItem.GetItem(2));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetIncreaseActive_003Ed__10>(ref val2, ref this);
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
				phantomArenaAreaFunctionalItem.UseSkill.SetCardShowComponent(_003Ccomponent_003E5__2);
				_003Ccomponent_003E5__2 = null;
				goto IL_00c3;
				IL_00c3:
				phantomArenaAreaFunctionalItem.UseSkill.SetActive(isActive);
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

	private PhantomArenaCardComponentLogic UseSkill;

	protected UiSequencePlayer Sequence;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem))
		};
	}

	protected override void OnStartImplement()
	{
		Sequence = new UiSequencePlayer(RootItem);
		Sequence.BindOnEndSequenceEvent(OnEndSequenceEvent);
	}

	protected override void OnBeforeDestroy()
	{
		Sequence.Clear();
	}

	private void OnEndSequenceEvent(string sequenceName)
	{
		if (sequenceName == "Close".ToString())
		{
			((UUIItem)GetSprite(0)).SetUIActive(false);
		}
	}

	public override void Refresh(PhantomArenaCard card)
	{
	}

	public override void SetHoverStateActive(bool value)
	{
	}

	public override void SetCanUseStateActive(bool value)
	{
		Sequence.StopPrevSequence(needEvent: false, toLastFrame: true);
		if (value)
		{
			((UUIItem)GetSprite(0)).SetUIActive(true);
			Sequence.PlaySequence("Start");
		}
		else
		{
			Sequence.PlaySequence("Close");
		}
	}

	[AsyncStateMachine(typeof(_003CSetIncreaseActive_003Ed__10))]
	public UniTask SetIncreaseActive(bool isActive)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSetIncreaseActive_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isActive = isActive;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetIncreaseActive_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public UUIItem GetCardRootItem()
	{
		return GetItem(1);
	}
}
