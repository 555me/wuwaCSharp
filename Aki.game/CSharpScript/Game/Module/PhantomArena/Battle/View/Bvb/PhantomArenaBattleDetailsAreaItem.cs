using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Module.PhantomArena.Battle.View.Field;
using CSharpScript.Game.Module.PhantomArena.Battle.View.Panel;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View.Bvb;

public class PhantomArenaBattleDetailsAreaItem : UiPanelBase
{
	private class EAreaItem
	{
		public const int RoleItem = 0;

		public const int Layout = 1;

		public const int LayoutItem = 2;

		public const int SkillItem = 3;

		public const int PanelCardTips = 4;

		public const int FieldRoot = 5;

		public const int FieldItem = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBossItem_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleDetailsAreaItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleDetailsAreaItem phantomArenaBattleDetailsAreaItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaBattleDetailsAreaItem.RoleItem = new PhantomArenaBattleDetailsRoleItem();
					phantomArenaBattleDetailsAreaItem.RoleItem.RegisterViewProxy(phantomArenaBattleDetailsAreaItem.Proxy);
					UniTask val = phantomArenaBattleDetailsAreaItem.RoleItem.CreateThenShowByActorAsync(((UActorComponent)phantomArenaBattleDetailsAreaItem.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBossItem_003Ed__12>(ref val2, ref this);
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
	private struct _003CInitDetailsTipsItem_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleDetailsAreaItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleDetailsAreaItem phantomArenaBattleDetailsAreaItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaBattleDetailsAreaItem.DetailsTipsItem = new PhantomArenaBattleDetailsTips();
					UniTask val = phantomArenaBattleDetailsAreaItem.DetailsTipsItem.CreateThenShowByResourceIdAsync("PnlCardTips", phantomArenaBattleDetailsAreaItem.GetItem(4));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitDetailsTipsItem_003Ed__14>(ref val2, ref this);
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
				phantomArenaBattleDetailsAreaItem.DetailsTipsItem.SetTipsActive(EPhantomArenaBattleShowTipsType.None);
				phantomArenaBattleDetailsAreaItem.DetailsTipsItem.SetUiActive(visibility: false);
				EPhantomArenaBattleDetailsTipsShowType showType = (phantomArenaBattleDetailsAreaItem.IsOwn ? EPhantomArenaBattleDetailsTipsShowType.OwnFourCost : EPhantomArenaBattleDetailsTipsShowType.OpponentFourCost);
				EPhantomArenaBattleDetailsPositionType positionType = (phantomArenaBattleDetailsAreaItem.IsOwn ? EPhantomArenaBattleDetailsPositionType.RightBottom : EPhantomArenaBattleDetailsPositionType.LeftTop);
				PhantomArenaBattleDetailsTipsData tipsPositionByAttachItem = new PhantomArenaBattleDetailsTipsData
				{
					AttachItem = phantomArenaBattleDetailsAreaItem.GetItem(4),
					PositionType = positionType,
					ShowType = showType
				};
				phantomArenaBattleDetailsAreaItem.DetailsTipsItem.SetTipsPositionByAttachItem(tipsPositionByAttachItem);
				phantomArenaBattleDetailsAreaItem.DetailsTipsItem.SetBtnMaskCallback(phantomArenaBattleDetailsAreaItem.ClickMonsterTipsHide);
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
	private struct _003CInitFieldItem_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleDetailsAreaItem _003C_003E4__this;

		private PhantomArenaFieldData _003CfieldData_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleDetailsAreaItem phantomArenaBattleDetailsAreaItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0100;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0166;
				}
				UniTask val2;
				if (!PhantomArenaBattleModel.Instance.IsOldBvb)
				{
					_003CfieldData_003E5__2 = (phantomArenaBattleDetailsAreaItem.IsOwn ? PhantomArenaBattleModel.Instance.OwnData.FieldData : PhantomArenaBattleModel.Instance.OpponentData.FieldData);
					phantomArenaBattleDetailsAreaItem.GetItem(5).SetUIActive(true);
					phantomArenaBattleDetailsAreaItem.FieldItem = new PhantomArenaFieldItem();
					phantomArenaBattleDetailsAreaItem.FieldItem.SetInteractClickCallback(phantomArenaBattleDetailsAreaItem.FieldInteractClick);
					val2 = phantomArenaBattleDetailsAreaItem.FieldItem.CreateByActorAsync(((UActorComponent)phantomArenaBattleDetailsAreaItem.GetItem(6)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitFieldItem_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_0100;
				}
				phantomArenaBattleDetailsAreaItem.GetItem(5).SetUIActive(false);
				goto end_IL_000e;
				IL_0100:
				val.GetResult();
				val2 = phantomArenaBattleDetailsAreaItem.FieldItem.Refresh(_003CfieldData_003E5__2);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitFieldItem_003Ed__15>(ref val, ref this);
					return;
				}
				goto IL_0166;
				IL_0166:
				val.GetResult();
				phantomArenaBattleDetailsAreaItem.FieldItem.SetFieldItemActive(active: true);
				_003CfieldData_003E5__2 = null;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitMonster_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleDetailsAreaItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleDetailsAreaItem phantomArenaBattleDetailsAreaItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUILayoutBase? layoutBase = phantomArenaBattleDetailsAreaItem.GetLayoutBase(1);
					Func<PhantomArenaBattleDetailsMonsterItem> gridProxyCreateFunction = phantomArenaBattleDetailsAreaItem.InitMonsterItem;
					AActor owner = ((UActorComponent)phantomArenaBattleDetailsAreaItem.GetItem(2)).GetOwner();
					phantomArenaBattleDetailsAreaItem.Layout = new GenericLayout<PhantomArenaBattleDetailsMonsterItem, long>(layoutBase, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					UniTask val = phantomArenaBattleDetailsAreaItem.Layout.RefreshByDataAsync(phantomArenaBattleDetailsAreaItem.EntityIdList);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitMonster_003Ed__11>(ref val2, ref this);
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
	private struct _003CInitSkillItem_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleDetailsAreaItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleDetailsAreaItem phantomArenaBattleDetailsAreaItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaBattleDetailsAreaItem.SkillItem = new PhantomArenaBattleDetailsSkillItem();
					UniTask val = phantomArenaBattleDetailsAreaItem.SkillItem.CreateThenShowByActorAsync(((UActorComponent)phantomArenaBattleDetailsAreaItem.GetItem(3)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitSkillItem_003Ed__13>(ref val2, ref this);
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
				phantomArenaBattleDetailsAreaItem.SetSettlePoint(0);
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

		public PhantomArenaBattleDetailsAreaItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleDetailsAreaItem phantomArenaBattleDetailsAreaItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[5]
					{
						phantomArenaBattleDetailsAreaItem.InitSkillItem(),
						phantomArenaBattleDetailsAreaItem.InitMonster(),
						phantomArenaBattleDetailsAreaItem.InitBossItem(),
						phantomArenaBattleDetailsAreaItem.InitDetailsTipsItem(),
						phantomArenaBattleDetailsAreaItem.InitFieldItem()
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

	protected GenericLayout<PhantomArenaBattleDetailsMonsterItem, long> Layout;

	public PhantomArenaBattleDetailsRoleItem RoleItem;

	protected PhantomArenaBattleDetailsSkillItem SkillItem;

	protected PhantomArenaFieldItem FieldItem;

	protected PhantomArenaBattleDetailsViewProxy Proxy;

	public bool IsOwn;

	public List<long> EntityIdList = new List<long>();

	protected bool IsBattleEnd;

	protected PhantomArenaBattleDetailsTips DetailsTipsItem;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUILayoutBase)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003CInitMonster_003Ed__11))]
	private UniTask InitMonster()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitMonster_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitMonster_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitBossItem_003Ed__12))]
	private UniTask InitBossItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBossItem_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBossItem_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitSkillItem_003Ed__13))]
	private UniTask InitSkillItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitSkillItem_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitSkillItem_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitDetailsTipsItem_003Ed__14))]
	private UniTask InitDetailsTipsItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitDetailsTipsItem_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitDetailsTipsItem_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitFieldItem_003Ed__15))]
	private UniTask InitFieldItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitFieldItem_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitFieldItem_003Ed__15>(ref obj);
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

	private PhantomArenaBattleDetailsMonsterItem InitMonsterItem()
	{
		PhantomArenaBattleDetailsMonsterItem phantomArenaBattleDetailsMonsterItem = new PhantomArenaBattleDetailsMonsterItem();
		phantomArenaBattleDetailsMonsterItem.IsOwn = IsOwn;
		phantomArenaBattleDetailsMonsterItem.OnClickCb = OnClickMonsterItem;
		phantomArenaBattleDetailsMonsterItem.RegisterProxy(Proxy);
		return phantomArenaBattleDetailsMonsterItem;
	}

	private void FieldInteractClick(PhantomArenaFieldData fieldData, PhantomArenaFieldItem fieldItem)
	{
		DetailsTipsItem.SetUiActive(visibility: true);
		DetailsTipsItem.RefreshByCardData(fieldData.CardData);
	}

	public void RegisterProxy(PhantomArenaBattleDetailsViewProxy proxy)
	{
		Proxy = proxy;
	}

	public void SetSettlePoint(int settlePoint)
	{
		SkillItem.RefreshSettlePointText(settlePoint);
	}

	public void TickMonster(float deltaTime)
	{
		if (IsBattleEnd)
		{
			return;
		}
		foreach (PhantomArenaBattleDetailsMonsterItem layoutItem in Layout.GetLayoutItemList())
		{
			layoutItem.Tick(deltaTime);
		}
	}

	public int GetBeforeDamage()
	{
		int num = 0;
		num += SkillItem.GetDamage();
		foreach (PhantomArenaBattleDetailsMonsterItem layoutItem in Layout.GetLayoutItemList())
		{
			num += layoutItem.GetDamage();
		}
		return num;
	}

	public bool GetPhantomAlive()
	{
		int num = 0;
		foreach (PhantomArenaBattleDetailsMonsterItem layoutItem in Layout.GetLayoutItemList())
		{
			num += layoutItem.GetDamage();
		}
		return num > 0;
	}

	public void StartShowWinAnim()
	{
		IsBattleEnd = true;
		List<PhantomArenaBattleDetailsMonsterItem> layoutItemList = Layout.GetLayoutItemList();
		SkillItem.ShowWinAnim();
		foreach (PhantomArenaBattleDetailsMonsterItem item in layoutItemList)
		{
			item.ShowWinAnim();
		}
	}

	public void StartAccumulate(UCurveFloat curveX, UCurveFloat curveY, UCurveFloat curveCommon)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected Obj, but got Unknown
		List<PhantomArenaBattleDetailsMonsterItem> layoutItemList = Layout.GetLayoutItemList();
		FVectorDouble headLocation = RoleItem.GetHeadLocation();
		SkillItem?.OnAccumulateEvent((float)headLocation.X, (float)headLocation.Z, curveCommon);
		foreach (PhantomArenaBattleDetailsMonsterItem item in layoutItemList)
		{
			item.OnAccumulateEvent((float)headLocation.X, (float)headLocation.Z, curveX, curveY);
		}
		TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			RoleItem?.OnAccumulateAfterEvent();
		}), 200f, (Stat)null, (string)null, true, 1f);
	}

	public FVectorDouble GetHeadLocation()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return RoleItem.GetHeadLocation();
	}

	public void SetDamageTween(UCurveFloat curve, int damage)
	{
		RoleItem?.RefreshLifeAfterDamage(curve, damage);
	}

	public void SetHitNum(int damage)
	{
		RoleItem?.SetHitNum(damage);
	}

	private void OnClickMonsterItem(long entityId)
	{
		PhantomCardData cardDataByEntityId = PhantomArenaBattleModel.Instance.BattleData.GetCardDataByEntityId(entityId);
		DetailsTipsItem.SetUiActive(visibility: true);
		DetailsTipsItem.RefreshByCardData(cardDataByEntityId);
	}

	private void ClickMonsterTipsHide()
	{
		DetailsTipsItem.SetUiActive(visibility: false);
	}
}
