using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.KuroSimpleCombat.PB;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PinballBattleMainBattlePanel : BattleChildViewPanel, IStaticVariableResetter
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballBattleMainBattlePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballBattleMainBattlePanel pinballBattleMainBattlePanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_017b;
					}
					val2 = ((BattleChildViewPanel)pinballBattleMainBattlePanel).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__25>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				List<UniTask> list = new List<UniTask>();
				pinballBattleMainBattlePanel.Caption = new PopupCaptionItem();
				list.Add(pinballBattleMainBattlePanel.Caption.CreateThenShowByActorAsync(((UActorComponent)pinballBattleMainBattlePanel.GetItem(0)).GetOwner()));
				pinballBattleMainBattlePanel.BossHpBar = new PinballBattleBossHpBar();
				list.Add(pinballBattleMainBattlePanel.BossHpBar.CreateByActorAsync(((UActorComponent)pinballBattleMainBattlePanel.GetItem(16)).GetOwner()));
				for (int i = 2; i <= 4; i++)
				{
					PinballBattleRoleSkillItem pinballBattleRoleSkillItem = new PinballBattleRoleSkillItem
					{
						OnSkillClickCallback = pinballBattleMainBattlePanel.OnClickRoleSkill
					};
					list.Add(pinballBattleRoleSkillItem.CreateThenShowByActorAsync(((UActorComponent)pinballBattleMainBattlePanel.GetItem(i)).GetOwner()));
					pinballBattleMainBattlePanel.RoleSkillItemList.Add(pinballBattleRoleSkillItem);
				}
				val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__25>(ref val, ref this);
					return;
				}
				goto IL_017b;
				IL_017b:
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

	private static float[]? DashBarRange;

	private static string[]? ComboSeqNames;

	private PopupCaptionItem? Caption;

	private readonly List<PinballBattleRoleSkillItem> RoleSkillItemList = new List<PinballBattleRoleSkillItem>();

	private GenericLayout<PinballBattleStarItem, bool>? StarLayout;

	private PinballBattleBossHpBar? BossHpBar;

	private UUIText? TimeText;

	private UUIArtText? ScoreText;

	private UUIArtText? ComboNum;

	private UUIItem? ComboPanel;

	private UUITexture? ScoreProgressBar;

	private LevelSequencePlayer? SeqPlayer;

	private UKSC_AttrSet? OwnerAttrSet;

	private FOnKSCAttrChange? DelegateDashChange;

	private bool LastCanUseDash = true;

	private bool IsCowLevel;

	private int LastCombo;

	private UUIButtonComponent? SkillBtn;

	private float LevelCountdownTimer;

	private bool IsCountdownStart;

	private float TickTimer;

	static PinballBattleMainBattlePanel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		DashBarRange = new float[2] { 0f, 0.75f };
		ComboSeqNames = new string[3] { "Combo_In", "Combo_Out", "Combo_Up" };
	}

	public static void ResetStaticDefaultValue()
	{
		DashBarRange = null;
		ComboSeqNames = null;
	}

	protected override void OnRegisterComponent()
	{
		int num = 20;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIArtText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUITexture));
		num2++;
		span[num2] = (12, typeof(UUILayoutBase));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIArtText));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__25))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitCacheComponent();
		InitCountdown();
		InitCaption();
		InitStarLayout();
		InitLevelInfo();
		InitLevelSequencePlayer();
		BindButtonEvent();
		TryBindTeamEntity();
		PinballModel.Instance?.SetBattleCenterRootItem(GetItem(17));
	}

	protected override void OnBeforeDestroy()
	{
		UnBindDashAttrDelegate();
		PinballModel.Instance?.ClearBattleCenterRootItem();
		SeqPlayer?.Clear();
	}

	protected override void OnShowBattleChildViewPanel(bool isFirst)
	{
		RefreshRoleSkillItemList();
		RefreshLevelInfo();
		RefreshDashButton();
		PlaySwitchIn();
	}

	public override void OnTickBattleChildViewPanel(float delta)
	{
		TickCountdown(delta * Time.Instance.TimeDilation);
		RefreshSkillBtnState();
	}

	private void InitLevelSequencePlayer()
	{
		SeqPlayer = new LevelSequencePlayer(RootItem);
		SeqPlayer.BindSequenceCloseEvent(OnSequenceFinished);
	}

	private void InitCacheComponent()
	{
		TimeText = GetText(8);
		ScoreText = GetArtText(9);
		ComboNum = GetArtText(15);
		ScoreProgressBar = GetTexture(11);
		ComboPanel = GetItem(14);
		SkillBtn = GetButton(6);
	}

	protected override void AddEvents()
	{
		EventSystem.Instance.Add<FKSC_HeadHpContext>(EEventName.OnPinballEntityHpChanged, OnEntityHpChange);
		EventSystem.Instance.Add<int>(EEventName.OnPinballScoreChanged, OnScoreChange);
		EventSystem.Instance.Add<int>(EEventName.OnPinballComboChanged, OnComboChange);
		EventSystem.Instance.Add<int>(EEventName.OnPinballEntityCreated, OnEntityCreated);
		EventSystem.Instance.Add(EEventName.OnKscPlayerCreate, (Action)OnPlayerCreate);
		EventSystem.Instance.Add(EEventName.OnPinballBattleViewSwitchIn, (Action)OnPinballBattleViewSwitchIn);
		EventSystem.Instance.Add(EEventName.OnPinballFirstLaunch, (Action)OnFirstLaunch);
		EventSystem.Instance.Add<bool>(EEventName.OnPinballFeverChange, OnFeverChange);
	}

	protected override void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnPinballEntityHpChanged, (Delegate)new Action<FKSC_HeadHpContext>(OnEntityHpChange));
		EventSystem.Instance.Remove<int>(EEventName.OnPinballScoreChanged, OnScoreChange);
		EventSystem.Instance.Remove(EEventName.OnPinballComboChanged, (Delegate)new Action<int>(OnComboChange));
		EventSystem.Instance.Remove(EEventName.OnPinballEntityCreated, (Delegate)new Action<int>(OnEntityCreated));
		EventSystem.Instance.Remove(EEventName.OnKscPlayerCreate, (Action)OnPlayerCreate);
		EventSystem.Instance.Remove(EEventName.OnPinballBattleViewSwitchIn, (Action)OnPinballBattleViewSwitchIn);
		EventSystem.Instance.Remove(EEventName.OnPinballFirstLaunch, (Action)OnFirstLaunch);
		EventSystem.Instance.Remove(EEventName.OnPinballFeverChange, (Delegate)new Action<bool>(OnFeverChange));
	}

	private void BindButtonEvent()
	{
		UUIButtonComponent? button = GetButton(5);
		if (button != null)
		{
			button.OnPointDownCallBack.Bind((Action)OnBtnShootClick);
		}
		UUIButtonComponent? button2 = GetButton(6);
		if (button2 != null)
		{
			button2.OnPointDownCallBack.Bind((Action)OnBtnDashClick);
		}
		UUIButtonComponent? button3 = GetButton(18);
		if (button3 != null)
		{
			button3.OnPointDownCallBack.Bind((Action)OnCenterBtnShootClick);
		}
		UUIButtonComponent? button4 = GetButton(1);
		if (button4 != null)
		{
			button4.OnPointDownCallBack.Bind((Action)OnBtnResetClick);
		}
	}

	private void OnSequenceFinished(string sequenceName)
	{
		if (sequenceName == "Combo_Out")
		{
			UUIItem? comboPanel = ComboPanel;
			if (comboPanel != null)
			{
				comboPanel.SetUIActive(false);
			}
		}
	}

	private void OnFeverChange(bool isIn)
	{
		SeqPlayer?.PlayOrReplaySequenceByName(isIn ? "Fever_In" : "Fever_Out");
	}

	private void OnFirstLaunch()
	{
		StartCountdown();
	}

	private void OnPlayerCreate()
	{
		RefreshRoleSkillItemList();
	}

	private void OnEntityCreated(int entityId)
	{
		if (entityId == 10001)
		{
			TryBindTeamEntity();
		}
	}

	private void OnClickRoleSkill(int roleId)
	{
		PinballController.Instance?.ShowRoleSkillTips(roleId, OnRoleSkillReleaseTipsClose);
	}

	private void OnRoleSkillReleaseTipsClose()
	{
		foreach (PinballBattleRoleSkillItem roleSkillItem in RoleSkillItemList)
		{
			roleSkillItem.StartClickCooldown();
		}
	}

	private void OnPinballBattleViewSwitchIn()
	{
		PlaySwitchIn();
	}

	private void PlaySwitchIn()
	{
		SeqPlayer?.StopSequenceByKey("Switch_Out", needEvent: false, toLastFrame: true);
		SeqPlayer?.PlayOrReplaySequenceByName("Switch_In");
	}

	private void OnEntityHpChange(FKSC_HeadHpContext hpContext)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)hpContext.HeadUiType == 4)
		{
			BossHpBar?.Refresh(hpContext);
		}
	}

	private void OnScoreChange(int score)
	{
		PinballBattleSubModel pinballBattleSubModel = KuroSimpleCombatController.Instance.CurSubModel as PinballBattleSubModel;
		UUIArtText? scoreText = ScoreText;
		if (scoreText != null)
		{
			scoreText.SetText(score.ToString());
		}
		RefreshProgress(pinballBattleSubModel?.LevelScoreTargetList ?? new List<float>(), score);
	}

	private void PlayComboSequence(string name)
	{
		string[] comboSeqNames = ComboSeqNames;
		foreach (string text in comboSeqNames)
		{
			if (text != name)
			{
				SeqPlayer?.StopSequenceByKey(text, needEvent: false, toLastFrame: true);
			}
		}
		SeqPlayer?.PlayOrReplaySequenceByName(name);
	}

	private void OnComboChange(int newValue)
	{
		if (LastCombo == 0 && newValue > 0)
		{
			PlayComboSequence("Combo_In");
		}
		else if (LastCombo > 0 && newValue == 0)
		{
			PlayComboSequence("Combo_Out");
		}
		else
		{
			PlayComboSequence("Combo_Up");
		}
		LastCombo = newValue;
		if (newValue != 0)
		{
			UUIItem? comboPanel = ComboPanel;
			if (comboPanel != null)
			{
				comboPanel.SetUIActive(true);
			}
			UUIArtText? comboNum = ComboNum;
			if (comboNum != null)
			{
				comboNum.SetText(newValue.ToString());
			}
		}
	}

	private void OnGameplayCdChanged(float remainTime)
	{
		int num = (int)Math.Floor(remainTime / 1000f);
		int value = (int)Math.Floor((double)num % TimeUtil.Instance.Hour / (double)(float)TimeUtil.Instance.Minute);
		double num2 = (double)num % TimeUtil.Instance.Minute;
		string text = FormatTimeUnit(value);
		string text2 = FormatTimeUnit((int)num2);
		UUIText? timeText = TimeText;
		if (timeText != null)
		{
			timeText.SetText(text + ":" + text2, true);
		}
	}

	private string FormatTimeUnit(int value)
	{
		return $"{((value < 10) ? "0" : "")}{value}";
	}

	private void InitCaption()
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		Caption?.SetCloseCallBack(() =>
		{
			if (KuroSimpleCombatController.Instance.CurSubModel is PinballBattleSubModel { GameState: 1 } pinballBattleSubModel)
			{
				UiManager.Instance.OpenView(EUiViewName.PinballBattlePauseView, new PinballBattlePauseViewParam
				{
					LevelId = pinballBattleSubModel.LevelId
				});
			}
		});
		int curLevelConfigId = PinballModel.Instance.CurLevelConfigId;
		Nullable val = PinballConfig.Instance?.GetPinballLevelConfigById(curLevelConfigId);
		PopupCaptionItem? caption = Caption;
		if (caption != null)
		{
			object obj;
			if (!val.HasValue)
			{
				obj = null;
			}
			else
			{
				PinballLevelConfig valueOrDefault = val.GetValueOrDefault();
				obj = valueOrDefault.Name;
			}
			if (obj == null)
			{
				obj = "";
			}
			caption.SetTitleLocalText((string)obj);
		}
	}

	private void InitLevelInfo()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		int curLevelId = PinballModel.Instance.CurLevelId;
		Nullable val = PinballConfig.Instance?.GetPinballLevelConfigById(curLevelId);
		int isCowLevel;
		if (!val.HasValue)
		{
			isCowLevel = 0;
		}
		else
		{
			PinballLevelConfig valueOrDefault = val.GetValueOrDefault();
			isCowLevel = ((valueOrDefault.Type == 2) ? 1 : 0);
		}
		IsCowLevel = (byte)isCowLevel != 0;
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(IsCowLevel);
		}
	}

	private void RefreshProgress(List<float> scoreTargetList, float curScore)
	{
		if (!IsCowLevel)
		{
			return;
		}
		int count = scoreTargetList.Count;
		if (count == 0)
		{
			UUITexture? scoreProgressBar = ScoreProgressBar;
			if (scoreProgressBar != null)
			{
				scoreProgressBar.SetFillAmount(0f);
			}
			return;
		}
		float num = 0f;
		float num2 = 0f;
		for (int i = 0; i < count; i++)
		{
			float num3 = ((i == 0) ? 0f : scoreTargetList[i - 1]);
			float num4 = scoreTargetList[i];
			if (curScore >= num4)
			{
				num += 1f / (float)count;
			}
			else if (curScore > num3)
			{
				float num5 = 428f / (float)count - 50f;
				float num6 = (curScore - num3) / ((num4 - num3 != 0f) ? (num4 - num3) : 1f);
				num2 = num5 * num6 / 428f;
				break;
			}
		}
		UUITexture? scoreProgressBar2 = ScoreProgressBar;
		if (scoreProgressBar2 != null)
		{
			scoreProgressBar2.SetFillAmount(num + num2);
		}
		List<bool> list = new List<bool>();
		for (int j = 0; j < count; j++)
		{
			list.Add(curScore >= scoreTargetList[j]);
		}
		StarLayout?.RefreshByData(list);
	}

	private void RefreshDashButton()
	{
		RefreshSkillBtnState();
		UpdateDashSkillBar();
	}

	private void RefreshLevelInfo()
	{
		PinballBattleSubController obj = KuroSimpleCombatController.Instance.CurSubController as PinballBattleSubController;
		OnGameplayCdChanged(LevelCountdownTimer);
		PinballBattleSubModel pinballBattleSubModel = obj?.GetModel();
		float curScore = pinballBattleSubModel?.Score ?? 0f;
		UUIArtText? scoreText = ScoreText;
		if (scoreText != null)
		{
			scoreText.SetText(curScore.ToString());
		}
		RefreshProgress(pinballBattleSubModel?.LevelScoreTargetList ?? new List<float>(), curScore);
	}

	private void InitStarLayout()
	{
		UUILayoutBase? layoutBase = GetLayoutBase(12);
		Func<PinballBattleStarItem> gridProxyCreateFunction = CreateStarItem;
		AActor owner = ((UActorComponent)GetItem(13)).GetOwner();
		StarLayout = new GenericLayout<PinballBattleStarItem, bool>(layoutBase, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	private PinballBattleStarItem CreateStarItem()
	{
		return new PinballBattleStarItem();
	}

	public void RefreshRoleSkillItemList()
	{
		List<PinballFormationRolePb> list = (KuroSimpleCombatController.Instance.CurSubModel as PinballBattleSubModel)?.PreloadFormationData;
		List<int> list2 = new List<int>();
		if (list != null)
		{
			foreach (PinballFormationRolePb item in list)
			{
				list2.Add(item.RoleId);
			}
		}
		for (int i = 0; i < RoleSkillItemList.Count; i++)
		{
			PinballBattleRoleSkillItem pinballBattleRoleSkillItem = RoleSkillItemList[i];
			if (i < list2.Count)
			{
				pinballBattleRoleSkillItem.Refresh(list2[i]);
			}
			else
			{
				pinballBattleRoleSkillItem.Refresh(-1);
			}
		}
	}

	private void OnCenterBtnShootClick()
	{
		if (!Info.Instance.IsInKeyBoard() || (!InputSettings.Instance.IsInputKeyDown("RightMouseButton") && InputSettings.Instance.IsInputKeyDown("LeftMouseButton")))
		{
			OnBtnShootClick();
		}
	}

	private void OnBtnShootClick()
	{
		if (KuroSimpleCombatController.Instance.CurSubController is PinballBattleSubController pinballBattleSubController)
		{
			pinballBattleSubController.OnInputTriggerBar();
		}
	}

	private bool CanUseDashSkill(PinballBattleSubController subController)
	{
		if (CanEnableDashSkill(subController) && Time.Instance.TimeDilation != 0f)
		{
			PinballBattleLaunchPhaseController? launchPhaseController = subController.LaunchPhaseController;
			if (launchPhaseController == null)
			{
				return true;
			}
			return !launchPhaseController.IsActive();
		}
		return false;
	}

	private bool CanEnableDashSkill(PinballBattleSubController subController)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (OwnerAttrSet == null || subController == null)
		{
			return false;
		}
		float? dashNeedCost = subController.GetDashNeedCost();
		if (!dashNeedCost.HasValue)
		{
			return false;
		}
		if ((float)DictionaryExtension.GetValueOrNull<EKSC_AttrType, int>((IReadOnlyDictionary<EKSC_AttrType, int>)OwnerAttrSet.Attrs_, _003CPinballBattleMainBattlePanel_003EF13954715AA9E400802E82B74BFA19540AB238E6555C9E1ECFC5E2AF3E01CA6FF__MainBattleConst.DashAttrType).GetValueOrDefault() >= dashNeedCost.Value)
		{
			return !subController.IsInDashCd();
		}
		return false;
	}

	private void OnBtnDashClick()
	{
		PinballBattleSubController pinballBattleSubController = KuroSimpleCombatController.Instance.CurSubController as PinballBattleSubController;
		if (CanUseDashSkill(pinballBattleSubController))
		{
			pinballBattleSubController.OnInputUseTeamSkill(1);
		}
	}

	private void OnBtnResetClick()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PinballBattleResetLaunchConfirm);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			(KuroSimpleCombatController.Instance.CurSubController as PinballBattleSubController)?.ReadyLaunch();
		};
		PinballController.Instance.OpenPinballSmallConfirmBoxView(confirmBoxDataNew);
	}

	private void TryBindTeamEntity()
	{
		AKSC_Shape2D_Entity_TeamPlayer val = (KuroSimpleCombatController.Instance.CurSubController as PinballBattleSubController)?.KscTeamPlayer;
		if (val != null)
		{
			BindTeamEntity((AKSC_Entity)(object)val);
		}
	}

	private void BindTeamEntity(AKSC_Entity entity)
	{
		UKSC_SkillComp skillComp_ = entity.SkillComp_;
		UKSC_AttrSet val = ((skillComp_ != null) ? skillComp_.AttrSet_ : null);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)332, (ELogAuthor)91, $"实体没有属性组件！EntityId：{entity.EntityId_}", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			BindDashAttrDelegate(val);
			UpdateDashSkillBar();
		}
	}

	private void UpdateDashSkillBar()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		UKSC_AttrSet? ownerAttrSet = OwnerAttrSet;
		int? num;
		if (ownerAttrSet == null)
		{
			num = null;
		}
		else
		{
			TMap<EKSC_AttrType, int> attrs_ = ownerAttrSet.Attrs_;
			num = ((attrs_ != null) ? DictionaryExtension.GetValueOrNull<EKSC_AttrType, int>((IReadOnlyDictionary<EKSC_AttrType, int>)attrs_, _003CPinballBattleMainBattlePanel_003EF13954715AA9E400802E82B74BFA19540AB238E6555C9E1ECFC5E2AF3E01CA6FF__MainBattleConst.DashAttrType) : ((int?)null));
		}
		int? num2 = num;
		int valueOrDefault = num2.GetValueOrDefault();
		UKSC_AttrSet? ownerAttrSet2 = OwnerAttrSet;
		int? num3;
		if (ownerAttrSet2 == null)
		{
			num3 = null;
		}
		else
		{
			TMap<EKSC_AttrType, int> attrs_2 = ownerAttrSet2.Attrs_;
			num3 = ((attrs_2 != null) ? DictionaryExtension.GetValueOrNull<EKSC_AttrType, int>((IReadOnlyDictionary<EKSC_AttrType, int>)attrs_2, _003CPinballBattleMainBattlePanel_003EF13954715AA9E400802E82B74BFA19540AB238E6555C9E1ECFC5E2AF3E01CA6FF__MainBattleConst.DashMaxAttrType) : ((int?)null));
		}
		int num4 = num3 ?? 1;
		UUISprite? sprite = GetSprite(7);
		if (sprite != null)
		{
			sprite.SetFillAmount(MathUtils.Instance.Lerp(DashBarRange[0], DashBarRange[1], (float)valueOrDefault / (float)num4));
		}
	}

	public void BindDashAttrDelegate(UKSC_AttrSet attrSet)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		UnBindDashAttrDelegate();
		DelegateDashChange = DelegateUtils.ToManualReleaseDelegate<FOnKSCAttrChange>((Delegate)new Action<EKSC_AttrType, int>(OnDashChange));
		attrSet.AssignAttrListen(_003CPinballBattleMainBattlePanel_003EF13954715AA9E400802E82B74BFA19540AB238E6555C9E1ECFC5E2AF3E01CA6FF__MainBattleConst.DashAttrType, ref DelegateDashChange);
		attrSet.AssignAttrListen(_003CPinballBattleMainBattlePanel_003EF13954715AA9E400802E82B74BFA19540AB238E6555C9E1ECFC5E2AF3E01CA6FF__MainBattleConst.DashMaxAttrType, ref DelegateDashChange);
		OwnerAttrSet = attrSet;
	}

	public void UnBindDashAttrDelegate()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (OwnerAttrSet != null)
		{
			OwnerAttrSet.RemoveAttrListen(_003CPinballBattleMainBattlePanel_003EF13954715AA9E400802E82B74BFA19540AB238E6555C9E1ECFC5E2AF3E01CA6FF__MainBattleConst.DashAttrType, ref DelegateDashChange);
			OwnerAttrSet.RemoveAttrListen(_003CPinballBattleMainBattlePanel_003EF13954715AA9E400802E82B74BFA19540AB238E6555C9E1ECFC5E2AF3E01CA6FF__MainBattleConst.DashMaxAttrType, ref DelegateDashChange);
			OwnerAttrSet = null;
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<EKSC_AttrType, int>(OnDashChange));
			DelegateDashChange = null;
		}
	}

	private void OnDashChange(EKSC_AttrType attrType, int value)
	{
		UpdateDashSkillBar();
	}

	private void RefreshSkillBtnState()
	{
		bool flag = KuroSimpleCombatController.Instance.CurSubController is PinballBattleSubController subController && CanEnableDashSkill(subController);
		if (flag != LastCanUseDash)
		{
			LastCanUseDash = flag;
			UUIButtonComponent? skillBtn = SkillBtn;
			if (skillBtn != null)
			{
				((UUISelectableComponent)skillBtn).SetSelfInteractive(flag);
			}
		}
	}

	private void InitCountdown()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		int curLevelId = PinballModel.Instance.CurLevelId;
		Nullable pinballLevelConfigById = PinballConfig.Instance.GetPinballLevelConfigById(curLevelId);
		if (pinballLevelConfigById.HasValue)
		{
			PinballLevelConfig value = pinballLevelConfigById.Value;
			LevelCountdownTimer = value.LevelTime * 1000;
		}
	}

	private void StartCountdown()
	{
		IsCountdownStart = true;
		OnGameplayCdChanged(LevelCountdownTimer);
	}

	private void TickCountdown(float delta)
	{
		if (delta == 0f || !IsCountdownStart)
		{
			return;
		}
		LevelCountdownTimer -= delta;
		TickTimer += delta;
		if (!(TickTimer < 1000f))
		{
			TickTimer = 0f;
			if (LevelCountdownTimer <= 0f)
			{
				IsCountdownStart = false;
				OnGameplayCdChanged(0f);
			}
			else
			{
				OnGameplayCdChanged(LevelCountdownTimer);
			}
		}
	}

	public void PlaySequence(string name)
	{
		SeqPlayer?.PlayOrReplaySequenceByName(name);
	}
}
