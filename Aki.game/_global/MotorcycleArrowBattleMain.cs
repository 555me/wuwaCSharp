using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MotorcycleArrowBattleMain : BattleChildViewPanel
{
	private static class EComponentDefine
	{
		public const int BattleProgress = 0;

		public const int BattleHpPlayer = 1;

		public const int Score = 2;

		public const int Save = 3;

		public const int Skill = 4;

		public const int ButtonControlL = 5;

		public const int ButtonControlR = 6;

		public const int BossHp = 7;

		public const int ButtonStop = 8;

		public const int ButtonControlRoot = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleArrowBattleMain _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_025b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0260: Unknown result type (might be due to invalid IL or missing references)
			//IL_0267: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02db: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_035c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0361: Unknown result type (might be due to invalid IL or missing references)
			//IL_0368: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Unknown result type (might be due to invalid IL or missing references)
			//IL_0225: Unknown result type (might be due to invalid IL or missing references)
			//IL_0228: Unknown result type (might be due to invalid IL or missing references)
			//IL_022d: Unknown result type (might be due to invalid IL or missing references)
			//IL_029b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0241: Unknown result type (might be due to invalid IL or missing references)
			//IL_0242: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_03df: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0321: Unknown result type (might be due to invalid IL or missing references)
			//IL_0326: Unknown result type (might be due to invalid IL or missing references)
			//IL_0329: Unknown result type (might be due to invalid IL or missing references)
			//IL_032e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0342: Unknown result type (might be due to invalid IL or missing references)
			//IL_0343: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleArrowBattleMain motorcycleArrowBattleMain = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					val2 = ((BattleChildViewPanel)motorcycleArrowBattleMain).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_0087;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0087;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0103;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_017f;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01fb;
				case 4:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0276;
				case 5:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02f1;
				case 6:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0377;
					}
					IL_01fb:
					val.GetResult();
					motorcycleArrowBattleMain.BossHpItem = new MotorcycleArrowBossHpItem();
					val2 = motorcycleArrowBattleMain.BossHpItem.CreateByResourceIdAsync("UiItem_MotoBossState", motorcycleArrowBattleMain.GetItem(7));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_0276;
					IL_0087:
					val.GetResult();
					motorcycleArrowBattleMain.HpPlayerItem = new MotorcycleArrowHpPlayerItem();
					val2 = motorcycleArrowBattleMain.HpPlayerItem.CreateByActorAsync(((UActorComponent)motorcycleArrowBattleMain.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_0103;
					IL_02f1:
					val.GetResult();
					if (!Info.Instance.IsInTouch())
					{
						break;
					}
					motorcycleArrowBattleMain.MotorcycleControlPanel = new MotorcycleControlMobilePanel();
					val2 = motorcycleArrowBattleMain.MotorcycleControlPanel.CreateByResourceIdAsync("UiItem_MotorcycleControl", motorcycleArrowBattleMain.GetRootItem());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 6);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_0377;
					IL_0103:
					val.GetResult();
					motorcycleArrowBattleMain.BattleProgressItem = new MotorcycleArrowBattleProgressItem();
					val2 = motorcycleArrowBattleMain.BattleProgressItem.CreateByActorAsync(((UActorComponent)motorcycleArrowBattleMain.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_017f;
					IL_0276:
					val.GetResult();
					motorcycleArrowBattleMain.BossHpItem2 = new SimpleBossStateItem();
					val2 = motorcycleArrowBattleMain.BossHpItem2.CreateByResourceIdAsync("UiItem_BossState_Prefab", motorcycleArrowBattleMain.GetItem(7));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_02f1;
					IL_017f:
					val.GetResult();
					motorcycleArrowBattleMain.ScoreItem = new MotorcycleArrowScore();
					val2 = motorcycleArrowBattleMain.ScoreItem.CreateByActorAsync(((UActorComponent)motorcycleArrowBattleMain.GetItem(2)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_01fb;
					IL_0377:
					val.GetResult();
					break;
				}
				motorcycleArrowBattleMain.ButtonControlL = motorcycleArrowBattleMain.GetButton(5);
				motorcycleArrowBattleMain.ButtonControlR = motorcycleArrowBattleMain.GetButton(6);
				motorcycleArrowBattleMain.ButtonStop = motorcycleArrowBattleMain.GetButton(8);
				((ULGUIBehaviour)motorcycleArrowBattleMain.ButtonControlL).RootUIComp.Get().SetUIActive(false);
				((ULGUIBehaviour)motorcycleArrowBattleMain.ButtonControlR).RootUIComp.Get().SetUIActive(false);
				((ULGUIBehaviour)motorcycleArrowBattleMain.ButtonStop).RootUIComp.Get().SetUIActive(false);
				motorcycleArrowBattleMain.SaveItem = motorcycleArrowBattleMain.GetItem(3);
				motorcycleArrowBattleMain.SaveItem.SetUIActive(false);
				motorcycleArrowBattleMain.GetItem(9).SetUIActive(false);
				motorcycleArrowBattleMain.ShowSaveDuration = ConfigCommonParamById.GetIntConfig("MotorArrowLevelSaveShowDuration").GetValueOrDefault();
				motorcycleArrowBattleMain.OnAddEventListener();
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

	protected MotorcycleArrowHpPlayerItem? HpPlayerItem;

	protected MotorcycleArrowBattleProgressItem? BattleProgressItem;

	protected MotorcycleArrowScore? ScoreItem;

	protected MotorcycleArrowBossHpItem? BossHpItem;

	protected SimpleBossStateItem? BossHpItem2;

	protected UUIItem? SaveItem;

	private TimerHandle? HideSaveTimer;

	protected UUIButtonComponent? ButtonControlL;

	protected UUIButtonComponent? ButtonControlR;

	protected UUIButtonComponent? ButtonStop;

	private MotorcycleControlPanelBase? MotorcycleControlPanel;

	private int ShowSaveDuration;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (8, new Action(OnButtonStopClicked)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		OnRemoveEventListener();
		UUIItem? saveItem = SaveItem;
		if (saveItem != null)
		{
			saveItem.SetUIActive(false);
		}
		if (HideSaveTimer != null && TimerSystem.GameplayTimeInstance.Has(HideSaveTimer))
		{
			TimerSystem.GameplayTimeInstance.Remove(HideSaveTimer);
		}
	}

	protected void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.MotorArrowBossHpChange, (Delegate)new Action<FKSC_HeadHpContext>(OnMotorArrowBossHpChange));
		EventSystem.Instance.Add(EEventName.MotorArrowBossCreate, (Delegate)new Action<string>(OnMotorArrowBossCreate));
		EventSystem.Instance.Add(EEventName.LevelGamePlayPrepareCountDownEnd, (Action)OnCountDownEnd);
		EventSystem.Instance.Add(EEventName.MotorArrowSave, (Action)OnSave);
	}

	protected void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.MotorArrowBossHpChange, (Delegate)new Action<FKSC_HeadHpContext>(OnMotorArrowBossHpChange));
		EventSystem.Instance.Remove(EEventName.MotorArrowBossCreate, (Delegate)new Action<string>(OnMotorArrowBossCreate));
		EventSystem.Instance.Remove(EEventName.LevelGamePlayPrepareCountDownEnd, (Action)OnCountDownEnd);
		EventSystem.Instance.Remove(EEventName.MotorArrowSave, (Action)OnSave);
	}

	private void OnCountDownEnd()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)ButtonStop).RootUIComp.Get().SetUIActive(true);
		UniTaskExtensions.Forget<bool>(ScoreItem.ShowAsync());
		UniTaskExtensions.Forget<bool>(BattleProgressItem.ShowAsync());
		UniTaskExtensions.Forget<bool>(HpPlayerItem.ShowAsync());
		MotorcycleControlPanel?.ShowBattleVisibleChildView();
	}

	private void OnMotorArrowBossHpChange(FKSC_HeadHpContext headInfo)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)headInfo.ActionType == 2)
		{
			BossHpItem?.SetActive(visibility: false);
			BossHpItem2?.SetActive(visibility: false);
			return;
		}
		MotorcycleArrowBossHpItem? bossHpItem = BossHpItem;
		if (bossHpItem == null || !bossHpItem.GetActive())
		{
			BossHpItem?.SetActive(visibility: true);
			BossHpItem2?.SetActive(visibility: true);
			BossHpItem?.UpdateHeadStateInfo(headInfo, isScroll: false);
			BossHpItem2?.RefreshBossInfo(headInfo);
		}
		BossHpItem?.UpdateHeadStateInfo(headInfo);
		BossHpItem2?.UpdateHeadStateInfo(headInfo);
	}

	private void OnMotorArrowBossCreate(string bossName)
	{
		BossHpItem2?.SetBossName(bossName);
	}

	public override void OnTickBattleChildViewPanel(float delta)
	{
		BattleProgressItem?.OnTick(delta);
		ScoreItem?.OnTick(delta);
		HpPlayerItem?.OnTick(delta);
		MotorcycleControlPanel?.Tick(delta);
		MotorcycleArrowBossHpItem? bossHpItem = BossHpItem;
		if (bossHpItem != null && bossHpItem.GetActive())
		{
			BossHpItem?.OnTick(delta);
			BossHpItem2?.OnTick(delta);
		}
	}

	protected override void OnStart()
	{
	}

	private void OnButtonStopClicked()
	{
		UiManager.Instance.OpenView(EUiViewName.MotorFightPauseView);
	}

	private void OnSave()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
		if (HideSaveTimer != null && TimerSystem.GameplayTimeInstance.Has(HideSaveTimer))
		{
			TimerSystem.GameplayTimeInstance.Remove(HideSaveTimer);
		}
		UUIItem? saveItem = SaveItem;
		if (saveItem != null)
		{
			saveItem.SetUIActive(true);
		}
		HideSaveTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			HideSaveTimer = null;
			UUIItem? saveItem2 = SaveItem;
			if (saveItem2 != null)
			{
				saveItem2.SetUIActive(false);
			}
		}), (float)ShowSaveDuration / 1000f, (Stat)null, (string)null, true, 1f);
	}
}
