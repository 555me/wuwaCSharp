using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class SpecialSkillJiabeilina : SpecialSkillBase
{
	private CharacterActorComponent? ActorComp;

	private CharacterAnimationComponent? AnimComp;

	private BaseSkillComponent? SkillComp;

	private HashSet<USkeletalMeshComponent>? NoUpdateMeshes;

	private Dictionary<long, HashSet<string>?>? SkillOtherCasesMap;

	[StaticVariableRuleIgnore]
	private static bool IsOptimizeEnable;

	[StaticVariableRuleIgnore]
	private static bool IsOptimizeEnableInitialized;

	public SpecialSkillJiabeilina(CharacterSpecialSkillComponent specialSkillComponent)
		: base(specialSkillComponent)
	{
	}

	public override void OnStart()
	{
		if (!IsOptimizeEnableInitialized)
		{
			IsOptimizeEnable = true;
			IsOptimizeEnableInitialized = true;
		}
		Entity entity = ((EntityComponent)SpecialSkillComponent).Entity;
		ActorComp = entity.GetComponent<CharacterActorComponent>();
		SkillComp = entity.GetComponent<BaseSkillComponent>();
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp != null && actorComp.IsRoleAndCtrlByMe && IsOptimizeEnable)
		{
			SkillOtherCasesMap = new Dictionary<long, HashSet<string>>();
			InitNoUpdateMeshes();
			EventSystem.Instance.AddWithTarget<int, bool>(entity, EEventName.CharBeforeSkillWithTarget, OnCharBeforeSkill);
			EventSystem.Instance.AddWithTarget<int, int>(entity, EEventName.OnSkillEnd, OnSkillEnd);
		}
	}

	public override void OnEnd()
	{
		NoUpdateMeshes?.Clear();
		Entity entity = ((EntityComponent)SpecialSkillComponent).Entity;
		if (EventSystem.Instance.HasWithTarget<int, bool>(entity, EEventName.CharBeforeSkillWithTarget, OnCharBeforeSkill))
		{
			EventSystem.Instance.RemoveWithTarget<int, bool>(entity, EEventName.CharBeforeSkillWithTarget, OnCharBeforeSkill);
		}
		if (EventSystem.Instance.HasWithTarget<int, int>(entity, EEventName.OnSkillEnd, OnSkillEnd))
		{
			EventSystem.Instance.RemoveWithTarget<int, int>(entity, EEventName.OnSkillEnd, OnSkillEnd);
		}
	}

	public override void OnActivate()
	{
		Entity entity = ((EntityComponent)SpecialSkillComponent).Entity;
		AnimComp = entity.GetComponent<CharacterAnimationComponent>();
		if (NoUpdateMeshes != null)
		{
			AnimComp?.SetNoUpdateMeshes(NoUpdateMeshes);
		}
	}

	private void InitNoUpdateMeshes()
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp?.Actor == null)
		{
			return;
		}
		HashSet<string> hashSet = new HashSet<string> { "OtherCase1", "OtherCase2", "OtherCase3", "OtherCase4", "OtherCase5", "OtherCase6", "OtherCase9", "OtherCase10" };
		if (NoUpdateMeshes == null)
		{
			NoUpdateMeshes = new HashSet<USkeletalMeshComponent>();
		}
		TArray<UActorComponent> val = ((AActor)ActorComp.Actor).K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
		for (int i = 0; i < val.Num(); i++)
		{
			UActorComponent val2 = val.Get(i);
			USkeletalMeshComponent val3 = (USkeletalMeshComponent)(object)((val2 is USkeletalMeshComponent) ? val2 : null);
			if (val3 != null)
			{
				string name = ((UnrealUObject)val3).GetName();
				if (hashSet.Contains(name) && val3.AnimClass != TSubclassOf<UAnimInstance>.op_Implicit((UClass)null))
				{
					NoUpdateMeshes.Add(val3);
				}
			}
		}
	}

	private void RefreshNoUpdateMeshes(HashSet<string> otherCases, bool isAdd)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp?.Actor == null || NoUpdateMeshes == null)
		{
			return;
		}
		TArray<UActorComponent> val = ((AActor)ActorComp.Actor).K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
		bool flag = false;
		for (int i = 0; i < val.Num(); i++)
		{
			UActorComponent val2 = val.Get(i);
			USkeletalMeshComponent val3 = (USkeletalMeshComponent)(object)((val2 is USkeletalMeshComponent) ? val2 : null);
			if (val3 == null)
			{
				continue;
			}
			string name = ((UnrealUObject)val3).GetName();
			if (otherCases.Contains(name))
			{
				if (isAdd && NoUpdateMeshes.Add(val3))
				{
					flag = true;
				}
				else if (!isAdd && NoUpdateMeshes.Contains(val3))
				{
					NoUpdateMeshes.Remove(val3);
					flag = true;
				}
			}
		}
		if (flag)
		{
			AnimComp?.SetNoUpdateMeshes(NoUpdateMeshes);
		}
	}

	private void OnCharBeforeSkill(int skillId, bool isAutonomousProxy)
	{
		if (SkillOtherCasesMap == null)
		{
			SkillOtherCasesMap = new Dictionary<long, HashSet<string>>();
		}
		HashSet<string> hashSet = null;
		if (SkillOtherCasesMap.ContainsKey(skillId))
		{
			hashSet = SkillOtherCasesMap[skillId];
		}
		else
		{
			UAnimMontage[] array = SkillComp?.GetSkill(skillId)?.GetLoadedMontages();
			if (array == null)
			{
				SkillOtherCasesMap[skillId] = null;
				return;
			}
			hashSet = new HashSet<string>();
			UAnimMontage[] array2 = array;
			foreach (UAnimMontage val in array2)
			{
				if (val == null)
				{
					continue;
				}
				TArray<FAnimNotifyEvent> notifies = ((UAnimSequenceBase)val).Notifies;
				int num = notifies.Num();
				for (int j = 0; j < num; j++)
				{
					FAnimNotifyEvent val2 = notifies.Get(j);
					UAnimNotifyState notifyStateClass = val2.NotifyStateClass;
					if (notifyStateClass != null && ((UnrealObject)notifyStateClass).IsValid() && val2.NotifyStateClass is TsAnimNotifyStateHideMesh tsAnimNotifyStateHideMesh)
					{
						string childMeshName = tsAnimNotifyStateHideMesh.ChildMeshName;
						if (!string.IsNullOrEmpty(childMeshName))
						{
							hashSet.Add(childMeshName);
						}
					}
				}
			}
			if (hashSet.Count <= 0)
			{
				SkillOtherCasesMap[skillId] = null;
				return;
			}
			SkillOtherCasesMap[skillId] = hashSet;
		}
		if (hashSet != null && hashSet.Count > 0)
		{
			RefreshNoUpdateMeshes(hashSet, isAdd: false);
		}
	}

	private void OnSkillEnd(int entityId, int skillId)
	{
		Dictionary<long, HashSet<string>?>? skillOtherCasesMap = SkillOtherCasesMap;
		HashSet<string> hashSet = ((skillOtherCasesMap != null) ? skillOtherCasesMap.GetValueOrDefault(skillId) : null);
		if (hashSet != null && hashSet.Count > 0)
		{
			RefreshNoUpdateMeshes(hashSet, isAdd: true);
		}
	}

	public static void SetOptimizeEnable(bool enable)
	{
		IsOptimizeEnableInitialized = true;
		IsOptimizeEnable = enable;
	}
}
