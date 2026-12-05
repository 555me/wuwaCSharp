using System;
using AkiClient.Game.Aki.Render.RuntimeBP.Battle;
using UnrealEngine;
using UnrealEngine.Extension;

namespace CSharpScript.Game.Render;

public class WuYinQuBattleStateIdleToFighting(WuYinQuBattleActor Owner, EWuYinQuBattleState State, StateMachine<WuYinQuBattleActor, EWuYinQuBattleState>? StateMachine = null) : WuYinQuBattleStateBase(Owner, State, StateMachine)
{
	private float Timer;

	private ULevelSequence? SeqenceData;

	private int SeqenceDataLoading = -1;

	protected override void OnEnter(EWuYinQuBattleState? lastState)
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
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
		Log.Instance.Info((ELogModule)76, (ELogAuthor)39, "进入Idle2Fighting的过度状态时没有Sequence资源，开始资源加载。", new ReadOnlySpan<(string, object)>(("WuYinQuBattleActor", (object)((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner)));
		string text = ((object)((ALevelSequenceActor)levelSequenceActor).LevelSequence.AssetPathName/*cast due to constrained. prefix*/).ToString();
		SeqenceDataLoading = ResourceSystem.Instance.LoadAsync<ULevelSequence>(text, (Action<ULevelSequence, string>)((ULevelSequence? data, string _) =>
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
				Log.Instance.Error((ELogModule)76, (ELogAuthor)39, "进入Idle2Fighting的过度状态时没有Sequence资源，资源加载失败。", new ReadOnlySpan<(string, object)>(("WuYinQuBattleActor", (object)((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner)));
			}
		}), 100, "js_undefined");
	}

	private void OnEnterAsync()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)76, (ELogAuthor)11, "进入Idle2Fighting的过度状态", default(ReadOnlySpan<(string, object)>));
		((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner.当前状态 = "静止状态到战斗阶段1";
		PDA_WuYinQuBattleData_C wuYinQuFightingData = ((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner.WuYinQuFightingData;
		FVectorDouble val = ((AActor)((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner).D_K2_GetActorLocation();
		RenderModuleController.Instance.AddBattleReference(val);
		AKuroLevelSequenceActor kuroLevelSequenceActor = ((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner.GetKuroLevelSequenceActor();
		if (kuroLevelSequenceActor != null && ((UnrealObject)kuroLevelSequenceActor).IsValid())
		{
			ULevelSequence sequence = ((ALevelSequenceActor)kuroLevelSequenceActor).GetSequence();
			if (sequence != null && ((UnrealObject)sequence).IsValid())
			{
				ULevelSequencePlayer sequencePlayer = ((ALevelSequenceActor)kuroLevelSequenceActor).SequencePlayer;
				if (sequencePlayer != null && ((UnrealObject)sequencePlayer).IsValid())
				{
					if (((UMovieSceneSequencePlayer)((ALevelSequenceActor)kuroLevelSequenceActor).SequencePlayer).IsPlaying())
					{
						((UMovieSceneSequencePlayer)((ALevelSequenceActor)kuroLevelSequenceActor).SequencePlayer).Stop();
					}
					((UMovieSceneSequencePlayer)((ALevelSequenceActor)kuroLevelSequenceActor).SequencePlayer).Play();
					((UMovieSceneSequencePlayer)((ALevelSequenceActor)kuroLevelSequenceActor).SequencePlayer).JumpToMarkedFrame("FightingStart1");
				}
			}
		}
		if (!(wuYinQuFightingData.IdleToFightingTransitionTime <= 0f))
		{
			UCurveFloat? idleToFightingCurve = wuYinQuFightingData.IdleToFightingCurve;
			if (idleToFightingCurve != null && ((UnrealObject)idleToFightingCurve).IsValid())
			{
				Timer = 0f;
				UMaterialParameterCollection globalMPC = ((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner.WuYinQuFightingData.GlobalMPC;
				if (globalMPC != null)
				{
					UWorld world = UObjectExtensions.GetWorld((UObject)(object)((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner);
					FName globalLandscapeCenterAndIntensity = WuYinQuBattleNameDefines.GlobalLandscapeCenterAndIntensity;
					FLinearColor val2 = new FLinearColor((float)val.X, (float)val.Y, (float)val.Z, 1f);
					UKismetMaterialLibrary.SetVectorParameterValue((UObject)(object)world, globalMPC, globalLandscapeCenterAndIntensity, ref val2);
					UWorld world2 = UObjectExtensions.GetWorld((UObject)(object)((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner);
					FName globalLandscapeRadiusAndHardness = WuYinQuBattleNameDefines.GlobalLandscapeRadiusAndHardness;
					val2 = new FLinearColor(0f, 0.0001f, 0f, 0f);
					UKismetMaterialLibrary.SetVectorParameterValue((UObject)(object)world2, globalMPC, globalLandscapeRadiusAndHardness, ref val2);
					UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)UObjectExtensions.GetWorld((UObject)(object)((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner), globalMPC, WuYinQuBattleNameDefines.GlobalBlackStoneErosion, 0f);
				}
				return;
			}
		}
		((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).StateMachine?.Switch(EWuYinQuBattleState.Fighting1);
	}

	protected override void OnUpdate(float delta)
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		if (Timer > ((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner.WuYinQuFightingData.IdleToFightingTransitionTime)
		{
			((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).StateMachine.Switch(EWuYinQuBattleState.Fighting1);
			return;
		}
		Timer += delta / 1000f;
		float num = MathUtils.Instance.Clamp(Timer / ((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner.WuYinQuFightingData.IdleToFightingTransitionTime, 0f, 1f);
		float num2 = MathUtils.Instance.Clamp(((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner.WuYinQuFightingData.IdleToFightingCurve.GetFloatValue(num), 0f, 1f);
		PDA_WuYinQuBattleData_C? wuYinQuFightingData = ((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner.WuYinQuFightingData;
		float floatValue = wuYinQuFightingData.LandscapeShowingRadiusCurve.GetFloatValue(num);
		UMaterialParameterCollection globalMPC = wuYinQuFightingData.GlobalMPC;
		if (globalMPC != null)
		{
			FVectorDouble val = ((AActor)((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner).D_K2_GetActorLocation();
			UWorld world = UObjectExtensions.GetWorld((UObject)(object)((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner);
			FName globalLandscapeCenterAndIntensity = WuYinQuBattleNameDefines.GlobalLandscapeCenterAndIntensity;
			FLinearColor val2 = new FLinearColor((float)val.X, (float)val.Y, (float)val.Z, 1f);
			UKismetMaterialLibrary.SetVectorParameterValue((UObject)(object)world, globalMPC, globalLandscapeCenterAndIntensity, ref val2);
			UWorld world2 = UObjectExtensions.GetWorld((UObject)(object)((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner);
			FName globalLandscapeRadiusAndHardness = WuYinQuBattleNameDefines.GlobalLandscapeRadiusAndHardness;
			val2 = new FLinearColor(floatValue, 0.0001f, 0f, 0f);
			UKismetMaterialLibrary.SetVectorParameterValue((UObject)(object)world2, globalMPC, globalLandscapeRadiusAndHardness, ref val2);
			UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)UObjectExtensions.GetWorld((UObject)(object)((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner), globalMPC, WuYinQuBattleNameDefines.GlobalBlackStoneErosion, num2);
		}
	}

	protected override void OnExit(EWuYinQuBattleState lastState)
	{
		Log.Instance.Info((ELogModule)76, (ELogAuthor)11, "退出Idle2Fighting的过度状态", default(ReadOnlySpan<(string, object)>));
		SeqenceData = null;
		if (SeqenceDataLoading != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(SeqenceDataLoading);
			SeqenceDataLoading = -1;
			Log.Instance.Error((ELogModule)76, (ELogAuthor)39, "退出Idle2Fighting的过度状态时还在加载资源，取消资源加载", default(ReadOnlySpan<(string, object)>));
		}
	}
}
