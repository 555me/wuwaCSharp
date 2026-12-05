using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RhythmShipGameView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EViewComponent
	{
		BtnPause,
		TextScoreMulti,
		TextScore,
		TextScroeProgress,
		PnlCombo,
		IconHitResult,
		BtnLeft1,
		BtnLeft2,
		BtnLeft3,
		BtnRight1,
		BtnRight2,
		BtnRight3,
		ShieldItem,
		ShieldIcon,
		TextShieldNum,
		SprProgress,
		PnlRoleSpeak,
		IconRole,
		PnlSpeak,
		TextSpeak,
		PnlTime
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RhythmShipGameView _003C_003E4__this;

		private RhythmShipGameViewOpenParam _003Cparam_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RhythmShipGameView rhythmShipGameView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_017d;
				}
				object openParam = rhythmShipGameView.OpenParam;
				_003Cparam_003E5__2 = openParam as RhythmShipGameViewOpenParam;
				if (_003Cparam_003E5__2 != null)
				{
					rhythmShipGameView.RoleId = _003Cparam_003E5__2.RoleId;
					rhythmShipGameView.CoolDownPanel = new RhythmShipCoolDownPanel();
					rhythmShipGameView.HitResultPanel = new RhythmGameHitResultPanel();
					rhythmShipGameView.ComboPanel = new RhythmGameComboPanel();
					rhythmShipGameView.RoleInfoPanel = new RhythmGameRoleInfoPanel();
					UniTask val2 = UniTask.WhenAll(new UniTask[4]
					{
						rhythmShipGameView.CoolDownPanel.CreateByActorAsync(((UActorComponent)rhythmShipGameView.GetItem(20)).GetOwner()),
						rhythmShipGameView.HitResultPanel.CreateByActorAsync(((UActorComponent)rhythmShipGameView.GetItem(5)).GetOwner()),
						rhythmShipGameView.ComboPanel.CreateByActorAsync(((UActorComponent)rhythmShipGameView.GetItem(4)).GetOwner()),
						rhythmShipGameView.RoleInfoPanel.CreateThenShowByActorAsync(((UActorComponent)rhythmShipGameView.GetItem(16)).GetOwner(), rhythmShipGameView.RoleId)
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_017d;
				}
				Log.Instance.Error((ELogModule)325, (ELogAuthor)59, "RhythmShipGameView OpenParam is undefined", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_017d:
				val.GetResult();
				int autoJudgeCount = _003Cparam_003E5__2.AutoJudgeCount;
				UUIItem? item = rhythmShipGameView.GetItem(12);
				if (item != null)
				{
					item.SetUIActive(autoJudgeCount > 0);
				}
				rhythmShipGameView.RefreshAutoJudgeInfo(autoJudgeCount);
				rhythmShipGameView.ApplyTouchUiData();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cparam_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cparam_003E5__2 = null;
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

	private readonly int DefaultProgessWidth = 475;

	private readonly EViewComponent[] buttonList = new EViewComponent[6]
	{
		EViewComponent.BtnLeft1,
		EViewComponent.BtnLeft2,
		EViewComponent.BtnLeft3,
		EViewComponent.BtnRight1,
		EViewComponent.BtnRight2,
		EViewComponent.BtnRight3
	};

	private int RoleId;

	private UUISprite? FeverProgressSprite;

	private UUIText? ScroeMultiText;

	private UUIText? ScoreText;

	private RhythmGameComboPanel? ComboPanel;

	private RhythmShipCoolDownPanel? CoolDownPanel;

	private RhythmGameHitResultPanel? HitResultPanel;

	private RhythmGameRoleInfoPanel? RoleInfoPanel;

	private int MultiCache = 1;

	private int ScoreCache;

	private int FeverScoreCache;

	private int CurLineBtnDownCount;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIButtonComponent)),
			(11, typeof(UUIButtonComponent)),
			(12, typeof(UUIItem)),
			(13, typeof(UUITexture)),
			(14, typeof(UUIText)),
			(15, typeof(UUISprite)),
			(16, typeof(UUIItem)),
			(17, typeof(UUITexture)),
			(18, typeof(UUIItem)),
			(19, typeof(UUIText)),
			(20, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnBtnPauseClick)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__17))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		UUIText? text = GetText(3);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		UUITexture? texture = GetTexture(5);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
		FeverProgressSprite = GetSprite(15);
		UUISprite? feverProgressSprite = FeverProgressSprite;
		if (feverProgressSprite != null)
		{
			((UUIItem)feverProgressSprite).SetWidth((float)DefaultProgessWidth * ((float)FeverScoreCache / (float)RhythmGameModel.Instance.FeverCeiling));
		}
		ScroeMultiText = GetText(1);
		UUIText? scroeMultiText = ScroeMultiText;
		if (scroeMultiText != null)
		{
			scroeMultiText.SetText($"x{MultiCache}", true);
		}
		ScoreText = GetText(2);
		UUIText? scoreText = ScoreText;
		if (scoreText != null)
		{
			scoreText.SetText(ScoreCache.ToString(), true);
		}
		CurLineBtnDownCount = 0;
	}

	private void RefreshAutoJudgeInfo(int autoJudgeCount)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(14);
		text.SetText(autoJudgeCount.ToString(), true);
		bool flag = autoJudgeCount <= 0;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag, ref val);
		UUITexture texture = GetTexture(13);
		bool flag2 = autoJudgeCount <= 0;
		val = ((UUIItem)texture).changeColor;
		((UUIItem)texture).SetChangeColor(flag2, ref val);
	}

	protected override void OnAfterShow()
	{
		base.OnAfterShow();
	}

	protected override void OnAddEventListener()
	{
		base.OnAddEventListener();
		EventSystem.Instance.Add<Nullable, FKuroRhythmGameStatistics>(EEventName.OnRhythmGameNoteResultUpdate, OnRhythmGameNoteResultUpdate);
		EventSystem.Instance.Add(EEventName.OnRhythmGameFeverModeChanged, (Delegate)new Action<bool>(OnRhythmGameFeverModeChanged));
		EventSystem.Instance.Add(EEventName.OnRhythmGameFeverScoreChanged, (Delegate)new Action<int, int>(OnRhythmGameFeverScoreChanged));
		EventSystem.Instance.Add(EEventName.OnRhythmGameSpeedLevelConfigIndexChanged, (Delegate)new Action<int>(OnRhythmGameSpeedLevelConfigIndexChanged));
		EventSystem.Instance.Add<TTimerAction>(EEventName.OnRhythmGameStartCoolDown, OnRhythmGameStartCoolDown);
		EventSystem.Instance.Add(EEventName.OnRhythmGameAutoJudgeCountChanged, (Delegate)new Action<int>(OnRhythmGameAutoJudgeCountChanged));
		EventSystem.Instance.Add(EEventName.OnRhythmGameEndCoolDown, (Action)OnRhythmGameEndCoolDown);
		if (Info.Instance.IsInTouch())
		{
			EventSystem.Instance.Add(EEventName.OnTouchUiEditSave, (Delegate)new Action<ECommonTouchUiEditGroup>(OnTouchUiEditSave));
		}
		UUIButtonComponent? button = GetButton(6);
		if (button != null)
		{
			button.OnPointDownCallBack.Bind((Action)OnBtnFlickLeftClick);
		}
		UUIButtonComponent? button2 = GetButton(7);
		if (button2 != null)
		{
			button2.OnPointDownCallBack.Bind((Action)OnBtnTapLeftClick);
		}
		UUIButtonComponent? button3 = GetButton(8);
		if (button3 != null)
		{
			button3.OnPointDownCallBack.Bind((Action)OnBtnLineClick);
		}
		UUIButtonComponent? button4 = GetButton(8);
		if (button4 != null)
		{
			button4.OnPointUpCallBack.Bind((Action)OnBtnLineUp);
		}
		UUIButtonComponent? button5 = GetButton(8);
		if (button5 != null)
		{
			button5.OnPointCancelCallBack.Bind((Action)OnBtnLineUp);
		}
		UUIButtonComponent? button6 = GetButton(9);
		if (button6 != null)
		{
			button6.OnPointDownCallBack.Bind((Action)OnBtnFlickRightClick);
		}
		UUIButtonComponent? button7 = GetButton(10);
		if (button7 != null)
		{
			button7.OnPointDownCallBack.Bind((Action)OnBtnTapRightClick);
		}
		UUIButtonComponent? button8 = GetButton(11);
		if (button8 != null)
		{
			button8.OnPointDownCallBack.Bind((Action)OnBtnLineClick);
		}
		UUIButtonComponent? button9 = GetButton(11);
		if (button9 != null)
		{
			button9.OnPointUpCallBack.Bind((Action)OnBtnLineUp);
		}
		UUIButtonComponent? button10 = GetButton(11);
		if (button10 != null)
		{
			button10.OnPointCancelCallBack.Bind((Action)OnBtnLineUp);
		}
	}

	protected override void OnRemoveEventListener()
	{
		base.OnRemoveEventListener();
		EventSystem.Instance.Remove<Nullable, FKuroRhythmGameStatistics>(EEventName.OnRhythmGameNoteResultUpdate, OnRhythmGameNoteResultUpdate);
		EventSystem.Instance.Remove(EEventName.OnRhythmGameFeverModeChanged, (Delegate)new Action<bool>(OnRhythmGameFeverModeChanged));
		EventSystem.Instance.Remove(EEventName.OnRhythmGameFeverScoreChanged, (Delegate)new Action<int, int>(OnRhythmGameFeverScoreChanged));
		EventSystem.Instance.Remove(EEventName.OnRhythmGameSpeedLevelConfigIndexChanged, (Delegate)new Action<int>(OnRhythmGameSpeedLevelConfigIndexChanged));
		EventSystem.Instance.Remove<TTimerAction>(EEventName.OnRhythmGameStartCoolDown, OnRhythmGameStartCoolDown);
		EventSystem.Instance.Remove(EEventName.OnRhythmGameEndCoolDown, (Action)OnRhythmGameEndCoolDown);
		EventSystem.Instance.Remove(EEventName.OnRhythmGameAutoJudgeCountChanged, (Delegate)new Action<int>(OnRhythmGameAutoJudgeCountChanged));
		if (Info.Instance.IsInTouch())
		{
			EventSystem.Instance.Remove(EEventName.OnTouchUiEditSave, (Delegate)new Action<ECommonTouchUiEditGroup>(OnTouchUiEditSave));
		}
	}

	private void OnRhythmGameStartCoolDown(TTimerAction? callback)
	{
		CoolDownPanel?.PlayCoolDownSequence(callback);
	}

	private void OnRhythmGameAutoJudgeCountChanged(int autoJudgeCount)
	{
		RefreshAutoJudgeInfo(autoJudgeCount);
	}

	private void OnRhythmGameEndCoolDown()
	{
		CoolDownPanel?.StopCoolDownSequence();
	}

	private void OnRhythmGameSpeedLevelConfigIndexChanged(int newValue)
	{
		int value = (MultiCache = RhythmGameModel.Instance.GetScoreMultiplierByLevel(newValue));
		UUIText? scroeMultiText = ScroeMultiText;
		if (scroeMultiText != null)
		{
			scroeMultiText.SetText($"x{value}", true);
		}
	}

	private void OnRhythmGameNoteResultUpdate(Nullable result, FKuroRhythmGameStatistics? statistics)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		Nullable value = result;
		Log.Instance.Info((ELogModule)325, (ELogAuthor)32, $"OnRhythmGameNoteResultUpdate: result: {value}, statistics: {statistics}", default(ReadOnlySpan<(string, object)>));
		if (value.HasValue)
		{
			HitResultPanel?.SetHitResult(value.Value);
		}
		UUIText? scoreText = ScoreText;
		if (scoreText != null)
		{
			((UUIItem)scoreText).SetUIActive(true);
		}
		if (!((UnrealScriptStructProxy)(object)statistics == (UnrealScriptStructProxy)null))
		{
			UUIText? scoreText2 = ScoreText;
			if (scoreText2 != null)
			{
				scoreText2.SetText(statistics.TotalScore.ToString(), true);
			}
			ScoreCache = statistics.TotalScore;
			ComboPanel?.SetCombo(statistics.Combo);
		}
	}

	private void OnRhythmGameFeverModeChanged(bool bFeverActive)
	{
		if (bFeverActive)
		{
			RoleInfoPanel?.ShowRoleFeverInfo();
		}
	}

	private void OnRhythmGameFeverScoreChanged(int newScore, int oldScore)
	{
		float num = (float)newScore / (float)RhythmGameModel.Instance.FeverCeiling;
		UUISprite? feverProgressSprite = FeverProgressSprite;
		if (feverProgressSprite != null)
		{
			((UUIItem)feverProgressSprite).SetWidth((float)DefaultProgessWidth * num);
		}
		FeverScoreCache = newScore;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("newScore", newScore);
		buffer[1] = ("oldScore", oldScore);
		buffer[2] = ("width", (float)DefaultProgessWidth * num);
		instance.Info((ELogModule)325, (ELogAuthor)32, "OnRhythmGameFeverScoreChanged:", (ReadOnlySpan<(string, object)>)buffer);
	}

	private void OnBtnPauseClick()
	{
		if (RhythmGameController.Instance.PlayerCanInput)
		{
			Log.Instance.Info((ELogModule)325, (ELogAuthor)32, "----OnBtnPauseClick----", default(ReadOnlySpan<(string, object)>));
			UiManager.Instance.OpenView(EUiViewName.RhythmShipPauseView);
		}
	}

	private void OnBtnTapLeftClick()
	{
		RhythmGameController.Instance.OnPlayerInputDown((EKuroRhythmGameInputType)0);
	}

	private void OnBtnTapRightClick()
	{
		RhythmGameController.Instance.OnPlayerInputDown((EKuroRhythmGameInputType)1);
	}

	private void OnBtnFlickLeftClick()
	{
		RhythmGameController.Instance.OnPlayerInputDown((EKuroRhythmGameInputType)2);
	}

	private void OnBtnFlickRightClick()
	{
		RhythmGameController.Instance.OnPlayerInputDown((EKuroRhythmGameInputType)3);
	}

	private void OnBtnLineClick()
	{
		CurLineBtnDownCount++;
		if (CurLineBtnDownCount == 1)
		{
			RhythmGameController.Instance.OnPlayerInputDown((EKuroRhythmGameInputType)4);
		}
	}

	private void OnBtnLineUp()
	{
		CurLineBtnDownCount--;
		if (CurLineBtnDownCount == 0)
		{
			RhythmGameController.Instance.OnPlayerInputUp((EKuroRhythmGameInputType)4);
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		if (configParams[0] == "Button")
		{
			int num = int.Parse(configParams[1]);
			if (num >= 0 && num < buttonList.Length)
			{
				UUIButtonComponent? button = GetButton((int)buttonList[num]);
				Nullable val = ((button != null) ? new Nullable(((ULGUIBehaviour)button).RootUIComp) : ((Nullable)null));
				if (!val.HasValue)
				{
					return null;
				}
				return new UUIItem[2]
				{
					TWeakObjectPtr<UUIItem>.op_Implicit(val.Value),
					TWeakObjectPtr<UUIItem>.op_Implicit(val.Value)
				};
			}
		}
		return null;
	}

	private void OnTouchUiEditSave(ECommonTouchUiEditGroup group)
	{
		if (group == ECommonTouchUiEditGroup.RhythmShip)
		{
			ApplyTouchUiData();
		}
	}

	private void ApplyTouchUiData()
	{
		if (Info.Instance.IsInTouch())
		{
			TouchUiEditApplyHelper.ApplyCommonTouchUiEditData(ECommonTouchUiEditGroup.RhythmShip, this, "UiView_RhythmShipGame");
		}
	}
}
