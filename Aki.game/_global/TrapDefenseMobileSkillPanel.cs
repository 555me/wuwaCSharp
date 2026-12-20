using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.GameMainView.TrapDefense;
using CSharpScript.Game.Module.TrapDefense;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class TrapDefenseMobileSkillPanel : TrapDefenseSkillPanelBase
{
	private static class EComponentDefine
	{
		public const int AttackOrBuild = 0;

		public const int Rotate = 1;

		public const int Explore = 2;

		public const int Run = 3;

		public const int Jump = 4;

		public const int SubAttack = 5;

		public const int Recover = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializeAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseMobileSkillPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseMobileSkillPanel trapDefenseMobileSkillPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					trapDefenseMobileSkillPanel.RecyclePriceItem = new TrapDefenseRecyclePriceItem();
					UUIItem item = trapDefenseMobileSkillPanel.GetItem(6);
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						trapDefenseMobileSkillPanel.NewAllBattleSkillItems(),
						trapDefenseMobileSkillPanel.RecyclePriceItem.CreateByResourceIdAsync("UiItem_CoinItem", item)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__7>(ref val2, ref this);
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
				trapDefenseMobileSkillPanel.RecyclePriceItem.SetUiActive(visibility: true);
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
	private struct _003CNewAllBattleSkillItems_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseMobileSkillPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseMobileSkillPanel trapDefenseMobileSkillPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[7]
					{
						trapDefenseMobileSkillPanel.NewBattleSkillItem(0, useExplore: false),
						trapDefenseMobileSkillPanel.NewBattleSkillItem(1, useExplore: false),
						trapDefenseMobileSkillPanel.NewBattleSkillItem(2, useExplore: true),
						trapDefenseMobileSkillPanel.NewBattleSkillItem(3, useExplore: false),
						trapDefenseMobileSkillPanel.NewBattleSkillItem(4, useExplore: false),
						trapDefenseMobileSkillPanel.NewBattleSkillItem(5, useExplore: false),
						trapDefenseMobileSkillPanel.NewBattleSkillItem(6, useExplore: false)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewAllBattleSkillItems_003Ed__9>(ref val2, ref this);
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

	[StaticVariableRuleIgnore]
	private static readonly string[] actionNameList = new string[7] { "塔防射击", "塔防旋转", "塔防道具", "塔防冲刺", "塔防跳跃", "塔防射击", "塔防回收机关" };

	private const string BUILD_ICON_PATH = "/Game/Aki/UI/UIResources/Common/Atlas/SkillIcon/SkillIconNor/SP_IconT62.SP_IconT62";

	protected bool IsInBuild;

	protected ETrapDefenseBuildTipsType Type;

	private TrapDefenseRecyclePriceItem? RecyclePriceItem;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003CInitializeAsync_003Ed__7))]
	public override UniTask InitializeAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnChildStart()
	{
		bool flag = RouletteModel.Instance.IsExploreRouletteOpen();
		bool curInstToLevelDataHasShop = TrapDefenseModel.Instance.GetCurInstToLevelDataHasShop();
		RefreshSkillItemActive(2, flag & curInstToLevelDataHasShop);
		((TrapDefenseBattleSkillItem)BattleSkillItemList[5]).SetIsBanLongPress(isBanLongPress: true);
	}

	[AsyncStateMachine(typeof(_003CNewAllBattleSkillItems_003Ed__9))]
	private UniTask NewAllBattleSkillItems()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewAllBattleSkillItems_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewAllBattleSkillItems_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshSkillItemActive(int index, bool active)
	{
		if (DataMap.TryGetValue(index, out TrapDefenseBattleSkillData value))
		{
			value.SetVisible(active);
		}
		BattleSkillItemList[index].RefreshVisible();
	}

	private void RefreshSkillItemEnable(int index, bool enable)
	{
		if (DataMap.TryGetValue(index, out TrapDefenseBattleSkillData value))
		{
			value.SetEnable(enable);
		}
		BattleSkillItemList[index].RefreshEnable();
	}

	public void SetRecyclePrice(int recyclePrice)
	{
		RecyclePriceItem.UpdatePrice(recyclePrice);
	}

	public void RefreshButtonByTipsType(ETrapDefenseBuildTipsType type)
	{
		Type = type;
		bool active = (Type & ETrapDefenseBuildTipsType.Recycle) > ETrapDefenseBuildTipsType.None;
		RefreshSkillItemActive(6, active);
		RefreshAttackAndRotate();
	}

	private void RefreshAttackAndRotate()
	{
		bool flag = !IsInBuild;
		bool flag2 = (Type & ETrapDefenseBuildTipsType.Build) > ETrapDefenseBuildTipsType.None && IsInBuild;
		bool active = (Type & ETrapDefenseBuildTipsType.Rotate) > ETrapDefenseBuildTipsType.None && IsInBuild;
		RefreshSkillItemActive(1, active);
		RefreshSkillItemActive(5, flag);
		RefreshSkillItemActive(0, active: true);
		RefreshSkillItemEnable(0, flag | flag2);
	}

	public void SetIsInBuild(bool isInBuild)
	{
		IsInBuild = isInBuild;
		RefreshBuildData();
		RefreshBuildIcon();
		RefreshSkillName();
		RefreshMachineCdState();
		RefreshAttackAndRotate();
	}

	private void RefreshBuildData()
	{
		if (DataMap.TryGetValue(0, out TrapDefenseBattleSkillData value))
		{
			value.SetIsBuilding(IsInBuild);
		}
		if (DataMap.TryGetValue(5, out TrapDefenseBattleSkillData value2))
		{
			value2.SetIsBuilding(IsInBuild);
		}
	}

	private void RefreshBuildIcon()
	{
		BattleSkillItem battleSkillItem = BattleSkillItemList[0];
		BattleSkillItem battleSkillItem2 = BattleSkillItemList[5];
		if (IsInBuild)
		{
			battleSkillItem?.SetSkillIcon("/Game/Aki/UI/UIResources/Common/Atlas/SkillIcon/SkillIconNor/SP_IconT62.SP_IconT62");
			return;
		}
		battleSkillItem?.RefreshSkillIcon();
		battleSkillItem2?.RefreshSkillIcon();
	}

	private void RefreshSkillName()
	{
		BattleSkillItem battleSkillItem = BattleSkillItemList[0];
		BattleSkillItem battleSkillItem2 = BattleSkillItemList[5];
		battleSkillItem?.RefreshSkillName();
		battleSkillItem2?.RefreshSkillName();
	}

	protected override string[] GetActionNameList()
	{
		return actionNameList;
	}

	public void RefreshMachineCdState()
	{
		TrapDefenseBattleSkillItem trapDefenseBattleSkillItem = BattleSkillItemList[0] as TrapDefenseBattleSkillItem;
		TrapDefenseBattleSkillItem trapDefenseBattleSkillItem2 = BattleSkillItemList[5] as TrapDefenseBattleSkillItem;
		if (trapDefenseBattleSkillItem != null && trapDefenseBattleSkillItem2 != null)
		{
			if (IsInBuild)
			{
				trapDefenseBattleSkillItem.ResetSkillCoolDown();
				trapDefenseBattleSkillItem2.ResetSkillCoolDown();
			}
			else
			{
				trapDefenseBattleSkillItem.RefreshTrapDefenseSkillCoolDown();
				trapDefenseBattleSkillItem2.RefreshTrapDefenseSkillCoolDown();
			}
		}
	}
}
