using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.Kurotato;
using CSharpScript.Game.Module.SkillButtonUi;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class KurotatoSkillPanel : BattleChildViewPanel
{
	private static class EComponentDefine
	{
		public const int Dodge = 0;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializeAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoSkillPanel _003C_003E4__this;

		private Awaiter<BattleSkillItem?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoSkillPanel kurotatoSkillPanel = _003C_003E4__this;
			try
			{
				Awaiter<BattleSkillItem> val;
				if (num != 0)
				{
					val = kurotatoSkillPanel.NewStaticChildViewAsync<BattleSkillItem>(((UActorComponent)kurotatoSkillPanel.GetItem(0)).GetOwner()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BattleSkillItem>, _003CInitializeAsync_003Ed__3>(ref val, ref this);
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
				kurotatoSkillPanel.DodgeSkillItem = result;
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

	protected BattleSkillItem? DodgeSkillItem;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIItem)) };
	}

	[AsyncStateMachine(typeof(_003CInitializeAsync_003Ed__3))]
	public override UniTask InitializeAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		KurotatoModel.Instance.BattleData.InitBattleSkillData();
		RefreshDodgeSkillItem();
	}

	private void RefreshDodgeSkillItem()
	{
		DodgeSkillItem.Refresh(KurotatoModel.Instance.BattleData.GetBattleSkillData("闪避"));
	}

	protected override void OnHideBattleChildViewPanel()
	{
		DodgeSkillItem.TryReleaseButton();
	}

	public override void OnTickBattleChildViewPanel(float delta)
	{
		if (Visible)
		{
			DodgeSkillItem.Tick(delta);
		}
	}

	protected override void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.TriggerUiTimeDilation, (Action)OnChangedTimeScale);
		EventSystem.Instance.Add<int>(EEventName.PauseGame, OnPauseGame);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonCdRefresh, OnSkillButtonCdRefresh);
	}

	protected override void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.TriggerUiTimeDilation, (Action)OnChangedTimeScale);
		EventSystem.Instance.Remove<int>(EEventName.PauseGame, OnPauseGame);
		EventSystem.Instance.Remove<ESkillButtonType>(EEventName.OnSkillButtonCdRefresh, OnSkillButtonCdRefresh);
	}

	private void OnChangedTimeScale()
	{
		DodgeSkillItem.RefreshTimeDilation();
	}

	private void OnPauseGame(int flag)
	{
		DodgeSkillItem.PauseGame(flag);
	}

	private void OnSkillButtonCdRefresh(ESkillButtonType buttonType)
	{
		if (buttonType == ESkillButtonType.闪避)
		{
			DodgeSkillItem.RefreshSkillCoolDown();
		}
	}
}
