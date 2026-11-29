using System;
using AkiClient.Game.Aki.Render.RuntimeBP.Battle;
using UnrealEngine;
using UnrealEngine.Extension;

namespace CSharpScript.Game.Render;

public class WuYinQuBattleStateFightingToIdle(WuYinQuBattleActor Owner, EWuYinQuBattleState State, StateMachine<WuYinQuBattleActor, EWuYinQuBattleState>? StateMachine = null) : WuYinQuBattleStateBase(Owner, State, StateMachine)
{
	private float Timer;

	private ULevelSequence? SeqenceData;

	private int SeqenceDataLoading = -1;

	protected override void OnEnter(EWuYinQuBattleState? lastState)
	{
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		AKuroLevelSequenceActor levelSequenceActor = ((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner.GetKuroLevelSequenceActor();
		if (levelSequenceActor == null || !((UnrealObject)levelSequenceActor).IsValid())
		{
			return;
		}
		ULevelSequencePlayer sequencePlayer = ((ALevelSequenceActor)levelSequenceActor).SequencePlayer;
		if (sequencePlayer == null || !((UnrealObject)sequencePlayer).IsValid())
		{
			return;
		}
		SeqenceData = ((ALevelSequenceActor)levelSequenceActor).GetSequence();
		ULevelSequence? seqenceData = SeqenceData;
		if (seqenceData != null && ((UnrealObject)seqenceData).IsValid())
		{
			((ALevelSequenceActor)levelSequenceActor).SetSequence(SeqenceData);
			OnEnterAsync();
			return;
		}
		Log.Instance.Info((ELogModule)78, (ELogAuthor)39, "进入Fighting2Idle过度状态没有Sequence资源，开始资源加载。", default(ReadOnlySpan<(string, object)>));
		SeqenceDataLoading = ResourceSystem.Instance.LoadAsync<ULevelSequence>(((object)((ALevelSequenceActor)levelSequenceActor).LevelSequence.AssetPathName/*cast due to constrained. prefix*/).ToString(), (Action<ULevelSequence, string>)((ULevelSequence? data, string path) =>
		{
			SeqenceDataLoading = -1;
			if (data != null && ((UnrealObject)data).IsValid())
			{
				SeqenceData = data;
				((ALevelSequenceActor)levelSequenceActor).SetSequence(SeqenceData);
				OnEnterAsync();
			}
			else
			{
				Log.Instance.Error((ELogModule)78, (ELogAuthor)39, "进入Fighting2Idle过度状态没有Sequence资源，资源加载失败。", new ReadOnlySpan<(string, object)>(("WuYinQuBattleActor", (object)((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner)));
			}
		}), 100, "js_undefined");
	}

	private void OnEnterAsync()
	{
		Log.Instance.Info((ELogModule)78, (ELogAuthor)11, "进入Fighting2Idle过度状态", default(ReadOnlySpan<(string, object)>));
		RenderModuleController.Instance.DecBattleReference();
		((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner.当前状态 = "战斗阶段到静止状态";
		PDA_WuYinQuBattleData_C wuYinQuFightingData = ((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner.WuYinQuFightingData;
		AKuroLevelSequenceActor kuroLevelSequenceActor = ((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner.GetKuroLevelSequenceActor();
		if (kuroLevelSequenceActor != null && ((UnrealObject)kuroLevelSequenceActor).IsValid())
		{
			ULevelSequence sequence = ((ALevelSequenceActor)kuroLevelSequenceActor).GetSequence();
			if (sequence != null && ((UnrealObject)sequence).IsValid())
			{
				ULevelSequencePlayer sequencePlayer = ((ALevelSequenceActor)kuroLevelSequenceActor).SequencePlayer;
				if (sequencePlayer != null && ((UnrealObject)sequencePlayer).IsValid())
				{
					((UMovieSceneSequencePlayer)((ALevelSequenceActor)kuroLevelSequenceActor).SequencePlayer).Play();
					((UMovieSceneSequencePlayer)((ALevelSequenceActor)kuroLevelSequenceActor).SequencePlayer).JumpToMarkedFrame("FightingOverStart");
				}
			}
		}
		if (!(wuYinQuFightingData.FightingToIdleTransitionTime <= 0f))
		{
			UCurveFloat? fightingToIdleCurve = wuYinQuFightingData.FightingToIdleCurve;
			if (fightingToIdleCurve != null && ((UnrealObject)fightingToIdleCurve).IsValid())
			{
				Timer = 0f;
				return;
			}
		}
		((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).StateMachine.Switch(EWuYinQuBattleState.Idle);
	}

	protected override void OnUpdate(float delta)
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		if (Timer > ((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner.WuYinQuFightingData.FightingToIdleTransitionTime)
		{
			((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).StateMachine?.Switch(EWuYinQuBattleState.Idle);
			return;
		}
		Timer += delta / 1000f;
		float num = MathUtils.Instance.Clamp(Timer / ((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner.WuYinQuFightingData.FightingToIdleTransitionTime, 0f, 1f);
		float num2 = MathUtils.Instance.Clamp(((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner.WuYinQuFightingData.FightingToIdleCurve.GetFloatValue(num), 0f, 1f);
		PDA_WuYinQuBattleData_C wuYinQuFightingData = ((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner.WuYinQuFightingData;
		UMaterialParameterCollection globalMPC = wuYinQuFightingData.GlobalMPC;
		if (globalMPC != null)
		{
			float floatValue = wuYinQuFightingData.LandscapeFadingRadiusCurve.GetFloatValue(num);
			FVectorDouble val = ((AActor)((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner).D_K2_GetActorLocation();
			UWorld world = UObjectExtensions.GetWorld((UObject)(object)((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner);
			FName globalLandscapeCenterAndIntensity = WuYinQuBattleNameDefines.GlobalLandscapeCenterAndIntensity;
			FLinearColor val2 = new FLinearColor((float)val.X, (float)val.Y, (float)val.Z, 1f);
			UKismetMaterialLibrary.SetVectorParameterValue((UObject)(object)world, globalMPC, globalLandscapeCenterAndIntensity, ref val2);
			UWorld world2 = UObjectExtensions.GetWorld((UObject)(object)((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner);
			FName globalLandscapeRadiusAndHardness = WuYinQuBattleNameDefines.GlobalLandscapeRadiusAndHardness;
			val2 = new FLinearColor(floatValue, 0.0001f, 0f, 0f);
			UKismetMaterialLibrary.SetVectorParameterValue((UObject)(object)world2, globalMPC, globalLandscapeRadiusAndHardness, ref val2);
			UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)UObjectExtensions.GetWorld((UObject)(object)((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner), globalMPC, WuYinQuBattleNameDefines.GlobalBlackStoneErosion, 1f - num2);
		}
	}

	protected override void OnExit(EWuYinQuBattleState lastState)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)78, (ELogAuthor)11, "退出Fighting2Idle过度状态", default(ReadOnlySpan<(string, object)>));
		UMaterialParameterCollection globalMPC = ((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner.WuYinQuFightingData.GlobalMPC;
		if (globalMPC != null)
		{
			FVectorDouble val = ((AActor)((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner).D_K2_GetActorLocation();
			UWorld world = UObjectExtensions.GetWorld((UObject)(object)((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner);
			FName globalLandscapeCenterAndIntensity = WuYinQuBattleNameDefines.GlobalLandscapeCenterAndIntensity;
			FLinearColor val2 = new FLinearColor((float)val.X, (float)val.Y, (float)val.Z, 0f);
			UKismetMaterialLibrary.SetVectorParameterValue((UObject)(object)world, globalMPC, globalLandscapeCenterAndIntensity, ref val2);
		}
		SeqenceData = null;
		if (SeqenceDataLoading != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(SeqenceDataLoading);
			SeqenceDataLoading = -1;
			Log.Instance.Error((ELogModule)78, (ELogAuthor)39, "退出Fighting2Idle过度状态时还在加载资源，取消资源加载", default(ReadOnlySpan<(string, object)>));
		}
	}
}
