using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.SkillButtonUi;
using CSharpScript.Game.Module.TrapDefense;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public abstract class TrapDefenseSkillPanelBase : BattleChildViewPanel
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CNewBattleSkillItem_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool useExplore;

		public TrapDefenseSkillPanelBase _003C_003E4__this;

		public AActor rootActor;

		public int inputIndex;

		private Awaiter<TrapDefenseBattleSkillExploreItem?> _003C_003Eu__1;

		private Awaiter<TrapDefenseBattleSkillItem?> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseSkillPanelBase trapDefenseSkillPanelBase = _003C_003E4__this;
			try
			{
				Awaiter<TrapDefenseBattleSkillExploreItem> val;
				BattleSkillItem result;
				if (num != 0)
				{
					Awaiter<TrapDefenseBattleSkillItem> val2;
					if (num != 1)
					{
						if (useExplore)
						{
							val = trapDefenseSkillPanelBase.NewStaticChildViewAsync<TrapDefenseBattleSkillExploreItem>(rootActor, inputIndex).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<TrapDefenseBattleSkillExploreItem>, _003CNewBattleSkillItem_003Ed__16>(ref val, ref this);
								return;
							}
							goto IL_0089;
						}
						val2 = trapDefenseSkillPanelBase.NewStaticChildViewAsync<TrapDefenseBattleSkillItem>(rootActor, inputIndex).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<TrapDefenseBattleSkillItem>, _003CNewBattleSkillItem_003Ed__16>(ref val2, ref this);
							return;
						}
					}
					else
					{
						val2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
					}
					result = val2.GetResult();
					goto IL_0104;
				}
				val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_0089;
				IL_0089:
				result = val.GetResult();
				goto IL_0104;
				IL_0104:
				trapDefenseSkillPanelBase.BattleSkillItemList.Add(result);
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

	protected readonly List<BattleSkillItem> BattleSkillItemList = new List<BattleSkillItem>();

	protected Dictionary<int, TrapDefenseBattleSkillData> DataMap = new Dictionary<int, TrapDefenseBattleSkillData>();

	protected override void OnStart()
	{
		RefreshAllBattleSkillItems();
		OnChildStart();
	}

	protected override void OnAfterShow()
	{
		foreach (BattleSkillItem battleSkillItem in BattleSkillItemList)
		{
			battleSkillItem.RefreshEnable(bForce: true);
		}
	}

	protected override void OnShowBattleChildViewPanel(bool isFirst)
	{
		foreach (BattleSkillItem battleSkillItem in BattleSkillItemList)
		{
			battleSkillItem.RefreshSkillCoolDownOnShow();
		}
	}

	protected override void OnHideBattleChildViewPanel()
	{
		foreach (BattleSkillItem battleSkillItem in BattleSkillItemList)
		{
			if (battleSkillItem.IsShowOrShowing)
			{
				battleSkillItem.TryReleaseButton();
			}
		}
	}

	public override void OnTickBattleChildViewPanel(float delta)
	{
		if (!Visible)
		{
			return;
		}
		foreach (BattleSkillItem battleSkillItem in BattleSkillItemList)
		{
			battleSkillItem.Tick(delta);
		}
	}

	protected override void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.TriggerUiTimeDilation, (Action)OnChangedTimeScale);
		EventSystem.Instance.Add(EEventName.PauseGame, (Delegate)new Action<int>(OnPauseGame));
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonSkillIdRefresh, OnSkillButtonSkillIdRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonCdRefresh, OnSkillButtonCdRefresh);
	}

	protected override void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.TriggerUiTimeDilation, (Action)OnChangedTimeScale);
		EventSystem.Instance.Remove(EEventName.PauseGame, (Delegate)new Action<int>(OnPauseGame));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonSkillIdRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonSkillIdRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonCdRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonCdRefresh));
	}

	private void OnChangedTimeScale()
	{
		foreach (BattleSkillItem battleSkillItem in BattleSkillItemList)
		{
			battleSkillItem.RefreshTimeDilation();
		}
	}

	private void OnPauseGame(int flag)
	{
		foreach (BattleSkillItem battleSkillItem in BattleSkillItemList)
		{
			battleSkillItem.PauseGame(flag);
		}
	}

	private void OnSkillButtonSkillIdRefresh(ESkillButtonType buttonType)
	{
		RefreshSkillItemByButtonType(buttonType);
	}

	private void OnSkillButtonCdRefresh(ESkillButtonType buttonType)
	{
		RefreshSkillItemByButtonType(buttonType);
	}

	private void RefreshAllBattleSkillItems()
	{
		string[] actionNameList = GetActionNameList();
		for (int i = 0; i < actionNameList.Length; i++)
		{
			string actionName = actionNameList[i];
			BattleSkillItem battleSkillItem = BattleSkillItemList[i];
			TrapDefenseBattleSkillData skillData = TrapDefenseModel.Instance.BattleData.GetSkillData(actionName);
			battleSkillItem.Refresh(skillData);
			DataMap[i] = skillData;
		}
	}

	private void RefreshSkillItemByButtonType(ESkillButtonType buttonType)
	{
		string[] actionNameList = GetActionNameList();
		foreach (TrapDefenseBattleSkillData value in DataMap.Values)
		{
			if (value.GetButtonType() == buttonType)
			{
				int num = Array.IndexOf(actionNameList, value.GetActionName());
				if (num >= 0)
				{
					BattleSkillItemList[num].Refresh(value);
				}
			}
		}
	}

	protected UniTask NewBattleSkillItem(int index, bool useExplore)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		return NewBattleSkillItem(((UActorComponent)GetItem(index)).GetOwner(), index, useExplore);
	}

	[AsyncStateMachine(typeof(_003CNewBattleSkillItem_003Ed__16))]
	private UniTask NewBattleSkillItem(AActor rootActor, int inputIndex, bool useExplore)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CNewBattleSkillItem_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.rootActor = rootActor;
		obj.inputIndex = inputIndex;
		obj.useExplore = useExplore;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewBattleSkillItem_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected abstract string[] GetActionNameList();

	protected virtual void OnChildStart()
	{
	}
}
