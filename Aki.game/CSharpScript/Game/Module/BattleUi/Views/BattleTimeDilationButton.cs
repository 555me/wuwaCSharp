using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Render.Effect.ScreenEffectSystem;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleTimeDilationButton : FormationExtraButton
{
	private enum EDesktopChildType
	{
		KeyItemPc = 5,
		KeyItemGp
	}

	private enum EBattleTimeDilationComponent
	{
		RootItem,
		ToggleHourGlass,
		PanelCDRoot,
		BarCDSprite,
		BarCDText
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleTimeDilationButton _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleTimeDilationButton battleTimeDilationButton = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a2;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012d;
				}
				UniTask val2;
				if (!Info.Instance.IsInTouch())
				{
					UUIItem item = battleTimeDilationButton.GetItem(5);
					battleTimeDilationButton.KeyItemPc = new CombineKeyItem();
					val2 = battleTimeDilationButton.KeyItemPc.CreateByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_00a2;
				}
				goto end_IL_000e;
				IL_012d:
				val.GetResult();
				battleTimeDilationButton.KeyItemGp.SetUiActive(visibility: false);
				goto end_IL_000e;
				IL_00a2:
				val.GetResult();
				battleTimeDilationButton.KeyItemPc.SetUiActive(visibility: false);
				UUIItem item2 = battleTimeDilationButton.GetItem(6);
				battleTimeDilationButton.KeyItemGp = new CombineKeyItem();
				val2 = battleTimeDilationButton.KeyItemGp.CreateByActorAsync(((UActorComponent)item2).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val, ref this);
					return;
				}
				goto IL_012d;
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

	private const string POST_EFFECT_PATH = "/Game/Aki/Effect/EffectGroup/Common/DA_Fx_Group_Post_ForTimeStop_White.DA_Fx_Group_Post_ForTimeStop_White";

	private const string SCREEN_EFFECT_PATH = "/Game/Aki/Effect/DataAsset/ScreenDA/SD_Fight/Bigworld/DA_Fx_Screen_ForTimeStop_White.DA_Fx_Screen_ForTimeStop_White";

	private CombineKeyItem? KeyItemPc;

	private CombineKeyItem? KeyItemGp;

	private UUIItem? PanelCdRoot;

	private UUISprite? BarCdSprite;

	private UUIText? BarCdText;

	private UUIExtendToggle? ToggleHourGlass;

	public UiBehaviorLevelSequence? UiLevelSequence;

	private int PostEffectHandle;

	private int ScreenEffectHandle;

	private float TotalCoolDownTime;

	private float CoolDownStartTime;

	private bool EnableCoolDown;

	private bool IsPhotographViewOpen;

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos.Add((0, typeof(UUIItem)));
		ComponentRegisterInfos.Add((1, typeof(UUIExtendToggle)));
		ComponentRegisterInfos.Add((2, typeof(UUIItem)));
		ComponentRegisterInfos.Add((3, typeof(UUISprite)));
		ComponentRegisterInfos.Add((4, typeof(UUIText)));
		if (!Info.Instance.IsInTouch())
		{
			ComponentRegisterInfos.Add((5, typeof(UUIItem)));
			ComponentRegisterInfos.Add((6, typeof(UUIItem)));
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__18))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeCreateImplement()
	{
		UiLevelSequence = new UiBehaviorLevelSequence(this);
		AddUiBehavior(UiLevelSequence);
	}

	protected override void OnStart()
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		base.OnStart();
		if (!Info.Instance.IsInTouch())
		{
			KeyItemPc?.RefreshAction("Link大招");
			KeyItemGp?.RefreshAction("Link大招");
			RefreshKeyItemVisible();
		}
		PanelCdRoot = GetItem(2);
		BarCdSprite = GetSprite(3);
		BarCdText = GetText(4);
		ToggleHourGlass = GetExtendToggle(1);
		UUIExtendToggle? toggleHourGlass = ToggleHourGlass;
		if (toggleHourGlass != null)
		{
			toggleHourGlass.OnPointDownCallBack.Bind((Action<EToggleState>)OnClicked);
		}
		PostEffectHandle = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(MathUtils.Instance.DefaultTransformDouble), "/Game/Aki/Effect/EffectGroup/Common/DA_Fx_Group_Post_ForTimeStop_White.DA_Fx_Group_Post_ForTimeStop_White", "BattleTimeDilationButton_effect", null, EEffectType.Scene, null, OnEffectLoaded, null, prepare: true);
		InputDistributeController.Instance.BindAction("Link大招", OnInputActive);
	}

	protected override void OnShowBattleChildView()
	{
		base.OnShowBattleChildView();
		EventSystem.Instance.Add(EEventName.BattleUiTimeDilationStateChanged, (Action)OnStateChanged);
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.OpenView, OnOpenView);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		OnStateChanged();
	}

	protected override void OnHideBattleChildView()
	{
		base.OnHideBattleChildView();
		EventSystem.Instance.Remove(EEventName.BattleUiTimeDilationStateChanged, (Action)OnStateChanged);
		EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(OnInputControllerChange));
		EventSystem.Instance.Remove(EEventName.OpenView, (Delegate)new Action<EUiViewName, int>(OnOpenView));
		EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnCloseView));
		EnableCoolDown = false;
	}

	public override void Tick(float delta)
	{
		if (EnableCoolDown && !(TotalCoolDownTime <= 0f))
		{
			double num = (double)TotalCoolDownTime - Time.Instance.WorldTime * TimeUtil.Instance.Millisecond + (double)CoolDownStartTime;
			double num2 = num / (double)TotalCoolDownTime;
			UUISprite? barCdSprite = BarCdSprite;
			if (barCdSprite != null)
			{
				barCdSprite.SetFillAmount((float)num2);
			}
			UUIText? barCdText = BarCdText;
			if (barCdText != null)
			{
				barCdText.SetText(num.ToString("F1"), true);
			}
		}
	}

	private void OnInputActive(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		if (GetActive() && actionType == InputDistributeDefine.EActionType.Press)
		{
			TriggerAction();
		}
	}

	private void OnClicked(EToggleState _)
	{
		TriggerAction();
	}

	private void OnInputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		RefreshKeyItemVisible();
	}

	private void TriggerAction()
	{
		Log.Instance.Info((ELogModule)35, (ELogAuthor)58, "[BattleTimeDilationButton]", default(ReadOnlySpan<(string, object)>));
		switch (BattleUiModel.Instance.CurrentTimeDilationSkillState)
		{
		case ETimeDilationSkillState.Ready:
			BattleUiModel.Instance.SetTimeDilationState(ETimeDilationSkillState.InUse);
			break;
		case ETimeDilationSkillState.InUse:
			BattleUiModel.Instance.SetTimeDilationState(ETimeDilationSkillState.CD);
			break;
		case ETimeDilationSkillState.CD:
			ScrollingTipsController.Instance.ShowTipsByTextId("PhotoFightTimeSlowNotReady");
			break;
		}
	}

	private void ClearAction()
	{
		Log.Instance.Info((ELogModule)35, (ELogAuthor)58, "[BattleTimeDilationButton]ClearAction", default(ReadOnlySpan<(string, object)>));
		if (PostEffectHandle != 0)
		{
			EffectSystem.Instance.StopEffectById(PostEffectHandle, "[BattleTimeDilationButton]ClearAction", immediately: true);
			PostEffectHandle = 0;
		}
		if (ScreenEffectHandle != 0)
		{
			ScreenEffectModel.Instance.EndScreenEffect(ScreenEffectHandle);
			ScreenEffectHandle = 0;
		}
		if (BattleUiModel.Instance.CurrentTimeDilationSkillState == ETimeDilationSkillState.InUse)
		{
			BattleUiModel.Instance.SetTimeDilationState(ETimeDilationSkillState.CD);
		}
	}

	private void OnStateChanged()
	{
		switch (BattleUiModel.Instance.CurrentTimeDilationSkillState)
		{
		case ETimeDilationSkillState.Ready:
		{
			EnableCoolDown = false;
			UUIItem? panelCdRoot2 = PanelCdRoot;
			if (panelCdRoot2 != null)
			{
				panelCdRoot2.SetUIActive(false);
			}
			PlayShowAnim();
			break;
		}
		case ETimeDilationSkillState.InUse:
		{
			EnableCoolDown = false;
			UUIItem? panelCdRoot3 = PanelCdRoot;
			if (panelCdRoot3 != null)
			{
				panelCdRoot3.SetUIActive(false);
			}
			PlayLoopAnim();
			FightPhotoLogReport();
			break;
		}
		case ETimeDilationSkillState.CD:
		{
			EnableCoolDown = true;
			UUIItem? panelCdRoot = PanelCdRoot;
			if (panelCdRoot != null)
			{
				panelCdRoot.SetUIActive(true);
			}
			CoolDownStartTime = BattleUiModel.Instance.TimeDilationCoolDownStartTime;
			TotalCoolDownTime = BattleUiModel.Instance.TimeDilationSkillCdTime;
			PlayCloseAnim();
			break;
		}
		}
		UpdateAllEffectState();
	}

	private void FightPhotoLogReport()
	{
		FightPhotoTimeDilationLogEvent fightPhotoTimeDilationLogEvent = new FightPhotoTimeDilationLogEvent();
		FightPhotoLevelData currentLevelData = FightPhotoController.Instance.GetActivityData().GetCurrentLevelData();
		fightPhotoTimeDilationLogEvent.inst_id = currentLevelData.InstanceId;
		fightPhotoTimeDilationLogEvent.inst_diff = (currentLevelData.IsDifficulty ? 1 : 0);
		fightPhotoTimeDilationLogEvent.trace_id = CreatureModel.Instance.GetSceneTraceId().ToString();
		LogReportController.Instance.LogReport(fightPhotoTimeDilationLogEvent);
	}

	public void PlayShowAnim()
	{
		if (!UiLevelSequence.HasSequenceNameInPlaying("Start"))
		{
			if (UiLevelSequence.IsInSequence())
			{
				UiLevelSequence.StopPrevSequence(needEvent: false, toLastFrame: true);
			}
			UiLevelSequence.PlaySequence("Start");
		}
	}

	public void PlayLoopAnim()
	{
		if (!UiLevelSequence.HasSequenceNameInPlaying("Loop"))
		{
			if (UiLevelSequence.IsInSequence())
			{
				UiLevelSequence.StopPrevSequence(needEvent: false, toLastFrame: true);
			}
			UiLevelSequence.PlaySequence("Loop");
		}
	}

	public void PlayCloseAnim()
	{
		if (!UiLevelSequence.HasSequenceNameInPlaying("Close"))
		{
			if (UiLevelSequence.IsInSequence())
			{
				UiLevelSequence.StopPrevSequence(needEvent: false, toLastFrame: true);
			}
			UiLevelSequence.PlaySequence("Close");
		}
	}

	private void RefreshKeyItemVisible()
	{
		KeyItemPc?.SetUiActive(Info.Instance.IsInKeyBoard());
		KeyItemGp?.SetUiActive(Info.Instance.IsInGamepad());
	}

	protected override void OnBeforeDestroy()
	{
		ClearAction();
		InputDistributeController.Instance.UnBindAction("Link大招", OnInputActive);
	}

	private void OnEffectLoaded(ELoadEffectResult result, int handle)
	{
		if (result == ELoadEffectResult.Success)
		{
			UpdateEffectState(handle);
		}
	}

	private void OnOpenView(EUiViewName viewName, int viewId)
	{
		if (!(viewName != EUiViewName.FightPhotographView))
		{
			IsPhotographViewOpen = true;
			OnStateChanged();
		}
	}

	private void OnCloseView(EUiViewName viewName, int viewId)
	{
		if (!(viewName != EUiViewName.FightPhotographView))
		{
			IsPhotographViewOpen = false;
			OnStateChanged();
		}
	}

	private void UpdateAllEffectState()
	{
		UpdateEffectState(PostEffectHandle);
		UpdateScreenEffect();
	}

	private void UpdateEffectState(int handle)
	{
		if (!EffectSystem.Instance.IsValid(handle))
		{
			return;
		}
		if (IsPhotographViewOpen)
		{
			EffectSystem.Instance.SetEffectHidden(handle, bHidden: true);
			return;
		}
		switch (BattleUiModel.Instance.CurrentTimeDilationSkillState)
		{
		case ETimeDilationSkillState.InUse:
			EffectSystem.Instance.ReplayEffect(handle, "[BattleTimeDilationButton.ReplayEffect]", (Nullable)null);
			EffectSystem.Instance.SetEffectHidden(handle, bHidden: false);
			break;
		case ETimeDilationSkillState.Ready:
		case ETimeDilationSkillState.CD:
			EffectSystem.Instance.SetEffectHidden(handle, bHidden: true);
			break;
		}
	}

	private void UpdateScreenEffect()
	{
		if (ScreenEffectHandle != 0)
		{
			ScreenEffectModel.Instance.EndScreenEffect(ScreenEffectHandle);
		}
		if (!IsPhotographViewOpen && BattleUiModel.Instance.CurrentTimeDilationSkillState == ETimeDilationSkillState.InUse)
		{
			ScreenEffectHandle = ScreenEffectModel.Instance.PlayScreenEffect("/Game/Aki/Effect/DataAsset/ScreenDA/SD_Fight/Bigworld/DA_Fx_Screen_ForTimeStop_White.DA_Fx_Screen_ForTimeStop_White");
		}
	}
}
