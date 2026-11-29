using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.SkillButtonUi;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SurvivorsRogueSkillPanel : BattleChildViewPanel
{
	private static class EComponentDefine
	{
		public const int Skill = 0;

		public const int Dodge = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializeAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueSkillPanel _003C_003E4__this;

		private Awaiter<BattleSkillItem?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueSkillPanel survivorsRogueSkillPanel = _003C_003E4__this;
			try
			{
				Awaiter<BattleSkillItem> val;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00fa;
					}
					val = survivorsRogueSkillPanel.NewStaticChildViewAsync<BattleSkillItem>(((UActorComponent)survivorsRogueSkillPanel.GetItem(0)).GetOwner(), survivorsRogueSkillPanel.GetItem(0)).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BattleSkillItem>, _003CInitializeAsync_003Ed__4>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				BattleSkillItem result = val.GetResult();
				survivorsRogueSkillPanel.ActiveSkillItem = result;
				val = survivorsRogueSkillPanel.NewStaticChildViewAsync<BattleSkillItem>(((UActorComponent)survivorsRogueSkillPanel.GetItem(1)).GetOwner(), survivorsRogueSkillPanel.GetItem(1)).GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BattleSkillItem>, _003CInitializeAsync_003Ed__4>(ref val, ref this);
					return;
				}
				goto IL_00fa;
				IL_00fa:
				result = val.GetResult();
				survivorsRogueSkillPanel.DodgeSkillItem = result;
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

	protected BattleSkillItem? ActiveSkillItem;

	protected BattleSkillItem? DodgeSkillItem;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003CInitializeAsync_003Ed__4))]
	public override UniTask InitializeAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		SurvivorsRogueModel.Instance.BattleData.InitBattleSkillData();
		RefreshAllBattleSkillItems();
	}

	private void RefreshAllBattleSkillItems()
	{
		RefreshActiveSkillItem();
		RefreshDodgeSkillItem();
	}

	private void RefreshActiveSkillItem()
	{
		ActiveSkillItem.Refresh(SurvivorsRogueModel.Instance.BattleData.GetBattleSkillData("技能1"));
	}

	private void RefreshDodgeSkillItem()
	{
		DodgeSkillItem.Refresh(SurvivorsRogueModel.Instance.BattleData.GetBattleSkillData("闪避"));
	}

	protected override void OnShowBattleChildViewPanel(bool first)
	{
		ActiveSkillItem.RefreshSkillCoolDownOnShow();
	}

	protected override void OnHideBattleChildViewPanel()
	{
		ActiveSkillItem.TryReleaseButton();
		DodgeSkillItem.TryReleaseButton();
	}

	public override void OnTickBattleChildViewPanel(float delta)
	{
		if (Visible)
		{
			ActiveSkillItem.Tick(delta);
			DodgeSkillItem.Tick(delta);
		}
	}

	protected override void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.TriggerUiTimeDilation, (Action)OnChangedTimeScale);
		EventSystem.Instance.Add(EEventName.PauseGame, (Delegate)new Action<int>(OnPauseGame));
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonCdRefresh, OnSkillButtonCdRefresh);
	}

	protected override void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.TriggerUiTimeDilation, (Action)OnChangedTimeScale);
		EventSystem.Instance.Remove(EEventName.PauseGame, (Delegate)new Action<int>(OnPauseGame));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonCdRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonCdRefresh));
	}

	private void OnChangedTimeScale()
	{
		ActiveSkillItem.RefreshTimeDilation();
		DodgeSkillItem.RefreshTimeDilation();
	}

	private void OnPauseGame(int flag)
	{
		ActiveSkillItem.PauseGame(flag);
		DodgeSkillItem.PauseGame(flag);
	}

	private void OnSkillButtonCdRefresh(ESkillButtonType buttonType)
	{
		switch (buttonType)
		{
		case ESkillButtonType.技能1:
			ActiveSkillItem.RefreshSkillCoolDown();
			break;
		case ESkillButtonType.闪避:
			DodgeSkillItem.RefreshSkillCoolDown();
			break;
		}
	}
}
