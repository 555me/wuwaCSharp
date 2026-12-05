using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Kurotato;
using CSharpScript.Game.Module.Kurotato.Data;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class KurotatoFightInfoPanel : UiPanelBase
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

		public const int PanelBox = 11;

		public const int BtnInfo = 12;

		public const int BtnMonster = 13;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoFightInfoPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoFightInfoPanel kurotatoFightInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						kurotatoFightInfoPanel.CurrencyCollectionItem.CreateByActorAsync(((UActorComponent)kurotatoFightInfoPanel.GetItem(1)).GetOwner()),
						kurotatoFightInfoPanel.ChestCollectionItem.CreateByActorAsync(((UActorComponent)kurotatoFightInfoPanel.GetItem(2)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__30>(ref val2, ref this);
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

	private const int DEFAULT_COMBO_DURATION_TIME = 5000;

	private readonly SurvivorsRogueCollectionItem CurrencyCollectionItem = new SurvivorsRogueCollectionItem();

	private LevelSequencePlayer CurrencyEfficiencyEnhancePlayer;

	private readonly SurvivorsRogueCollectionItem ChestCollectionItem = new SurvivorsRogueCollectionItem();

	private UUIItem ComboArea;

	private LevelSequencePlayer ComboPlayer;

	private UUIItem PositiveArea;

	private LevelSequencePlayer PositiveAreaPlayer;

	private UUIArtText ComboNumText;

	private UUISprite ComboRemainTimeBarSprite;

	private UUITexture PositiveIcon;

	private UUIText PositiveText;

	private UUISprite PositiveArrow;

	private readonly float ComboDurationTimeInternal;

	private List<Action>? ComboAnimHandle;

	private float RemainTime;

	private float FreezeTime;

	protected int LastComboLevelIndex;

	private bool NeedTick;

	private bool TickEnabled;

	private int CurComboNum;

	private bool CurPositiveEffectActive;

	private float ComboDurationTime
	{
		get
		{
			if (ComboDurationTimeInternal != 0f)
			{
				return ComboDurationTimeInternal;
			}
			return 5000f;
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
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIButtonComponent)),
			(13, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnQuitButtonClicked)),
			(8, new Action(OnSettingButtonClicked)),
			(12, new Action(OnBtnInfoClicked)),
			(13, new Action(OnBtnMonsterClicked))
		};
	}

	private void OnQuitButtonClicked()
	{
		KurotatoController.Instance.LeaveInstanceDungeon();
	}

	private void OnSettingButtonClicked()
	{
		UiManager.Instance.OpenView(EUiViewName.MenuView);
	}

	private void OnBtnInfoClicked()
	{
		UiManager.Instance.OpenView(EUiViewName.KurotatoTabMainView);
	}

	private void OnBtnMonsterClicked()
	{
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__30))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(12)).RootUIComp.Get().SetUIActive(true);
		((ULGUIBehaviour)GetButton(13)).RootUIComp.Get().SetUIActive(true);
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
			instance.Error((ELogModule)350, (ELogAuthor)87, "连杀等级配置数量不匹配", (ReadOnlySpan<(string, object)>)buffer);
		}
		ComboArea.SetUIActive(false);
		PositiveArea.SetUIActive(false);
		CurrencyCollectionItem.SetUiActive(visibility: true);
		ChestCollectionItem.SetUiActive(visibility: true);
	}

	protected override void OnBeforeShow()
	{
		KurotatoBattleData battleData = KurotatoModel.Instance.BattleData;
		RefreshCurrencyNum(battleData.GetCurrencyCount(), playSequence: false);
		RefreshSpareGold(battleData.GetSpareGold(), playSequence: false);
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
			Log.Instance.Info((ELogModule)350, (ELogAuthor)87, "连杀时间冻结中", new ReadOnlySpan<(string, object)>(("剩余冻结时间", (object)FreezeTime)));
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
		instance.Info((ELogModule)350, (ELogAuthor)87, "连杀时间进度更新", (ReadOnlySpan<(string, object)>)buffer);
		SetComboRemainTimeBarPercent(RemainTime / ComboDurationTime);
	}

	public void ResetFightInfo()
	{
		RefreshComboNum(0);
		RefreshPositiveArea(0);
	}

	public void RefreshComboNum(int comboNum)
	{
		Log.Instance.Info((ELogModule)350, (ELogAuthor)87, "RefreshComboNum", new ReadOnlySpan<(string, object)>(("ComboNum", (object)comboNum)));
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
	}

	public void RefreshCurrencyNum(int currencyNum, bool playSequence = true)
	{
		bool efficiencyEnhance = KurotatoModel.Instance.BattleData.GetGoldGainEfficiency() > 0;
		CurrencyCollectionItem.Refresh(currencyNum, efficiencyEnhance, playSequence);
	}

	public void RefreshSpareGold(int spareGold, bool playSequence = true)
	{
		ChestCollectionItem.Refresh(spareGold, efficiencyEnhance: false, playSequence);
	}

	public void RefreshChestNum(int chestNum, bool playSequence = true)
	{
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
		instance.Info((ELogModule)350, (ELogAuthor)87, "SetComboAreaActive", (ReadOnlySpan<(string, object)>)buffer);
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
		instance.Info((ELogModule)350, (ELogAuthor)87, "SetPositiveAreaActive", (ReadOnlySpan<(string, object)>)buffer);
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
		Log.Instance.Info((ELogModule)350, (ELogAuthor)87, "RefreshPositiveArea", new ReadOnlySpan<(string, object)>(("Value", (object)value)));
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
