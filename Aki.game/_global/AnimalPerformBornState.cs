using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Data.Entity.Struct;
using CSharpScript.Game.World.Define;
using UnrealEngine;

public class AnimalPerformBornState : AnimalPerformStateBase
{
	protected enum EAnimalBornMontagePhase
	{
		None,
		Start,
		Loop,
		Branch,
		End,
		Finish
	}

	private const float DEFAULT_BLEND_OUT_TIME = 0.5f;

	protected BasePerformComponent? PerformComp;

	protected BaseTagComponent? TagComp;

	protected CharacterAnimationComponent? AnimComp;

	protected CreatureDataComponent? CreatureData;

	protected AnimalBornMontageInfo? BornMontageInfo;

	protected EAnimalBornMontagePhase BornMontagePhase;

	protected TimerHandle? TimerHandle;

	protected Action? BornEndMontageCallback;

	public AnimalPerformBornState(Entity owner, EAnimalPerformState state, StateMachine<Entity, EAnimalPerformState>? stateMachine = null)
		: base(owner, state, stateMachine)
	{
	}

	protected override void OnStart()
	{
		Entity owner = ((StateBase<Entity, EAnimalPerformState>)(object)this).Owner;
		PerformComp = ((owner != null) ? owner.GetComponent<BasePerformComponent>() : null);
		Entity owner2 = ((StateBase<Entity, EAnimalPerformState>)(object)this).Owner;
		TagComp = ((owner2 != null) ? owner2.GetComponent<BaseTagComponent>() : null);
		Entity owner3 = ((StateBase<Entity, EAnimalPerformState>)(object)this).Owner;
		AnimComp = ((owner3 != null) ? owner3.GetComponent<CharacterAnimationComponent>() : null);
		Entity owner4 = ((StateBase<Entity, EAnimalPerformState>)(object)this).Owner;
		CreatureData = ((owner4 != null) ? owner4.GetComponent<CreatureDataComponent>() : null);
		if (!(!(EntityComponent)(object)PerformComp) && !(!(EntityComponent)(object)TagComp))
		{
			TagComp.AddTag(GameplayTagDefine.EGameplayTagId["动物.Common.状态标识.出生表现"]);
			InitBornMontageInfo();
			if (BornMontageInfo == null)
			{
				FinishBornPerformance();
			}
		}
	}

	protected override void OnExit(EAnimalPerformState nextState)
	{
		TagComp.AddTag(GameplayTagDefine.EGameplayTagId["动物.Common.状态标识.交互.站起"]);
		TagComp.RemoveTag(GameplayTagDefine.EGameplayTagId["动物.Common.状态标识.出生表现"]);
		AbortBornMontage();
	}

	protected void InitBornMontageInfo()
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		BaseTagComponent? tagComp = TagComp;
		if (tagComp == null || !tagComp.HasTag(GameplayTagDefine.EGameplayTagId["动物.Common.状态标识.休闲"]))
		{
			return;
		}
		CreatureDataComponent? creatureData = CreatureData;
		object obj;
		if (creatureData == null)
		{
			obj = null;
		}
		else
		{
			SModelConfig modelConfig = creatureData.GetModelConfig();
			obj = ((modelConfig != null) ? ((FSoftObjectPtr)modelConfig.蓝图).ToAssetPathName() : null);
		}
		string text = (string)obj;
		if (text == null || text.Length < 2)
		{
			return;
		}
		string bpPath = text.Substring(0, text.Length - 2);
		List<AnimalStandbyMontage> animalStandbyMontageData = AnimalStandbyMontageConfig.Instance.GetAnimalStandbyMontageData(bpPath);
		if (animalStandbyMontageData == null || animalStandbyMontageData.Count == 0)
		{
			return;
		}
		foreach (AnimalStandbyMontage item in animalStandbyMontageData)
		{
			AnimalStandbyMontage current = item;
			int tagIdByName = GameplayTagUtils.GetTagIdByName(current.Tag);
			BaseTagComponent? tagComp2 = TagComp;
			if (tagComp2 != null && tagComp2.HasTag(tagIdByName))
			{
				AnimalBornMontageInfo animalBornMontageInfo = new AnimalBornMontageInfo();
				animalBornMontageInfo.Init(current);
				if (animalBornMontageInfo.IsConfigValid())
				{
					BornMontageInfo = animalBornMontageInfo;
				}
				break;
			}
		}
		if (BornMontageInfo != null)
		{
			TryLoadBornMontageAsset(BornMontageInfo.StartPath, EAnimalBornMontagePhase.Start);
			TryLoadBornMontageAsset(BornMontageInfo.LoopPath, EAnimalBornMontagePhase.Loop);
			TryLoadBornMontageAsset(BornMontageInfo.EndPath, EAnimalBornMontagePhase.End);
			TryLoadBornBranchMontageAssets(BornMontageInfo.BranchPathList);
		}
	}

	protected void TryLoadBornMontageAsset(string? path, EAnimalBornMontagePhase phase)
	{
		switch (path)
		{
		case null:
		case "":
		case "None":
			MarkAssetLoadedComplete(null, phase);
			WaitAssetLoadedComplete();
			return;
		}
		ResourceSystem.Instance.LoadAsync<UAnimMontage>(path, (Action<UAnimMontage, string>)((UAnimMontage? asset, string text) =>
		{
			MarkAssetLoadedComplete(asset, phase);
			WaitAssetLoadedComplete();
		}), 100, "js_undefined");
	}

	protected void TryLoadBornBranchMontageAssets(List<string> paths)
	{
		if (paths.Count == 0)
		{
			return;
		}
		foreach (string path in paths)
		{
			if (path == "" || path == "None")
			{
				BornMontageInfo.BranchLoadedCount++;
				if (BornMontageInfo.BranchLoadedCount == paths.Count)
				{
					MarkAssetLoadedComplete(null, EAnimalBornMontagePhase.Branch);
					WaitAssetLoadedComplete();
				}
				continue;
			}
			ResourceSystem.Instance.LoadAsync<UAnimMontage>(path, (Action<UAnimMontage, string>)((UAnimMontage? asset, string path) =>
			{
				if (BornMontageInfo != null)
				{
					BornMontageInfo.BranchLoadedCount++;
					if (asset != null && ((UnrealObject)asset).IsValid())
					{
						BornMontageInfo.BranchList.Add(asset);
					}
					if (BornMontageInfo.BranchLoadedCount == paths.Count)
					{
						MarkAssetLoadedComplete(asset, EAnimalBornMontagePhase.Branch);
						WaitAssetLoadedComplete();
					}
				}
			}), 100, "js_undefined");
		}
	}

	protected void MarkAssetLoadedComplete(UAnimMontage? asset, EAnimalBornMontagePhase phase)
	{
		switch (phase)
		{
		case EAnimalBornMontagePhase.Start:
			BornMontageInfo.Start = asset;
			BornMontageInfo.StartReady = true;
			break;
		case EAnimalBornMontagePhase.Loop:
			BornMontageInfo.Loop = asset;
			BornMontageInfo.LoopReady = true;
			break;
		case EAnimalBornMontagePhase.Branch:
			BornMontageInfo.BranchReady = true;
			break;
		case EAnimalBornMontagePhase.End:
			BornMontageInfo.End = asset;
			BornMontageInfo.EndReady = true;
			break;
		}
	}

	protected void WaitAssetLoadedComplete()
	{
		AnimalBornMontageInfo? bornMontageInfo = BornMontageInfo;
		if (bornMontageInfo != null && bornMontageInfo.IsAssetReady() && !TryPlayBornMontageStart() && !TryPlayBornMontageLoop())
		{
			FinishBornPerformance();
		}
	}

	protected bool TryPlayBornMontageStart()
	{
		if (BornMontagePhase == EAnimalBornMontagePhase.Finish)
		{
			return false;
		}
		if (BornMontagePhase == EAnimalBornMontagePhase.End)
		{
			return false;
		}
		AnimalBornMontageInfo? bornMontageInfo = BornMontageInfo;
		if (bornMontageInfo != null)
		{
			UAnimMontage? start = bornMontageInfo.Start;
			if (((start != null) ? new bool?(((UnrealObject)start).IsValid()) : ((bool?)null)) == true)
			{
				BornMontagePhase = EAnimalBornMontagePhase.Start;
				PlayBornMontage(BornMontageInfo.Start, 0f, OnStartSectionFinished);
				return true;
			}
		}
		return false;
	}

	protected bool TryPlayBornMontageLoop()
	{
		if (BornMontagePhase == EAnimalBornMontagePhase.Finish)
		{
			return false;
		}
		if (BornMontagePhase == EAnimalBornMontagePhase.End)
		{
			return false;
		}
		AnimalBornMontageInfo? bornMontageInfo = BornMontageInfo;
		if (bornMontageInfo != null)
		{
			UAnimMontage? loop = bornMontageInfo.Loop;
			if (((loop != null) ? new bool?(((UnrealObject)loop).IsValid()) : ((bool?)null)) == true)
			{
				BornMontagePhase = EAnimalBornMontagePhase.Loop;
				AnimalBornMontageInfo? bornMontageInfo2 = BornMontageInfo;
				if (bornMontageInfo2 != null && bornMontageInfo2.BranchList.Count == 0)
				{
					PlayBornMontage(BornMontageInfo.Loop, -1f, OnLoopSectionFinished);
				}
				else
				{
					int num = 15;
					float sequenceLength = ((UAnimSequenceBase)BornMontageInfo.Loop).SequenceLength;
					float playTime = (float)Math.Min(1.0, Math.Floor((float)num / sequenceLength)) * sequenceLength;
					PlayBornMontage(BornMontageInfo.Loop, playTime, OnLoopSectionFinished);
				}
				return true;
			}
		}
		return false;
	}

	protected bool TryPlayBornMontageBranch()
	{
		if (BornMontagePhase == EAnimalBornMontagePhase.Finish)
		{
			return false;
		}
		if (BornMontagePhase == EAnimalBornMontagePhase.End)
		{
			return false;
		}
		if (BornMontageInfo == null || BornMontageInfo.BranchList.Count == 0)
		{
			return false;
		}
		int count = BornMontageInfo.BranchList.Count;
		int index = (int)Math.Floor(MathUtils.Instance.GetRandomRange(0.0, (double)count));
		BornMontageInfo.Branch = BornMontageInfo.BranchList[index];
		AnimalBornMontageInfo? bornMontageInfo = BornMontageInfo;
		if (bornMontageInfo != null)
		{
			UAnimMontage? branch = bornMontageInfo.Branch;
			if (((branch != null) ? new bool?(((UnrealObject)branch).IsValid()) : ((bool?)null)) == true)
			{
				BornMontagePhase = EAnimalBornMontagePhase.Branch;
				PlayBornMontage(BornMontageInfo.Branch, 0f, OnBranchSectionFinished);
				return true;
			}
		}
		return false;
	}

	protected bool TryPlayBornMontageEnd(Action callback)
	{
		if (BornMontagePhase == EAnimalBornMontagePhase.Finish)
		{
			return false;
		}
		if (BornMontagePhase == EAnimalBornMontagePhase.End)
		{
			return false;
		}
		BornEndMontageCallback = callback;
		AnimalBornMontageInfo? bornMontageInfo = BornMontageInfo;
		if (bornMontageInfo != null)
		{
			UAnimMontage? end = bornMontageInfo.End;
			if (((end != null) ? new bool?(((UnrealObject)end).IsValid()) : ((bool?)null)) == true)
			{
				BornMontagePhase = EAnimalBornMontagePhase.End;
				PlayBornMontage(BornMontageInfo.End, 0f, OnEndSectionFinished);
				return true;
			}
		}
		OnEndSectionFinished(BornMontageInfo?.End, bInterrupted: false);
		return false;
	}

	public void InterruptBornPerformance(Action callback)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		if (TryPlayBornMontageEnd(callback))
		{
			return;
		}
		if (AbortBornMontage())
		{
			TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				callback();
			}), 500f, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			callback();
		}
	}

	protected void FinishBornPerformance()
	{
		if (((StateBase<Entity, EAnimalPerformState>)(object)this).StateMachine.CurrentState == EAnimalPerformState.Born)
		{
			AbortBornMontage();
			BornMontagePhase = EAnimalBornMontagePhase.Finish;
			((StateBase<Entity, EAnimalPerformState>)(object)this).StateMachine.Switch(EAnimalPerformState.Stand);
			AnimalEcologicalInterface.StateMachineInitializationComplete();
		}
	}

	protected bool AbortBornMontage()
	{
		if (BornMontageInfo == null)
		{
			return false;
		}
		if (BornMontagePhase == EAnimalBornMontagePhase.Finish)
		{
			return false;
		}
		UAnimMontage val = null;
		switch (BornMontagePhase)
		{
		case EAnimalBornMontagePhase.Start:
			val = BornMontageInfo.Start;
			break;
		case EAnimalBornMontagePhase.Loop:
			val = BornMontageInfo.Loop;
			break;
		case EAnimalBornMontagePhase.Branch:
			val = BornMontageInfo.Branch;
			break;
		case EAnimalBornMontagePhase.End:
			val = BornMontageInfo.End;
			break;
		}
		BornMontagePhase = EAnimalBornMontagePhase.Finish;
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return false;
		}
		CharacterAnimationComponent? animComp = AnimComp;
		if (animComp != null)
		{
			UAnimInstance? mainAnimInstance = animComp.MainAnimInstance;
			if (mainAnimInstance != null)
			{
				mainAnimInstance.Montage_Stop(0.5f, val);
			}
		}
		return true;
	}

	protected void OnStartSectionFinished(UAnimMontage? montage, bool bInterrupted)
	{
		if (BornMontageInfo == null || BornMontageInfo.Start != montage)
		{
			return;
		}
		BasePerformComponent? performComp = PerformComp;
		if (performComp == null || !((EntityComponent)performComp).Valid)
		{
			return;
		}
		CharacterAnimationComponent? animComp = AnimComp;
		if (animComp != null)
		{
			UAnimInstance? mainAnimInstance = animComp.MainAnimInstance;
			if (mainAnimInstance != null)
			{
				mainAnimInstance.OnMontageEnded.Remove((Action<UAnimMontage, bool>)OnStartSectionFinished);
			}
		}
		if (BornMontagePhase == EAnimalBornMontagePhase.Start)
		{
			if (TimerHandle != null)
			{
				TimerSystem.Instance.Remove(TimerHandle);
			}
			TimerHandle = null;
			if (!TryPlayBornMontageLoop())
			{
				FinishBornPerformance();
			}
		}
	}

	protected void OnLoopSectionFinished(UAnimMontage? montage, bool bInterrupted)
	{
		if (BornMontageInfo == null || BornMontageInfo.Loop != montage)
		{
			return;
		}
		BasePerformComponent? performComp = PerformComp;
		if (performComp == null || !((EntityComponent)performComp).Valid)
		{
			return;
		}
		CharacterAnimationComponent? animComp = AnimComp;
		if (animComp != null)
		{
			UAnimInstance? mainAnimInstance = animComp.MainAnimInstance;
			if (mainAnimInstance != null)
			{
				mainAnimInstance.OnMontageEnded.Remove((Action<UAnimMontage, bool>)OnLoopSectionFinished);
			}
		}
		if (BornMontagePhase == EAnimalBornMontagePhase.Loop)
		{
			if (TimerHandle != null)
			{
				TimerSystem.Instance.Remove(TimerHandle);
			}
			TimerHandle = null;
			if (!TryPlayBornMontageBranch())
			{
				FinishBornPerformance();
			}
		}
	}

	protected void OnBranchSectionFinished(UAnimMontage? montage, bool bInterrupted)
	{
		if (BornMontageInfo == null || BornMontageInfo.Branch != montage)
		{
			return;
		}
		BasePerformComponent? performComp = PerformComp;
		if (performComp == null || !((EntityComponent)performComp).Valid)
		{
			return;
		}
		CharacterAnimationComponent? animComp = AnimComp;
		if (animComp != null)
		{
			UAnimInstance? mainAnimInstance = animComp.MainAnimInstance;
			if (mainAnimInstance != null)
			{
				mainAnimInstance.OnMontageEnded.Remove((Action<UAnimMontage, bool>)OnBranchSectionFinished);
			}
		}
		if (BornMontagePhase == EAnimalBornMontagePhase.Branch)
		{
			if (TimerHandle != null)
			{
				TimerSystem.Instance.Remove(TimerHandle);
			}
			TimerHandle = null;
			if (!TryPlayBornMontageLoop())
			{
				FinishBornPerformance();
			}
		}
	}

	protected void OnEndSectionFinished(UAnimMontage? montage, bool bInterrupted)
	{
		if (BornMontageInfo == null || BornMontageInfo.End != montage)
		{
			return;
		}
		BornEndMontageCallback?.Invoke();
		BasePerformComponent? performComp = PerformComp;
		if (performComp == null || !((EntityComponent)performComp).Valid)
		{
			return;
		}
		CharacterAnimationComponent? animComp = AnimComp;
		if (animComp != null)
		{
			UAnimInstance? mainAnimInstance = animComp.MainAnimInstance;
			if (mainAnimInstance != null)
			{
				mainAnimInstance.OnMontageEnded.Remove((Action<UAnimMontage, bool>)OnEndSectionFinished);
			}
		}
		if (BornMontagePhase == EAnimalBornMontagePhase.End)
		{
			if (TimerHandle != null)
			{
				TimerSystem.Instance.Remove(TimerHandle);
			}
			TimerHandle = null;
			FinishBornPerformance();
		}
	}

	protected void PlayBornMontage(UAnimMontage montage, float playTime, Action<UAnimMontage?, bool> callback)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Expected Obj, but got Unknown
		CharacterAnimationComponent? animComp = AnimComp;
		if (animComp != null)
		{
			UAnimInstance? mainAnimInstance = animComp.MainAnimInstance;
			if (mainAnimInstance != null)
			{
				mainAnimInstance.Montage_Play(montage, 1f, (EMontagePlayReturnType)0, 0f, true);
			}
		}
		CharacterAnimationComponent? animComp2 = AnimComp;
		if (animComp2 != null)
		{
			UAnimInstance? mainAnimInstance2 = animComp2.MainAnimInstance;
			if (mainAnimInstance2 != null)
			{
				mainAnimInstance2.OnMontageEnded.Add(callback);
			}
		}
		CharacterAnimationComponent? animComp3 = AnimComp;
		if (animComp3 != null)
		{
			UAnimInstance? mainAnimInstance3 = animComp3.MainAnimInstance;
			if (mainAnimInstance3 != null)
			{
				mainAnimInstance3.Montage_SetNextSection(CharacterNameDefines.Instance.DEFAULT_SECTION_NAME, CharacterNameDefines.Instance.DEFAULT_SECTION_NAME, montage);
			}
		}
		if (TimerHandle != null)
		{
			TimerSystem.Instance.Remove(TimerHandle);
		}
		TimerHandle = null;
		if (playTime != -1f)
		{
			float num = ((playTime != 0f) ? playTime : ((UAnimSequenceBase)montage).SequenceLength);
			float num2 = ((num < 0.5f) ? num : (num - 0.5f));
			TimerHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				callback(montage, arg2: false);
			}), num2 * 1000f, (Stat)null, (string)null, true, 1f);
		}
	}
}
