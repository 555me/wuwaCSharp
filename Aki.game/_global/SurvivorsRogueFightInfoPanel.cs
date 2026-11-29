using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SurvivorsRogueFightInfoPanel : UiPanelBase
{
	private static class EComponentDefine
	{
		public const int QuitButton = 0;

		public const int CurrencyItem = 1;

		public const int ChestItem = 2;

		public const int ComboRemainTimeBar = 3;

		public const int ComboNum = 4;

		public const int PositiveIcon = 5;

		public const int PositiveText = 6;

		public const int PositiveTip = 7;

		public const int SettingButton = 8;

		public const int ComboArea = 9;

		public const int PositiveArea = 10;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueFightInfoPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueFightInfoPanel survivorsRogueFightInfoPanel = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					val2 = ((UiPanelBase)survivorsRogueFightInfoPanel).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__28>(ref val, ref this);
						return;
					}
					goto IL_0077;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0077;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f3;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00f3:
					val.GetResult();
					survivorsRogueFightInfoPanel.ChestCollectionItem = new SurvivorsRogueCollectionItem();
					val2 = survivorsRogueFightInfoPanel.ChestCollectionItem.CreateByActorAsync(((UActorComponent)survivorsRogueFightInfoPanel.GetItem(2)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__28>(ref val, ref this);
						return;
					}
					break;
					IL_0077:
					val.GetResult();
					survivorsRogueFightInfoPanel.CurrencyCollectionItem = new SurvivorsRogueCollectionItem();
					val2 = survivorsRogueFightInfoPanel.CurrencyCollectionItem.CreateByActorAsync(((UActorComponent)survivorsRogueFightInfoPanel.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__28>(ref val, ref this);
						return;
					}
					goto IL_00f3;
				}
				val.GetResult();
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

	private const int DEFAULT_COMBO_DURATION_TIME = 5000;

	private SurvivorsRogueCollectionItem CurrencyCollectionItem;

	private LevelSequencePlayer CurrencyEfficiencyEnhancePlayer;

	private SurvivorsRogueCollectionItem ChestCollectionItem;

	private UUIItem ComboArea;

	private LevelSequencePlayer ComboPlayer;

	private UUIItem PositiveArea;

	private LevelSequencePlayer PositiveAreaPlayer;

	private UUIArtText ComboNumText;

	private UUISprite ComboRemainTimeBarSprite;

	private UUITexture PositiveIcon;

	private UUIText PositiveText;

	private UUISprite PositiveArrow;

	private float ComboDurationTimeInternal;

	private List<Action>? ComboAnimHandle;

	private float RemainTime;

	private float FreezeTime;

	private int LastComboLevelIndex;

	private bool NeedTick;

	private bool TickEnabled;

	private int CurComboNum;

	private bool CurPositiveEffectActive;

	private float ComboDurationTime
	{
		get
		{
			if (ComboDurationTimeInternal == 0f)
			{
				return 5000f;
			}
			return ComboDurationTimeInternal;
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUISprite)),
			(4, typeof(UUIArtText)),
			(5, typeof(UUITexture)),
			(6, typeof(UUIText)),
			(7, typeof(UUISprite)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnQuitButtonClicked)),
			(8, new Action(OnSettingButtonClicked))
		};
	}

	private void OnQuitButtonClicked()
	{
		SurvivorsRogueController.Instance.OpenLeaveInstanceView();
	}

	private void OnSettingButtonClicked()
	{
		UiManager.Instance.OpenView(EUiViewName.MenuView);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__28))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		ComboArea = GetItem(9);
		PositiveArea = GetItem(10);
		ComboNumText = GetArtText(4);
		ComboRemainTimeBarSprite = GetSprite(3);
		PositiveIcon = GetTexture(5);
		PositiveText = GetText(6);
		PositiveArrow = GetSprite(7);
		CurrencyEfficiencyEnhancePlayer = new LevelSequencePlayer(CurrencyCollectionItem.GetRootItem());
		CurrencyEfficiencyEnhancePlayer.BindSequenceCloseEvent((string _) =>
		{
			CurrencyEfficiencyEnhancePlayer.PlayOrReplaySequenceByName("Close");
		});
		ComboPlayer = new LevelSequencePlayer(ComboArea);
		ComboPlayer.BindSequenceCloseEvent((string sequenceName) =>
		{
			if (sequenceName == "Close")
			{
				ComboArea.SetUIActive(false);
			}
		});
		PositiveAreaPlayer = new LevelSequencePlayer(PositiveArea);
		PositiveAreaPlayer.BindSequenceCloseEvent((string sequenceName) =>
		{
			if (sequenceName == "Close")
			{
				PositiveArea.SetUIActive(false);
			}
		});
		ComboAnimHandle = new List<Action>
		{
			() =>
			{
				ComboPlayer.StopPlayingSequence();
				ComboPlayer.PlayOrReplaySequenceByName("KillNor");
			},
			() =>
			{
				ComboPlayer.StopPlayingSequence();
				ComboPlayer.PlayOrReplaySequenceByName("KillMore");
			},
			() =>
			{
				ComboPlayer.StopPlayingSequence();
				ComboPlayer.PlayOrReplaySequenceByName("KillMost");
			},
			() =>
			{
				ComboPlayer.StopPlayingSequence();
				ComboPlayer.PlayOrReplaySequenceByName("KillMost");
			}
		};
		if (ComboAnimHandle.Count != 4)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("合法数量", 4);
			buffer[1] = ("实际数量", ComboAnimHandle.Count);
			instance.Error((ELogModule)293, (ELogAuthor)80, "幸存者连杀等级配置数量不匹配", (ReadOnlySpan<(string, object)>)buffer);
		}
		ComboArea.SetUIActive(false);
		PositiveArea.SetUIActive(false);
		CurrencyCollectionItem.SetUiActive(visibility: true);
		ChestCollectionItem.SetUiActive(visibility: false);
	}

	protected override void OnBeforeShow()
	{
		SurvivorsRogueBattleData battleData = SurvivorsRogueModel.Instance.BattleData;
		RefreshCurrencyNum(battleData.GetCurrencyCount(), playSequence: false);
		RefreshChestNum(battleData.GetChestCount(), playSequence: false);
		TickEnabled = true;
	}

	protected override void OnBeforeHide()
	{
		TickEnabled = false;
	}

	public void OnTick(float delta)
	{
		if (!TickEnabled || !NeedTick)
		{
			return;
		}
		if (FreezeTime > 0f)
		{
			FreezeTime -= delta;
			Log.Instance.Info((ELogModule)293, (ELogAuthor)80, "连杀时间冻结中", new ReadOnlySpan<(string, object)>(("剩余冻结时间", (object)FreezeTime)));
			return;
		}
		RemainTime -= delta;
		if (RemainTime <= 0f)
		{
			NeedTick = false;
			SetComboRemainTimeBarPercent(0f);
			return;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("RemainTime", RemainTime);
		buffer[1] = ("ComboDurationTime", ComboDurationTime);
		buffer[2] = ("Percent", RemainTime / ComboDurationTime);
		instance.Info((ELogModule)293, (ELogAuthor)80, "连杀时间进度更新", (ReadOnlySpan<(string, object)>)buffer);
		SetComboRemainTimeBarPercent(RemainTime / ComboDurationTime);
	}

	public void ResetFightInfo()
	{
		RefreshComboNum(0);
		RefreshPositiveArea(0);
	}

	public void RefreshComboNum(int comboNum)
	{
		Log.Instance.Info((ELogModule)293, (ELogAuthor)80, "RefreshComboNum", new ReadOnlySpan<(string, object)>(("ComboNum", (object)comboNum)));
		if (comboNum == 0)
		{
			FreezeTime = 0f;
			RemainTime = 0f;
			SetComboRemainTimeBarPercent(0f);
			SetComboAreaActive(active: false, CurComboNum > 0);
			NeedTick = false;
			CurComboNum = 0;
		}
		else
		{
			ComboNumText.SetText(comboNum.ToString());
			SetComboRemainTimeBarPercent(1f);
			SetComboAreaActive(active: true, CurComboNum == 0);
			NeedTick = true;
			CurComboNum = comboNum;
		}
		UpdateComboDurationInfo(comboNum);
	}

	private void UpdateComboDurationInfo(int comboNum)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		SurvivorsRogueModel instance = SurvivorsRogueModel.Instance;
		Nullable curComboConfig = instance.CurComboConfig;
		if (!curComboConfig.HasValue)
		{
			return;
		}
		SurvivorsCombo value = curComboConfig.Value;
		int[] comboNumArray = value.GetComboNumArray();
		value = curComboConfig.Value;
		int[] comboDurationArray = value.GetComboDurationArray();
		if (comboDurationArray.Length != comboNumArray.Length || comboNumArray.Length != 4)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("连杀阈值配置数量", comboNumArray.Length);
			buffer[1] = ("连杀时间配置数量", comboDurationArray.Length);
			buffer[2] = ("合法数量", 4);
			instance2.Error((ELogModule)293, (ELogAuthor)80, "幸存者连杀等级配置数量不匹配", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		int[] comboTimerFreezeTimeCfg = instance.ComboTimerFreezeTimeCfg;
		int num = 3;
		for (int i = 0; i < num; i++)
		{
			if (comboNum >= comboNumArray[i] && comboNum < comboNumArray[i + 1])
			{
				ApplyComboDuration(i, comboDurationArray[i], instance.ComboDurationAdditionCfg[i], comboTimerFreezeTimeCfg[i]);
				return;
			}
		}
		ApplyComboDuration(num, comboDurationArray[num], instance.ComboDurationAdditionCfg[num], comboTimerFreezeTimeCfg[num]);
	}

	private void ApplyComboDuration(int level, float baseDuration, float extraDuration, float freezeTime)
	{
		ComboAnimHandle[level]();
		ComboDurationTimeInternal = (baseDuration + extraDuration) * (float)TimeUtil.Instance.InverseMillisecond;
		if (LastComboLevelIndex != level)
		{
			LastComboLevelIndex = level;
			FreezeTime += freezeTime * (float)TimeUtil.Instance.InverseMillisecond;
		}
		RemainTime = ComboDurationTimeInternal;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray6<(string, object)> buffer = default;
		buffer[0] = ("基础时间", baseDuration);
		buffer[1] = ("额外时间", extraDuration);
		buffer[2] = ("冻结时间", freezeTime);
		buffer[3] = ("剩余时间", RemainTime);
		buffer[4] = ("最大时间", ComboDurationTime);
		buffer[5] = ("连杀进度条百分比", RemainTime / ComboDurationTime);
		instance.Info((ELogModule)293, (ELogAuthor)80, "幸存者连杀时间刷新", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void RefreshCurrencyNum(int currencyNum, bool playSequence = true)
	{
		bool efficiencyEnhance = SurvivorsRogueModel.Instance.BattleData.GetGoldGainEfficiency() > 0;
		CurrencyCollectionItem.Refresh(currencyNum, efficiencyEnhance, playSequence);
	}

	public void RefreshChestNum(int chestNum, bool playSequence = true)
	{
		ChestCollectionItem.Refresh(chestNum, efficiencyEnhance: false, playSequence);
	}

	public void SetChestActive(bool active)
	{
		ChestCollectionItem.SetUiActive(active);
		ComboPlayer.StopPlayingSequence();
		ComboPlayer.PlayOrReplaySequenceByName("Start");
	}

	public void SetComboAreaActive(bool active, bool playSequence = true)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("Active", active);
		buffer[1] = ("PlaySequence", playSequence);
		instance.Info((ELogModule)293, (ELogAuthor)80, "SetComboAreaActive", (ReadOnlySpan<(string, object)>)buffer);
		ComboPlayer.StopPlayingSequence();
		if (active)
		{
			ComboArea.SetUIActive(true);
			if (playSequence)
			{
				ComboPlayer.PlayOrReplaySequenceByName("Start");
			}
		}
		else if (playSequence)
		{
			ComboPlayer.StopPlayingSequence();
			ComboPlayer.PlayOrReplaySequenceByName("Close");
		}
		else
		{
			ComboArea.SetUIActive(false);
		}
	}

	public void SetPositiveAreaActive(bool active, bool playSequence = true)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("Active", active);
		buffer[1] = ("PlaySequence", playSequence);
		instance.Info((ELogModule)293, (ELogAuthor)80, "SetPositiveAreaActive", (ReadOnlySpan<(string, object)>)buffer);
		PositiveAreaPlayer.StopPlayingSequence();
		if (active)
		{
			PositiveArea.SetUIActive(true);
			((UUIItem)PositiveIcon).SetUIActive(true);
			((UUIItem)PositiveArrow).SetUIActive(true);
			PositiveAreaPlayer.PlayOrReplaySequenceByName("Start");
		}
		else if (playSequence)
		{
			PositiveAreaPlayer.PlayOrReplaySequenceByName("Close");
		}
		else
		{
			PositiveArea.SetUIActive(false);
		}
		EventSystem.Instance.Emit(EEventName.SurvivorsRogueComboBuffShow, active);
	}

	public void RefreshPositiveArea(int value)
	{
		Log.Instance.Info((ELogModule)293, (ELogAuthor)80, "RefreshPositiveArea", new ReadOnlySpan<(string, object)>(("Value", (object)value)));
		bool flag = value > 0;
		LguiUtil.Instance.SetLocalTextNew(PositiveText, "SurvivorsCombat_IncomeBuff", new _003C_003Ez__ReadOnlySingleElementList<object>((int)Math.Ceiling((float)value / 100f)));
		SetPositiveAreaActive(flag, CurPositiveEffectActive != flag);
		CurPositiveEffectActive = flag;
	}

	private void SetComboRemainTimeBarPercent(float percent)
	{
		if (((UUIItem)ComboRemainTimeBarSprite).bIsUIActive)
		{
			ComboRemainTimeBarSprite.SetFillAmount(percent);
		}
	}
}
