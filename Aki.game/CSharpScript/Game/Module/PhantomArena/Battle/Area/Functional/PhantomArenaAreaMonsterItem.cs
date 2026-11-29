using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.PhantomArena.Battle.Card;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Area.Functional;

public class PhantomArenaAreaMonsterItem : PhantomArenaAreaItemBase
{
	private static class EComponentDefine
	{
		public const int UseItem = 0;

		public const int CardRootItem = 1;

		public const int BgTexture = 2;

		public const int ContentItem = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSetBuffDownActive_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaAreaMonsterItem _003C_003E4__this;

		public bool isActive;

		private PhantomArenaCardShowComponent _003Ccomponent_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaAreaMonsterItem phantomArenaAreaMonsterItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (phantomArenaAreaMonsterItem.BuffDown != null)
					{
						goto IL_00d0;
					}
					phantomArenaAreaMonsterItem.BuffDown = new PhantomArenaCardComponentLogic();
					_003Ccomponent_003E5__2 = new PhantomArenaCardShowComponent();
					string resourceId = (PhantomArenaBattleModel.Instance.IsOldBvb ? "PnlStateBuffDown" : "PnlStateBuffDown_New");
					UniTask val = _003Ccomponent_003E5__2.CreateByResourceIdAsync(resourceId, phantomArenaAreaMonsterItem.GetItem(3));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetBuffDownActive_003Ed__11>(ref val2, ref this);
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
				phantomArenaAreaMonsterItem.BuffDown.SetCardShowComponent(_003Ccomponent_003E5__2);
				_003Ccomponent_003E5__2 = null;
				goto IL_00d0;
				IL_00d0:
				phantomArenaAreaMonsterItem.BuffDown.SetActive(isActive);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSetBuffUpActive_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaAreaMonsterItem _003C_003E4__this;

		public bool isActive;

		private PhantomArenaCardShowComponent _003Ccomponent_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaAreaMonsterItem phantomArenaAreaMonsterItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (phantomArenaAreaMonsterItem.BuffUp != null)
					{
						goto IL_00d0;
					}
					phantomArenaAreaMonsterItem.BuffUp = new PhantomArenaCardComponentLogic();
					_003Ccomponent_003E5__2 = new PhantomArenaCardShowComponent();
					string resourceId = (PhantomArenaBattleModel.Instance.IsOldBvb ? "PnlStateBuffUp" : "PnlStateBuffUp_New");
					UniTask val = _003Ccomponent_003E5__2.CreateByResourceIdAsync(resourceId, phantomArenaAreaMonsterItem.GetItem(3));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetBuffUpActive_003Ed__10>(ref val2, ref this);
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
				phantomArenaAreaMonsterItem.BuffUp.SetCardShowComponent(_003Ccomponent_003E5__2);
				_003Ccomponent_003E5__2 = null;
				goto IL_00d0;
				IL_00d0:
				phantomArenaAreaMonsterItem.BuffUp.SetActive(isActive);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSetEvolveActive_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaAreaMonsterItem _003C_003E4__this;

		public bool isActive;

		private PhantomArenaCardShowComponent _003Ccomponent_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaAreaMonsterItem phantomArenaAreaMonsterItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (phantomArenaAreaMonsterItem.Evolve != null)
					{
						goto IL_00b7;
					}
					phantomArenaAreaMonsterItem.Evolve = new PhantomArenaCardComponentLogic();
					_003Ccomponent_003E5__2 = new PhantomArenaCardShowComponent();
					UniTask val = _003Ccomponent_003E5__2.CreateByResourceIdAsync("PnlStateEat", phantomArenaAreaMonsterItem.GetItem(3));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetEvolveActive_003Ed__12>(ref val2, ref this);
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
				phantomArenaAreaMonsterItem.Evolve.SetCardShowComponent(_003Ccomponent_003E5__2);
				_003Ccomponent_003E5__2 = null;
				goto IL_00b7;
				IL_00b7:
				phantomArenaAreaMonsterItem.Evolve.SetActive(isActive);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSetIncreaseActive_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaAreaMonsterItem _003C_003E4__this;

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
			PhantomArenaAreaMonsterItem phantomArenaAreaMonsterItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (phantomArenaAreaMonsterItem.UseSkill != null)
					{
						goto IL_00c3;
					}
					phantomArenaAreaMonsterItem.UseSkill = new PhantomArenaCardComponentLogic();
					phantomArenaAreaMonsterItem.UseSkill.IsNeedAutoHide = false;
					_003Ccomponent_003E5__2 = new PhantomArenaCardShowComponent();
					UniTask val = _003Ccomponent_003E5__2.CreateByResourceIdAsync("PnlStateIncrease", phantomArenaAreaMonsterItem.GetItem(3));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetIncreaseActive_003Ed__13>(ref val2, ref this);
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
				phantomArenaAreaMonsterItem.UseSkill.SetCardShowComponent(_003Ccomponent_003E5__2);
				_003Ccomponent_003E5__2 = null;
				goto IL_00c3;
				IL_00c3:
				phantomArenaAreaMonsterItem.UseSkill.SetActive(isActive);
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

	private PhantomArenaCardComponentLogic BuffUp;

	private PhantomArenaCardComponentLogic BuffDown;

	private PhantomArenaCardComponentLogic Evolve;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem))
		};
	}

	public override void Refresh(PhantomArenaCard card)
	{
	}

	public override void SetHoverStateActive(bool value)
	{
		GetItem(2).SetUIActive(value);
	}

	public override void SetCanUseStateActive(bool value)
	{
		GetItem(0).SetUIActive(value);
	}

	public UUIItem GetCardRootItem()
	{
		return GetItem(1);
	}

	[AsyncStateMachine(typeof(_003CSetBuffUpActive_003Ed__10))]
	public UniTask SetBuffUpActive(bool isActive)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSetBuffUpActive_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isActive = isActive;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetBuffUpActive_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSetBuffDownActive_003Ed__11))]
	public UniTask SetBuffDownActive(bool isActive)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSetBuffDownActive_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isActive = isActive;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetBuffDownActive_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSetEvolveActive_003Ed__12))]
	public UniTask SetEvolveActive(bool isActive)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSetEvolveActive_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isActive = isActive;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetEvolveActive_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSetIncreaseActive_003Ed__13))]
	public UniTask SetIncreaseActive(bool isActive)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSetIncreaseActive_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isActive = isActive;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetIncreaseActive_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
