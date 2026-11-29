using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardDetail;

public class CardDetailItem : UiPanelBase
{
	private static class EComponents
	{
		public const int NameText = 0;

		public const int AttributeLayout = 1;

		public const int AttributeItem = 2;

		public const int CardDescTitleItem = 3;

		public const int CardDescItem = 4;

		public const int CardDescText = 5;

		public const int FactorDescLayout = 6;

		public const int FactorDescItem = 7;

		public const int FactorTitleItem = 8;

		public const int BgDescText = 9;

		public const int BgDescRootItem = 10;

		public const int TaskTitleItem = 11;

		public const int TaskTitleText = 12;

		public const int TaskDescLayout = 13;

		public const int TaskDescItem = 14;

		public const int ActiveSkillItem = 15;

		public const int PassiveSkillItem = 16;

		public const int LockItem = 17;

		public const int DurationItem = 18;

		public const int RemainRoundItem = 19;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitActiveSkillItem_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CardDetailItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CardDetailItem cardDetailItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					cardDetailItem.ActiveSkillItem = new CardDetailActiveSkillItem();
					UniTask val = cardDetailItem.ActiveSkillItem.CreateThenShowByActorAsync(((UActorComponent)cardDetailItem.GetItem(15)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitActiveSkillItem_003Ed__11>(ref val2, ref this);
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
	private struct _003CInitDurationItem_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CardDetailItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CardDetailItem cardDetailItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					cardDetailItem.DurationItem = new CardDetailDurationItem();
					UniTask val = cardDetailItem.DurationItem.CreateThenShowByActorAsync(((UActorComponent)cardDetailItem.GetItem(18)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitDurationItem_003Ed__14>(ref val2, ref this);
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
	private struct _003CInitLockItem_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CardDetailItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CardDetailItem cardDetailItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					cardDetailItem.LockItem = new CardDetailLockItem();
					UniTask val = cardDetailItem.LockItem.CreateThenShowByActorAsync(((UActorComponent)cardDetailItem.GetItem(17)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitLockItem_003Ed__13>(ref val2, ref this);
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
	private struct _003CInitPassiveSkillItem_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CardDetailItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CardDetailItem cardDetailItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					cardDetailItem.PassiveSkillItem = new CardDetailPassiveSkillItem();
					UniTask val = cardDetailItem.PassiveSkillItem.CreateThenShowByActorAsync(((UActorComponent)cardDetailItem.GetItem(16)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitPassiveSkillItem_003Ed__12>(ref val2, ref this);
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
	private struct _003CInitRemainRoundItem_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CardDetailItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CardDetailItem cardDetailItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					cardDetailItem.RemainRoundItem = new CardDetailRemainRoundItem();
					UniTask val = cardDetailItem.RemainRoundItem.CreateThenShowByActorAsync(((UActorComponent)cardDetailItem.GetItem(19)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRemainRoundItem_003Ed__15>(ref val2, ref this);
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
	private struct _003CInitTaskItem_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CardDetailItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CardDetailItem cardDetailItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					cardDetailItem.TaskDescItem = new CardDetailTaskDescItem();
					UniTask val = cardDetailItem.TaskDescItem.CreateThenShowByActorAsync(((UActorComponent)cardDetailItem.GetItem(14)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitTaskItem_003Ed__10>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CardDetailItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CardDetailItem cardDetailItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[6]
					{
						cardDetailItem.InitTaskItem(),
						cardDetailItem.InitActiveSkillItem(),
						cardDetailItem.InitPassiveSkillItem(),
						cardDetailItem.InitLockItem(),
						cardDetailItem.InitDurationItem(),
						cardDetailItem.InitRemainRoundItem()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val2, ref this);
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

	private CardDetailItemData Data;

	private CardDetailAttributeLayoutItem AttributeLayout;

	private CardDetailFactorDescLayoutItem FactorDescLayout;

	private CardDetailTaskDescItem TaskDescItem;

	private CardDetailActiveSkillItem ActiveSkillItem;

	private CardDetailPassiveSkillItem PassiveSkillItem;

	private CardDetailLockItem LockItem;

	private CardDetailDurationItem DurationItem;

	private CardDetailRemainRoundItem RemainRoundItem;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIMultiTemplateLayout)),
			(2, typeof(UUIItem)),
			(6, typeof(UUILayoutBase)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIText)),
			(13, typeof(UUILayoutBase)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIItem)),
			(19, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003CInitTaskItem_003Ed__10))]
	private UniTask InitTaskItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitTaskItem_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitTaskItem_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitActiveSkillItem_003Ed__11))]
	private UniTask InitActiveSkillItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitActiveSkillItem_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitActiveSkillItem_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitPassiveSkillItem_003Ed__12))]
	private UniTask InitPassiveSkillItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitPassiveSkillItem_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitPassiveSkillItem_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitLockItem_003Ed__13))]
	private UniTask InitLockItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitLockItem_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitLockItem_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitDurationItem_003Ed__14))]
	private UniTask InitDurationItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitDurationItem_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitDurationItem_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitRemainRoundItem_003Ed__15))]
	private UniTask InitRemainRoundItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRemainRoundItem_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRemainRoundItem_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__16))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		AttributeLayout = new CardDetailAttributeLayoutItem((UUILayoutBase)(object)GetMultiTemplateLayout(1), GetItem(2));
		FactorDescLayout = new CardDetailFactorDescLayoutItem(GetLayoutBase(6), GetItem(7));
		GetItem(19).SetUIActive(false);
	}

	public void Refresh(CardDetailItemData data)
	{
		Data = data;
		RefreshName();
		RefreshAttributeLayout(data.AttributeData);
		RefreshCardDesc(data.CardDescriptionData);
		RefreshFactorDescLayout(data.FactorDataList);
		RefreshBgDescription();
		RefreshTask(data.TaskData);
		RefreshActiveSkill(data.ActiveSkillData);
		RefreshPassiveSkill(data.PassiveSkillData);
		RefreshLock(data.LockData);
		RefreshDuration(data.DurationData);
		RefreshRemainRound(data.RemainRoundData);
	}

	public void RefreshName()
	{
		if (Data != null)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), Data.Name);
		}
	}

	public void RefreshAttributeLayout(ICardAttributeData attributeData)
	{
		if (attributeData == null)
		{
			AttributeLayout?.SetLayoutActive(active: false);
			return;
		}
		CardDetailAttributeItemData item = new CardDetailAttributeItemData
		{
			AttributeName = "PhantomBattle_1001",
			AttributeValue = attributeData.Cost,
			IsHighLight = true
		};
		CardDetailAttributeItemData item2 = new CardDetailAttributeItemData
		{
			AttributeName = "PhantomBattle_1002",
			AttributeValue = attributeData.Attack,
			IsHighLight = false
		};
		CardDetailAttributeItemData item3 = new CardDetailAttributeItemData
		{
			AttributeName = "PhantomBattle_1003",
			AttributeValue = attributeData.Life,
			IsHighLight = false
		};
		List<CardDetailAttributeItemData> dataList = new List<CardDetailAttributeItemData> { item, item2, item3 };
		AttributeLayout?.SetLayoutActive(active: true);
		AttributeLayout?.Refresh(dataList);
	}

	public void RefreshCardDesc(ICardDescriptionData cardDescriptionData)
	{
		if (cardDescriptionData == null)
		{
			GetItem(3).SetUIActive(false);
			GetItem(4).SetUIActive(false);
		}
		else
		{
			GetItem(3).SetUIActive(true);
			GetItem(4).SetUIActive(true);
			LguiUtil.Instance.SetLocalTextNew(GetText(5), cardDescriptionData.Description, cardDescriptionData.DescriptionParams.ToArray());
		}
	}

	public void RefreshFactorDescLayout(List<CardDetailFactorDescItemData> factorDataList)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (factorDataList == null)
		{
			FactorDescLayout?.SetLayoutActive(active: false);
			GetItem(8).SetUIActive(false);
			return;
		}
		bool flag = factorDataList.Count > 0;
		GetItem(8).SetUIActive(flag);
		((ULGUIBehaviour)GetLayoutBase(6)).RootUIComp.Get().SetUIActive(flag);
		if (flag)
		{
			FactorDescLayout?.SetLayoutActive(active: true);
			FactorDescLayout?.Refresh(factorDataList);
		}
	}

	public void RefreshBgDescription()
	{
		if (Data != null)
		{
			string bgDescription = Data.BgDescription;
			if (bgDescription != null && !StringUtils.IsBlank(bgDescription))
			{
				GetItem(10).SetUIActive(true);
				LguiUtil.Instance.SetLocalTextNew(GetText(9), bgDescription);
			}
			else
			{
				GetItem(10).SetUIActive(false);
			}
		}
	}

	private void RefreshTask(ICardDetailTaskData taskData)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (taskData == null)
		{
			GetItem(11).SetUIActive(false);
			((ULGUIBehaviour)GetLayoutBase(13)).RootUIComp.Get().SetUIActive(false);
			return;
		}
		GetItem(11).SetUIActive(true);
		((ULGUIBehaviour)GetLayoutBase(13)).RootUIComp.Get().SetUIActive(true);
		LguiUtil.Instance.SetLocalTextNew(GetText(12), "PhantomBattle_1081");
		TaskDescItem?.Refresh(taskData);
	}

	private void RefreshActiveSkill(ICardDetailActiveSkillData activeSkillData)
	{
		if (activeSkillData == null)
		{
			GetItem(15).SetUIActive(false);
			return;
		}
		GetItem(15).SetUIActive(true);
		ActiveSkillItem?.Refresh(activeSkillData);
	}

	private void RefreshPassiveSkill(ICardDetailPassiveSkillData passiveSkillData)
	{
		if (passiveSkillData == null)
		{
			GetItem(16).SetUIActive(false);
			return;
		}
		GetItem(16).SetUIActive(true);
		PassiveSkillItem?.Refresh(passiveSkillData);
	}

	private void RefreshLock(ICardDetailLockData lockData)
	{
		if (lockData == null)
		{
			GetItem(17).SetUIActive(false);
			return;
		}
		GetItem(17).SetUIActive(true);
		LockItem?.Refresh(lockData);
	}

	private void RefreshDuration(ICardDetailDurationData durationData)
	{
		if (durationData == null)
		{
			GetItem(18).SetUIActive(false);
			return;
		}
		GetItem(18).SetUIActive(true);
		DurationItem?.Refresh(durationData);
	}

	private void RefreshRemainRound(ICardDetailRemainRoundData remainRoundData)
	{
		if (remainRoundData == null)
		{
			GetItem(19).SetUIActive(false);
			return;
		}
		GetItem(19).SetUIActive(true);
		RemainRoundItem?.Refresh(remainRoundData);
	}

	public override UUIItem[] GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams == null || configParams.Length == 0)
		{
			return null;
		}
		switch (configParams[0])
		{
		case "CardEffect":
			return FactorDescLayout?.GetGuideUiItemAndUiItemForShowEx(configParams);
		case "CardAttr":
		{
			UUIMultiTemplateLayout? multiTemplateLayout = GetMultiTemplateLayout(1);
			UUIItem val2 = ((multiTemplateLayout != null) ? ((ULGUIBehaviour)multiTemplateLayout).GetRootComponent() : null);
			if (val2 == null)
			{
				return null;
			}
			return new UUIItem[2] { val2, val2 };
		}
		case "Task":
		{
			UUIItem val = TaskDescItem?.GetRootItem();
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		default:
			return null;
		}
	}
}
