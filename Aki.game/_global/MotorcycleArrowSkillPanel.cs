using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.SkillButtonUi;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MotorcycleArrowSkillPanel : BattleChildViewPanel
{
	private static class EComponentDefine
	{
		public const int Skill = 0;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializeAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleArrowSkillPanel _003C_003E4__this;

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
			MotorcycleArrowSkillPanel motorcycleArrowSkillPanel = _003C_003E4__this;
			try
			{
				Awaiter<BattleSkillItem> val;
				if (num != 0)
				{
					val = motorcycleArrowSkillPanel.NewStaticChildViewAsync<BattleSkillItem>(((UActorComponent)motorcycleArrowSkillPanel.GetItem(0)).GetOwner()).GetAwaiter();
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
				motorcycleArrowSkillPanel.ActiveSkillItem = result;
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

	protected MotorcycleArrowBattleSkillData? SkillData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIItem)) };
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

	protected override void OnShowBattleChildViewPanel(bool isFirst)
	{
		ActiveSkillItem.RefreshSkillCoolDownOnShow();
	}

	protected override void OnHideBattleChildViewPanel()
	{
		ActiveSkillItem.TryReleaseButton();
	}

	public override void OnTickBattleChildViewPanel(float delta)
	{
		if (Visible)
		{
			ActiveSkillItem.Tick(delta);
		}
	}

	protected override void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.TriggerUiTimeDilation, (Action)OnChangedTimeScale);
		EventSystem.Instance.Add(EEventName.PauseGame, (Delegate)new Action<int>(OnPauseGame));
		EventSystem.Instance.Add(EEventName.OnKscPlayerCreate, (Action)OnKscPlayerCreate);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonAttributeRefresh, OnSkillButtonAttributeRefresh);
		EventSystem.Instance.Add(EEventName.LevelGamePlayPrepareCountDownEnd, (Action)OnCountDownEnd);
	}

	protected override void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.TriggerUiTimeDilation, (Action)OnChangedTimeScale);
		EventSystem.Instance.Remove(EEventName.PauseGame, (Delegate)new Action<int>(OnPauseGame));
		EventSystem.Instance.Remove(EEventName.OnKscPlayerCreate, (Action)OnKscPlayerCreate);
		EventSystem.Instance.Remove(EEventName.OnSkillButtonAttributeRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonAttributeRefresh));
		EventSystem.Instance.Remove(EEventName.LevelGamePlayPrepareCountDownEnd, (Action)OnCountDownEnd);
	}

	private void OnCountDownEnd()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		MotorcycleArrowSubModel motorcycleArrowSubModel = (MotorcycleArrowSubModel)KuroSimpleCombatController.Instance.CurSubModel;
		MotorcycleArrowBattleSkillData? skillData = SkillData;
		ref Nullable levelConfig = ref motorcycleArrowSubModel.LevelConfig;
		int visible;
		if (!levelConfig.HasValue)
		{
			visible = 0;
		}
		else
		{
			MotorFightMainLevel valueOrDefault = levelConfig.GetValueOrDefault();
			visible = ((valueOrDefault.SkillEnable == 1) ? 1 : 0);
		}
		skillData.SetVisible((byte)visible != 0);
		ActiveSkillItem.RefreshVisible();
	}

	private void OnSkillButtonAttributeRefresh(ESkillButtonType buttonType)
	{
		if (buttonType == SkillData?.GetButtonType())
		{
			bool num = ActiveSkillItem?.GetSkillButtonInteractive() ?? false;
			ActiveSkillItem?.RefreshAttribute();
			bool flag = ActiveSkillItem?.GetSkillButtonInteractive() ?? false;
			if ((num != flag) & flag)
			{
				EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "OnMotorFightChargeFull");
			}
		}
	}

	private void OnKscPlayerCreate()
	{
		MotorcycleArrowSubModel motorcycleArrowSubModel = (MotorcycleArrowSubModel)KuroSimpleCombatController.Instance.CurSubModel;
		AKSC_Entity kscPlayerEntity = motorcycleArrowSubModel.KscPlayerEntity;
		SkillData = motorcycleArrowSubModel.GetMotorcycleArrowBattleSkillData();
		SkillData.InitAttrData(kscPlayerEntity);
		RefreshActiveSkillItem();
	}

	private void RefreshActiveSkillItem()
	{
		MotorcycleArrowSubModel motorcycleArrowSubModel = (MotorcycleArrowSubModel)KuroSimpleCombatController.Instance.CurSubModel;
		ActiveSkillItem.Refresh(motorcycleArrowSubModel.GetMotorcycleArrowBattleSkillData());
	}

	private void OnChangedTimeScale()
	{
		ActiveSkillItem.RefreshTimeDilation();
	}

	private void OnPauseGame(int flag)
	{
		ActiveSkillItem.PauseGame(flag);
	}

	public UUIItem[]? GetSkillGuideItem()
	{
		return ActiveSkillItem?.GetGuideItem();
	}
}
