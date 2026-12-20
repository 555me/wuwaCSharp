using System;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.NewWorld.Character.Common.Component.Explore;
using CSharpScript.Game.Render.Effect.ScreenEffectSystem;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;

public class TakePicturesWithTimeScaleChildQuestNode : TickBehaviorNode
{
	private const string POST_EFFECT_PATH = "/Game/Aki/Effect/EffectGroup/Common/DA_Fx_Group_Post_ForTimeStop_White.DA_Fx_Group_Post_ForTimeStop_White";

	private const string SCREEN_EFFECT_PATH = "/Game/Aki/Effect/DataAsset/ScreenDA/SD_Fight/Bigworld/DA_Fx_Screen_ForTimeStop_White.DA_Fx_Screen_ForTimeStop_White";

	public Nullable TipType;

	public IPhotographCondition? PhotographCondition;

	public ICameraCondition? CameraCondition;

	private bool LastStateIsCanFinishTask;

	private bool IsInAutoViewFinderState;

	private bool IsForceUpdate;

	private int PostEffectHandle;

	private int ScreenEffectHandle;

	private bool IsPhotographViewOpen;

	private ExploreHighlightRequestHandle HighlightRequestHandle;

	public TakePicturesWithTimeScaleChildQuestNode(int nodeId)
		: base(nodeId)
	{
	}

	protected override bool OnCreate(IBtNode nodeConfig)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if (!base.OnCreate(nodeConfig))
		{
			return false;
		}
		IChildQuestBtNode val = (IChildQuestBtNode)(object)((nodeConfig is IChildQuestBtNode) ? nodeConfig : null);
		if (val == null)
		{
			return false;
		}
		IQuestCondition condition = val.Condition;
		ITimeScaledPhotograph val2 = (ITimeScaledPhotograph)(object)((condition is ITimeScaledPhotograph) ? condition : null);
		if (val2 == null)
		{
			return false;
		}
		TipType = val2.ViewFinderTip;
		PhotographCondition = val2.PhotographCondition;
		if (val2.CameraCondition.Condition.Conditions.Count != 0)
		{
			CameraCondition = val2.CameraCondition;
		}
		IsInAutoViewFinderState = false;
		PostEffectHandle = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(MathUtils.Instance.DefaultTransformDouble), "/Game/Aki/Effect/EffectGroup/Common/DA_Fx_Group_Post_ForTimeStop_White.DA_Fx_Group_Post_ForTimeStop_White", "TackPictureQuest_effect", null, EEffectType.Scene, null, OnEffectLoaded, null, prepare: true);
		FightPhotoModel.Instance.IsNewTaskCreated = true;
		return true;
	}

	protected override void AddEventsOnChildQuestStart()
	{
		base.AddEventsOnChildQuestStart();
		EventSystem.Instance.Add(EEventName.NotifyBtFightPhotoTaskFinish, (Action)OnFightPhotoTaskFinish);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.OpenView, OnOpenView);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
	}

	protected override void RemoveEventsOnChildQuestEnd()
	{
		base.RemoveEventsOnChildQuestEnd();
		EventSystem.Instance.Remove(EEventName.NotifyBtFightPhotoTaskFinish, (Action)OnFightPhotoTaskFinish);
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.OpenView, OnOpenView);
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnCloseView);
	}

	protected override void OnTick(float delta)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Invalid comparison between Unknown and I4
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Invalid comparison between Unknown and I4
		if (PhotographController.Instance.CheckIfInFightPhotographCamera())
		{
			if (LastStateIsCanFinishTask)
			{
				LastStateIsCanFinishTask = false;
				EventSystem.Instance.Emit(EEventName.OnNeedShowFightPhotoFocus, p1: false);
			}
		}
		else
		{
			if (TipType == (Nullable)0)
			{
				return;
			}
			if (FightPhotoModel.Instance.CheckRoleInCamera(PhotographCondition) && FightPhotoModel.Instance.CheckPhotographCondition(PhotographCondition))
			{
				if (IsForceUpdate || !LastStateIsCanFinishTask)
				{
					EventSystem.Instance.Emit(EEventName.OnNeedShowFightPhotoFocus, p1: true);
					EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "PhotoBattleStartFocus");
					HighLightExploreSkill(isHighLight: true);
					LastStateIsCanFinishTask = true;
					IsForceUpdate = false;
					if ((int)TipType.GetValueOrDefault() == 2)
					{
						PhotographModel.Instance.SetPhotographTimeDilation(BattleUiModel.Instance.TimeDilationSkillRatio);
						IsInAutoViewFinderState = true;
						UpdateAllEffectState();
					}
				}
			}
			else if (IsForceUpdate || LastStateIsCanFinishTask)
			{
				EventSystem.Instance.Emit(EEventName.OnNeedShowFightPhotoFocus, p1: false);
				HighLightExploreSkill(isHighLight: false);
				LastStateIsCanFinishTask = false;
				IsForceUpdate = false;
				if ((int)TipType.GetValueOrDefault() == 2)
				{
					PhotographModel.Instance.SetPhotographTimeDilation(1f);
					AudioSystem.Instance.SetState("game_sys_fightphoto", "none", true);
					IsInAutoViewFinderState = false;
					UpdateAllEffectState();
				}
			}
		}
	}

	private void HighLightExploreSkill(bool isHighLight)
	{
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		object obj;
		if (baseCharacter == null)
		{
			obj = null;
		}
		else
		{
			CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
			if (characterActorComponent == null)
			{
				obj = null;
			}
			else
			{
				Entity entity = ((EntityComponent)characterActorComponent).Entity;
				obj = ((entity != null) ? entity.GetComponent<CharacterExploreComponent>() : null);
			}
		}
		CharacterExploreComponent characterExploreComponent = (CharacterExploreComponent)obj;
		if (characterExploreComponent != null)
		{
			if (isHighLight)
			{
				HighlightRequestHandle = characterExploreComponent.RequestExploreSkillHighlight(ExploreHighlightRequestSourceContext.Gameplay(), 1029, -1f, needRevertSkill: false, "系统.活动.拍照活动.时停技能高亮");
			}
			else if (HighlightRequestHandle.IsValid)
			{
				characterExploreComponent.CancelExploreHighlightRequest(HighlightRequestHandle);
				HighlightRequestHandle = ExploreHighlightRequestHandle.Invalid;
			}
		}
	}

	public int? GetTargetRoleId()
	{
		IPhotographCondition photographCondition = PhotographCondition;
		if (photographCondition != null)
		{
			IPhotographTarget target = photographCondition.Target;
			IPhotographTargetPlayer val = (IPhotographTargetPlayer)(object)((target is IPhotographTargetPlayer) ? target : null);
			if (val != null)
			{
				return val.RoleId;
			}
		}
		return null;
	}

	private void UpdateAllEffectState()
	{
		UpdatePostEffect();
		UpdateScreenEffect();
	}

	private void UpdatePostEffect()
	{
		if (EffectSystem.Instance.IsValid(PostEffectHandle))
		{
			if (IsInAutoViewFinderState && !IsPhotographViewOpen)
			{
				EffectSystem.Instance.ReplayEffect(PostEffectHandle, "[TackPictureQuest.ReplayEffect]", (Nullable)null);
				EffectSystem.Instance.SetEffectHidden(PostEffectHandle, bHidden: false);
			}
			else
			{
				EffectSystem.Instance.SetEffectHidden(PostEffectHandle, bHidden: true);
			}
		}
	}

	private void UpdateScreenEffect()
	{
		if (ScreenEffectHandle != 0)
		{
			ScreenEffectModel.Instance.EndScreenEffect(ScreenEffectHandle);
		}
		if (IsInAutoViewFinderState && !IsPhotographViewOpen)
		{
			ScreenEffectHandle = ScreenEffectModel.Instance.PlayScreenEffect("/Game/Aki/Effect/DataAsset/ScreenDA/SD_Fight/Bigworld/DA_Fx_Screen_ForTimeStop_White.DA_Fx_Screen_ForTimeStop_White");
		}
	}

	private void OnFightPhotoTaskFinish()
	{
		SubmitNode();
	}

	private void OnEffectLoaded(ELoadEffectResult result, int handle)
	{
		if (result == ELoadEffectResult.Success)
		{
			UpdatePostEffect();
		}
	}

	private void OnOpenView(EUiViewName viewName, int viewId)
	{
		if (!(viewName != EUiViewName.FightPhotographView))
		{
			IsPhotographViewOpen = true;
			UpdateAllEffectState();
		}
	}

	private void OnCloseView(EUiViewName viewName, int viewId)
	{
		if (!(viewName != EUiViewName.FightPhotographView))
		{
			IsPhotographViewOpen = false;
			UpdateAllEffectState();
		}
	}

	protected override void OnEnd(bool bFinished)
	{
		if (IsInAutoViewFinderState)
		{
			PhotographModel.Instance.SetPhotographTimeDilation(1f);
		}
		HighLightExploreSkill(isHighLight: false);
		IsInAutoViewFinderState = false;
		if (PostEffectHandle != 0)
		{
			EffectSystem.Instance.StopEffectById(PostEffectHandle, "[TackPictureQuest]OnEnd", immediately: true);
			PostEffectHandle = 0;
		}
		if (ScreenEffectHandle != 0)
		{
			ScreenEffectModel.Instance.EndScreenEffect(ScreenEffectHandle);
			ScreenEffectHandle = 0;
		}
		base.OnEnd(bFinished);
	}
}
