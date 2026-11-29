using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Data.Qte;
using CSharpScript.Core.Common;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Module.Qte.View;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class CommonQteContinuousClickView(UiViewInfo viewInfo) : CommonQteViewBase<CommonQteContinuousClickContext>(viewInfo)
{
	private enum EChildType
	{
		AnimItem,
		BtnClick,
		Icon,
		BorderItem,
		TipItem,
		TipText,
		ProgressBar
	}

	private enum EDesktopChildType
	{
		AnimItem,
		BtnClick,
		Icon,
		BorderItem,
		TipItem,
		TipText,
		ProgressBar,
		KeyItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonQteContinuousClickView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonQteContinuousClickView commonQteContinuousClickView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0097;
				}
				if (!commonQteContinuousClickView.IsMobile)
				{
					commonQteContinuousClickView.InputKeyItem = new InputMultiKeyItem();
					UUIItem item = commonQteContinuousClickView.GetItem(7);
					if (item != null)
					{
						UniTask val2 = commonQteContinuousClickView.InputKeyItem.CreateByActorAsync(((UActorComponent)item).GetOwner());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__21>(ref val, ref this);
							return;
						}
						goto IL_0097;
					}
				}
				goto end_IL_000e;
				IL_0097:
				val.GetResult();
				end_IL_000e:;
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

	private UUIItem? AnimItem;

	private UUIButtonComponent? BtnClick;

	private UUISprite? IconItem;

	private UUIItem? BorderItem;

	private UUIItem? TipItem;

	private UUIText? TipText;

	private InputMultiKeyItem? InputKeyItem;

	private LevelSequencePlayer? LevelSequencePlayer;

	private LevelSequencePlayer? LevelSequencePlayerBorder;

	private bool IsShowLoop;

	private bool IsShowCharge;

	private float CurrentChargeDuration;

	private float TargetChargeDuration;

	private float PerformInterpSpeedForChargeDuration = -1f;

	private bool IsHideTextOnPress;

	private string TipTextId = "";

	private bool IsUseQuickStart;

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		if (IsMobile)
		{
			int num = 7;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUIItem));
			num2++;
			span[num2] = (1, typeof(UUIButtonComponent));
			num2++;
			span[num2] = (2, typeof(UUISprite));
			num2++;
			span[num2] = (3, typeof(UUIItem));
			num2++;
			span[num2] = (4, typeof(UUIItem));
			num2++;
			span[num2] = (5, typeof(UUIText));
			num2++;
			span[num2] = (6, typeof(UUIItem));
			ComponentRegisterInfos = list;
		}
		else
		{
			int num2 = 8;
			List<(int, Type)> list2 = new List<(int, Type)>(num2);
			CollectionsMarshal.SetCount(list2, num2);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list2);
			int num = 0;
			span[num] = (0, typeof(UUIItem));
			num++;
			span[num] = (1, typeof(UUIButtonComponent));
			num++;
			span[num] = (2, typeof(UUISprite));
			num++;
			span[num] = (3, typeof(UUIItem));
			num++;
			span[num] = (4, typeof(UUIItem));
			num++;
			span[num] = (5, typeof(UUIText));
			num++;
			span[num] = (6, typeof(UUIItem));
			num++;
			span[num] = (7, typeof(UUIItem));
			ComponentRegisterInfos = list2;
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__21))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		base.OnStart();
		if (IsMobile)
		{
			AnimItem = GetItem(0);
			BtnClick = GetButton(1);
			IconItem = GetSprite(2);
			BorderItem = GetItem(3);
			TipItem = GetItem(4);
			TipText = GetText(5);
		}
		else
		{
			AnimItem = GetItem(0);
			BtnClick = GetButton(1);
			IconItem = GetSprite(2);
			BorderItem = GetItem(3);
			TipItem = GetItem(4);
			TipText = GetText(5);
		}
		UUIButtonComponent? btnClick = BtnClick;
		if (btnClick != null)
		{
			btnClick.OnPointDownCallBack.Bind((Action)OnBtnClickPress);
		}
		LevelSequencePlayer = new LevelSequencePlayer(AnimItem);
		LevelSequencePlayer.BindSequenceCloseEvent(OnSequenceEndEvent);
		LevelSequencePlayerBorder = new LevelSequencePlayer(BorderItem);
		UUIItem? animItem = AnimItem;
		if (animItem != null)
		{
			animItem.SetUIActive(false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		UUIButtonComponent? btnClick = BtnClick;
		if (btnClick != null)
		{
			((FScriptDelegate)btnClick.OnPointDownCallBack).Unbind();
		}
		LevelSequencePlayer?.Clear();
		LevelSequencePlayerBorder?.Clear();
	}

	protected override void OnRefreshActionUi(string action)
	{
		if (!IsMobile)
		{
			InputKeyItem?.RefreshByActionOrAxis(new InputActionOrAxisKeyItem
			{
				ActionOrAxisName = action
			});
			InputKeyItem?.Show();
		}
	}

	protected override void TryApplyQteUiConfig(object? uiConfig)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		IsShowLoop = false;
		IsShowCharge = true;
		IsUseQuickStart = false;
		SCommonQte_ContinuousClick sCommonQte_ContinuousClick = uiConfig as SCommonQte_ContinuousClick;
		if ((UnrealScriptStructProxy)(object)sCommonQte_ContinuousClick == (UnrealScriptStructProxy)null)
		{
			return;
		}
		IsUseQuickStart = sCommonQte_ContinuousClick.ViewType == TEnumAsByte<ECommonQteViewType_SingleButtonContinuousClick>.op_Implicit(ECommonQteViewType_SingleButtonContinuousClick.单按钮连击快启动界面);
		IsHideTextOnPress = sCommonQte_ContinuousClick.IsShowTip;
		TipTextId = sCommonQte_ContinuousClick.UIConfig.TextId;
		if (sCommonQte_ContinuousClick.PerformInterpSpeedForEnergyPercent > 0f)
		{
			PerformInterpSpeedForChargeDuration = sCommonQte_ContinuousClick.PerformInterpSpeedForEnergyPercent / 100f / (float)TimeUtil.Instance.InverseMillisecond;
		}
		else
		{
			PerformInterpSpeedForChargeDuration = -1f;
		}
		if (sCommonQte_ContinuousClick.HideProgressBar)
		{
			UUIItem? item = GetItem(6);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
	}

	protected override bool IsContextMatched(CommonQteContextBase context)
	{
		return context is CommonQteContinuousClickContext;
	}

	protected override void OnRefreshIcon(ULGUITexturePackerSpriteData sprite)
	{
		UUISprite? iconItem = IconItem;
		if (iconItem != null)
		{
			((UUISpriteBase)iconItem).SetSprite((ULGUISpriteData_BaseObject)(object)sprite, false);
		}
		UUISprite? iconItem2 = IconItem;
		if (iconItem2 != null)
		{
			((UUIItem)iconItem2).SetUIActive(true);
		}
	}

	protected override void OnPlayQteStart()
	{
		UUIItem? animItem = AnimItem;
		if (animItem != null)
		{
			animItem.SetUIActive(true);
		}
		PlayLifeCycleSequence(IsUseQuickStart ? "StartHaste" : "Start");
		if (IsShowBorder)
		{
			UUIItem? borderItem = BorderItem;
			if (borderItem != null)
			{
				borderItem.SetUIActive(true);
			}
			LevelSequencePlayerBorder?.PlayLevelSequenceByName("Start");
		}
		if (!string.IsNullOrEmpty(TipTextId))
		{
			LguiUtil.Instance.SetLocalTextNew(TipText, TipTextId);
			UUIItem? tipItem = TipItem;
			if (tipItem != null)
			{
				tipItem.SetUIActive(true);
			}
		}
		else
		{
			UUIItem? tipItem2 = TipItem;
			if (tipItem2 != null)
			{
				tipItem2.SetUIActive(false);
			}
		}
	}

	private void PlayLifeCycleSequence(string sequenceName)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected Obj, but got Unknown
		LevelSequencePlayer? levelSequencePlayer = LevelSequencePlayer;
		object obj;
		if (levelSequencePlayer == null)
		{
			obj = null;
		}
		else
		{
			USequencePlayContext? sequencePlayContext = levelSequencePlayer.GetSequencePlayContext(sequenceName);
			obj = ((sequencePlayContext != null) ? sequencePlayContext.PlayInfo : null);
		}
		Nullable val = ((obj != null) ? new Nullable(((FSequenceInfo)obj).LevelSequence.AssetPathName) : ((Nullable)null));
		if (val.HasValue && !FNameUtil.IsNothing(val) && val.ToString().Length > 0)
		{
			LevelSequencePlayer?.PlayLevelSequenceByName(sequenceName);
			return;
		}
		TimerSystem.Instance.Next((TTimerAction)((float _) =>
		{
			if (LevelSequencePlayer != null)
			{
				OnSequenceEndEvent(sequenceName);
			}
		}), (Stat)null, (string)null);
	}

	private void StopLifeCycleSequence(string sequenceName)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		LevelSequencePlayer? levelSequencePlayer = LevelSequencePlayer;
		object obj;
		if (levelSequencePlayer == null)
		{
			obj = null;
		}
		else
		{
			USequencePlayContext? sequencePlayContext = levelSequencePlayer.GetSequencePlayContext(sequenceName);
			obj = ((sequencePlayContext != null) ? sequencePlayContext.PlayInfo : null);
		}
		Nullable val = ((obj != null) ? new Nullable(((FSequenceInfo)obj).LevelSequence.AssetPathName) : ((Nullable)null));
		if (val.HasValue && !FNameUtil.IsNothing(val) && val.ToString().Length > 0)
		{
			LevelSequencePlayer?.StopSequenceByKey(sequenceName);
		}
	}

	private void OnSequenceEndEvent(string sequenceName)
	{
		switch (sequenceName)
		{
		case "Start":
		case "StartHaste":
			if (IsQteEnd)
			{
				break;
			}
			if (IsShowLoop)
			{
				LevelSequencePlayer?.PlayLevelSequenceByName("Loop");
				if (!IsQtePause && LoopDuration > 0f)
				{
					SetPlayRate("Loop", 1f / LoopDuration);
				}
				else
				{
					SetPlayRate("Loop", 0f);
				}
			}
			if (IsShowCharge)
			{
				LevelSequencePlayer?.PlayLevelSequenceByName("Charge");
				SetPlayOrPause("Charge", bPlay: false);
				if (CommonQteContext != null)
				{
					TargetChargeDuration = CommonQteContext.CurrentEnergyPercent / 100f;
					CurrentChargeDuration = TargetChargeDuration;
					SetPlaybackProgress("Charge", CurrentChargeDuration);
				}
			}
			IsQteStart = true;
			IsQteInteractive = true;
			CommonQteContext?.StartComboTiming();
			break;
		case "Success":
		case "Fail":
			UiManager.Instance.CloseView(EUiViewName.CommonQteContinuousClickView);
			break;
		}
	}

	protected override void OnBindAction()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (!Info.Instance.IsInKeyBoard())
		{
			return;
		}
		Nullable actionMappingConfigByActionName = InputSettingsConfig.Instance.GetActionMappingConfigByActionName(QteAction);
		if (!actionMappingConfigByActionName.HasValue)
		{
			return;
		}
		string[] actionPcKeys = LanguageKeyTransUtils.GetKeyTrans(InputSettingsManager.Instance.CurrentDeviceLang).GetActionPcKeys(actionMappingConfigByActionName.Value);
		if (actionPcKeys != null && Array.IndexOf(actionPcKeys, EKey.LeftMouseButton.ToString()) >= 0)
		{
			UUIButtonComponent? btnClick = BtnClick;
			if (btnClick != null)
			{
				((FScriptDelegate)btnClick.OnPointDownCallBack).Unbind();
			}
		}
	}

	private void OnBtnClickPress()
	{
		OnInputCallback(QteAction, InputDistributeDefine.EActionType.Press, null);
	}

	protected override void OnInputPress()
	{
		if (IsHideTextOnPress)
		{
			UUIItem? tipItem = TipItem;
			if (tipItem != null)
			{
				tipItem.SetUIActive(false);
			}
		}
		CommonQteContinuousClickContext? commonQteContext = CommonQteContext;
		if (commonQteContext != null && commonQteContext.IsResponsible())
		{
			if (IsShowCharge)
			{
				CurrentChargeDuration = TargetChargeDuration;
				SetPlaybackProgress("Charge", CurrentChargeDuration);
			}
			LevelSequencePlayer?.PlayLevelSequenceByName("Press");
			CommonQteContext.Response();
		}
	}

	protected override void OnHandleQteEnd()
	{
		if (CommonQteContext != null && IsShowCharge)
		{
			TargetChargeDuration = CommonQteContext.CurrentEnergyPercent / 100f;
			CurrentChargeDuration = TargetChargeDuration;
			SetPlaybackProgress("Charge", CurrentChargeDuration);
		}
		LevelSequencePlayer?.StopCurrentSequence();
		CommonQteContinuousClickContext? commonQteContext = CommonQteContext;
		if (commonQteContext != null && commonQteContext.IsSuccess())
		{
			PlayLifeCycleSequence("Success");
		}
		else
		{
			PlayLifeCycleSequence("Fail");
		}
		if (!IsQteStart)
		{
			StopLifeCycleSequence(IsUseQuickStart ? "StartHaste" : "Start");
		}
		if (IsShowBorder)
		{
			LevelSequencePlayerBorder?.StopCurrentSequence();
			LevelSequencePlayerBorder?.PlayLevelSequenceByName("Close");
		}
	}

	private void SetPlayRate(string sequenceName, float playRate)
	{
		UUIItem? animItem = AnimItem;
		AActor obj = ((animItem != null) ? ((UActorComponent)animItem).GetOwner() : null);
		AActor obj2 = ((obj is AUIBaseActor) ? obj : null);
		if (obj2 == null)
		{
			return;
		}
		ALevelSequenceActor sequencePlayerByKey = ((AUIBaseActor)obj2).GetSequencePlayerByKey(sequenceName);
		if (sequencePlayerByKey != null)
		{
			ULevelSequencePlayer sequencePlayer = sequencePlayerByKey.SequencePlayer;
			if (sequencePlayer != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer).SetPlayRate(playRate);
			}
		}
	}

	private void SetPlayOrPause(string sequenceName, bool bPlay)
	{
		UUIItem? animItem = AnimItem;
		AActor obj = ((animItem != null) ? ((UActorComponent)animItem).GetOwner() : null);
		AActor obj2 = ((obj is AUIBaseActor) ? obj : null);
		object obj3;
		if (obj2 == null)
		{
			obj3 = null;
		}
		else
		{
			ALevelSequenceActor sequencePlayerByKey = ((AUIBaseActor)obj2).GetSequencePlayerByKey(sequenceName);
			obj3 = ((sequencePlayerByKey != null) ? sequencePlayerByKey.SequencePlayer : null);
		}
		ULevelSequencePlayer val = (ULevelSequencePlayer)obj3;
		if (bPlay)
		{
			if (val != null)
			{
				((UMovieSceneSequencePlayer)val).Play();
			}
		}
		else if (val != null)
		{
			((UMovieSceneSequencePlayer)val).Pause();
		}
	}

	private void SetPlaybackProgress(string sequenceName, float progress)
	{
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Expected Obj, but got Unknown
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Expected Obj, but got Unknown
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected Obj, but got Unknown
		UUIItem? animItem = AnimItem;
		AActor obj = ((animItem != null) ? ((UActorComponent)animItem).GetOwner() : null);
		AActor obj2 = ((obj is AUIBaseActor) ? obj : null);
		object obj3;
		if (obj2 == null)
		{
			obj3 = null;
		}
		else
		{
			ALevelSequenceActor sequencePlayerByKey = ((AUIBaseActor)obj2).GetSequencePlayerByKey(sequenceName);
			obj3 = ((sequencePlayerByKey != null) ? sequencePlayerByKey.SequencePlayer : null);
		}
		ULevelSequencePlayer val = (ULevelSequencePlayer)obj3;
		if (val != null)
		{
			FFrameTime time = ((UMovieSceneSequencePlayer)val).GetDuration().Time;
			float num = (float)time.FrameNumber.Value + time.SubFrame;
			float num2 = num * MathUtils.Instance.Clamp(progress, 0f, 1f);
			if (!(num < 1f) && !(num2 > num))
			{
				FFrameTime time2 = ((UMovieSceneSequencePlayer)val).GetStartTime().Time;
				FFrameTime time3 = ((UMovieSceneSequencePlayer)val).GetEndTime().Time;
				float num3 = (float)time2.FrameNumber.Value + time2.SubFrame;
				float num4 = (float)time3.FrameNumber.Value + time3.SubFrame;
				float num5 = MathUtils.Instance.Clamp(num3 + num2, num3, num4);
				int num6 = (int)Math.Floor(num5);
				float subFrame = num5 - (float)num6;
				FFrameTime frame = new FFrameTime
				{
					FrameNumber = new FFrameNumber
					{
						Value = num6
					},
					SubFrame = subFrame
				};
				FMovieSceneSequencePlaybackParams playbackPosition = new FMovieSceneSequencePlaybackParams
				{
					Frame = frame,
					PositionType = (EMovieScenePositionType)0,
					UpdateMethod = (EUpdatePositionMethod)0
				};
				((UMovieSceneSequencePlayer)val).SetPlaybackPosition(playbackPosition);
			}
		}
	}

	protected override void OnQtePause()
	{
		base.OnQtePause();
		if (IsShowLoop)
		{
			SetPlayRate("Loop", 0f);
		}
	}

	protected override void OnQteResume()
	{
		base.OnQteResume();
		if (IsShowLoop)
		{
			if (LoopDuration > 0f)
			{
				SetPlayRate("Loop", 1f / LoopDuration);
			}
			else
			{
				SetPlayRate("Loop", 0f);
			}
		}
	}

	protected override void OnTick(float delta)
	{
		if (IsQteEnd || IsQtePause)
		{
			return;
		}
		if (!IsQteStart)
		{
			CommonQteContinuousClickContext? commonQteContext = CommonQteContext;
			if (commonQteContext != null && commonQteContext.ProgressOnBegin)
			{
				CommonQteContext.UpdateTime(delta);
			}
			return;
		}
		if (CommonQteContext == null || CommonQteContext.IsInvalid())
		{
			HandleQteEnd();
			return;
		}
		CommonQteContext.UpdateTime(delta);
		if (IsShowCharge)
		{
			TargetChargeDuration = CommonQteContext.CurrentEnergyPercent / 100f;
			if (PerformInterpSpeedForChargeDuration > 0f)
			{
				CurrentChargeDuration = MathUtils.Instance.InterpConstantTo(CurrentChargeDuration, TargetChargeDuration, delta, PerformInterpSpeedForChargeDuration);
			}
			else
			{
				CurrentChargeDuration = TargetChargeDuration;
			}
			SetPlaybackProgress("Charge", CurrentChargeDuration);
		}
		CommonQteModel instance = CommonQteModel.Instance;
		if (instance != null && instance.IsRefreshMode)
		{
			RefreshUiOffset();
		}
	}

	protected override void RefreshUiOffset()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (CommonQteContext == null)
		{
			return;
		}
		SCommonQte_ContinuousClick sCommonQte_ContinuousClick = CommonQteContext.GetUiConfig() as SCommonQte_ContinuousClick;
		if ((UnrealScriptStructProxy)(object)sCommonQte_ContinuousClick != (UnrealScriptStructProxy)null)
		{
			SCommonQteButton uIConfig = sCommonQte_ContinuousClick.UIConfig;
			UUIItem? animItem = AnimItem;
			if (animItem != null)
			{
				animItem.SetAnchorAlign(uIConfig.AnchorHAlign, uIConfig.AnchorVAlign);
			}
			UUIItem? animItem2 = AnimItem;
			if (animItem2 != null)
			{
				animItem2.SetAnchorOffset(uIConfig.AnchorOffset);
			}
		}
	}
}
