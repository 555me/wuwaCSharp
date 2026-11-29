using System;
using AkiClient.Game.Aki.Render.RuntimeBP.Battle;
using UnrealEngine;
using UnrealEngine.Extension;

namespace CSharpScript.Game.Render;

public class WuYinQuBattleStateFightingToFighting(WuYinQuBattleActor Owner, EWuYinQuBattleState State, StateMachine<WuYinQuBattleActor, EWuYinQuBattleState>? StateMachine = null) : WuYinQuBattleStateBase(Owner, State, StateMachine)
{
	protected float Timer;

	protected bool LastUseFlowmapSky;

	protected bool CurrentUseFlowmapSky;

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
		Log.Instance.Info((ELogModule)78, (ELogAuthor)39, "进入战斗过渡状态时没有Sequence资源，开始资源加载。", default(ReadOnlySpan<(string, object)>));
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
				Log.Instance.Error((ELogModule)78, (ELogAuthor)39, "进入战斗过渡状态时没有Sequence资源，资源加载失败。", new ReadOnlySpan<(string, object)>(("WuYinQuBattleActor", (object)((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner)));
			}
		}), 100, "js_undefined");
	}

	private void OnEnterAsync()
	{
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		Timer = 0f;
		EWuYinQuState lastBattleState = ((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner.GetLastBattleState();
		EWuYinQuState currentBattleState = ((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner.GetCurrentBattleState();
		string text = lastBattleState switch
		{
			EWuYinQuState.StateFighting1 => "战斗阶段1", 
			EWuYinQuState.StateFighting2 => "战斗阶段2", 
			EWuYinQuState.StateFighting3 => "战斗阶段3", 
			_ => "未知状态", 
		};
		AKuroLevelSequenceActor kuroLevelSequenceActor = ((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner.GetKuroLevelSequenceActor();
		string text2 = "未知状态";
		switch (currentBattleState)
		{
		case EWuYinQuState.StateFighting1:
		{
			text2 = "战斗阶段1";
			if (kuroLevelSequenceActor == null || !((UnrealObject)kuroLevelSequenceActor).IsValid())
			{
				break;
			}
			ULevelSequence sequence3 = ((ALevelSequenceActor)kuroLevelSequenceActor).GetSequence();
			if (sequence3 != null && ((UnrealObject)sequence3).IsValid())
			{
				ULevelSequencePlayer sequencePlayer3 = ((ALevelSequenceActor)kuroLevelSequenceActor).SequencePlayer;
				if (sequencePlayer3 != null && ((UnrealObject)sequencePlayer3).IsValid())
				{
					((UMovieSceneSequencePlayer)((ALevelSequenceActor)kuroLevelSequenceActor).SequencePlayer).JumpToMarkedFrame("FightingStart1");
					((UMovieSceneSequencePlayer)((ALevelSequenceActor)kuroLevelSequenceActor).SequencePlayer).Play();
				}
			}
			break;
		}
		case EWuYinQuState.StateFighting2:
		{
			text2 = "战斗阶段2";
			if (kuroLevelSequenceActor == null || !((UnrealObject)kuroLevelSequenceActor).IsValid())
			{
				break;
			}
			ULevelSequence sequence2 = ((ALevelSequenceActor)kuroLevelSequenceActor).GetSequence();
			if (sequence2 != null && ((UnrealObject)sequence2).IsValid())
			{
				ULevelSequencePlayer sequencePlayer2 = ((ALevelSequenceActor)kuroLevelSequenceActor).SequencePlayer;
				if (sequencePlayer2 != null && ((UnrealObject)sequencePlayer2).IsValid())
				{
					((UMovieSceneSequencePlayer)((ALevelSequenceActor)kuroLevelSequenceActor).SequencePlayer).JumpToMarkedFrame("FightingStart2");
					((UMovieSceneSequencePlayer)((ALevelSequenceActor)kuroLevelSequenceActor).SequencePlayer).Play();
				}
			}
			break;
		}
		case EWuYinQuState.StateFighting3:
		{
			text2 = "战斗阶段3";
			if (kuroLevelSequenceActor == null || !((UnrealObject)kuroLevelSequenceActor).IsValid())
			{
				break;
			}
			ULevelSequence sequence = ((ALevelSequenceActor)kuroLevelSequenceActor).GetSequence();
			if (sequence != null && ((UnrealObject)sequence).IsValid())
			{
				ULevelSequencePlayer sequencePlayer = ((ALevelSequenceActor)kuroLevelSequenceActor).SequencePlayer;
				if (sequencePlayer != null && ((UnrealObject)sequencePlayer).IsValid())
				{
					((UMovieSceneSequencePlayer)((ALevelSequenceActor)kuroLevelSequenceActor).SequencePlayer).JumpToMarkedFrame("FightingStart3");
					((UMovieSceneSequencePlayer)((ALevelSequenceActor)kuroLevelSequenceActor).SequencePlayer).Play();
				}
			}
			break;
		}
		}
		UMaterialParameterCollection globalMPC = ((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner.WuYinQuFightingData.GlobalMPC;
		PDA_WuYinQuBattleData_C wuYinQuFightingData = ((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner.WuYinQuFightingData;
		if (globalMPC != null)
		{
			FVectorDouble val = ((AActor)((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner).D_K2_GetActorLocation();
			UWorld world = UObjectExtensions.GetWorld((UObject)(object)((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner);
			FName globalLandscapeCenterAndIntensity = WuYinQuBattleNameDefines.GlobalLandscapeCenterAndIntensity;
			FLinearColor val2 = new FLinearColor((float)val.X, (float)val.Y, (float)val.Z, 1f);
			UKismetMaterialLibrary.SetVectorParameterValue((UObject)(object)world, globalMPC, globalLandscapeCenterAndIntensity, ref val2);
			UWorld world2 = UObjectExtensions.GetWorld((UObject)(object)((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner);
			FName globalLandscapeRadiusAndHardness = WuYinQuBattleNameDefines.GlobalLandscapeRadiusAndHardness;
			val2 = new FLinearColor(wuYinQuFightingData.LandscapeShowingRadiusCurve.GetFloatValue(1f), 0.0001f, 0f, 0f);
			UKismetMaterialLibrary.SetVectorParameterValue((UObject)(object)world2, globalMPC, globalLandscapeRadiusAndHardness, ref val2);
		}
		((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner.当前状态 = "从:" + text + "到:" + text2;
		Log.Instance.Info((ELogModule)78, (ELogAuthor)11, "进入战斗过度阶段", default(ReadOnlySpan<(string, object)>));
	}

	protected override void OnUpdate(float delta)
	{
		EWuYinQuState currentBattleState = ((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner.GetCurrentBattleState();
		if (Timer > ((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner.WuYinQuFightingData.FightingTransitionTime)
		{
			switch (currentBattleState)
			{
			case EWuYinQuState.StateFighting2:
				((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).StateMachine.Switch(EWuYinQuBattleState.Fighting2);
				return;
			case EWuYinQuState.StateFighting3:
				((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).StateMachine.Switch(EWuYinQuBattleState.Fighting3);
				return;
			}
			Log.Instance.Error((ELogModule)78, (ELogAuthor)11, "战斗过度状态错误!!!!", default(ReadOnlySpan<(string, object)>));
		}
		Timer += delta / 1000f;
	}

	protected override void OnExit(EWuYinQuBattleState lastState)
	{
		Log.Instance.Info((ELogModule)78, (ELogAuthor)11, "退出战斗过度阶段", default(ReadOnlySpan<(string, object)>));
		SeqenceData = null;
		if (SeqenceDataLoading != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(SeqenceDataLoading);
			SeqenceDataLoading = -1;
			Log.Instance.Error((ELogModule)78, (ELogAuthor)39, "退出战斗过渡状态时还在加载资源，取消资源加载", default(ReadOnlySpan<(string, object)>));
		}
	}
}
