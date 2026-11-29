using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.AlertArea;

public static class LawlessZoneAlertAreaDefine
{
	[StaticVariableRuleIgnore]
	private static readonly Dictionary<string, string> BpInputMap = new Dictionary<string, string> { { "/Game/Aki/Character/Role/MaleXL/Kakaluo/BP_Kakaluo.BP_Kakaluo_C", "/Game/Aki/Character/Role/MaleXL/Kakaluo/Abilities/Input/BP_Input_Kakaluo_LawlessZone.BP_Input_Kakaluo_LawlessZone_C" } };

	public static int LawLessZoneStealthTagId => GameplayTagDefine.EGameplayTagId["关卡.无法地带.状态.隐身"];

	public static int LawLessZoneAttractMonsterTagId => GameplayTagDefine.EGameplayTagId["怪物.common.关卡.无法地带.吸引怪物"];

	public static string? TryGetBpInputPathByEntity(Entity? entity)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (entity == null || !((ObjectBase)entity).Valid)
		{
			return null;
		}
		TsBaseCharacter tsBaseCharacter = entity.GetComponent<CharacterActorComponent>()?.Actor;
		if (tsBaseCharacter == null || !((UnrealObject)tsBaseCharacter).IsValid())
		{
			return null;
		}
		UClassStackOnlyPtr val = ((UnrealUObject)tsBaseCharacter).GetClass();
		TSoftClassPtr<UObject> val2 = UKismetSystemLibrary.Conv_ClassToSoftClassReference(ref val);
		string text = UKismetSystemLibrary.Conv_SoftClassReferenceToString(ref val2);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		if (!BpInputMap.TryGetValue(text, out string value))
		{
			return null;
		}
		return value;
	}
}
