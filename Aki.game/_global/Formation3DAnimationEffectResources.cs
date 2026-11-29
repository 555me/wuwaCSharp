using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;

public static class Formation3DAnimationEffectResources
{
	public static List<string> Collect(UClass animClass, UDataTable? replacementTable, Dictionary<string, string>? replacementMap = null, ISet<string>? initialPaths = null)
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, string> dictionary = replacementMap ?? new Dictionary<string, string>();
		if (replacementTable != null)
		{
			foreach (SReplaceEffect item2 in DataTableUtil.GetDataTableAllRowFromTable<SReplaceEffect>(replacementTable))
			{
				string text = ((FSoftObjectPtr)item2.OldEffect).ToAssetPathName();
				string text2 = ((FSoftObjectPtr)item2.NewEffect).ToAssetPathName();
				if (!string.IsNullOrEmpty(text2) && !(text2 == "None"))
				{
					if (text2.Contains("GA_"))
					{
						text += "_C";
						text2 += "_C";
					}
					dictionary[text] = text2;
				}
			}
		}
		TSet<UAnimationAsset> val = new TSet<UAnimationAsset>();
		TSubclassOf<UAnimInstance> val2 = TSubclassOf<UAnimInstance>.op_Implicit(animClass);
		UKuroStaticLibrary.GetAnimAssetsByAnimBlueprintClass(ref val2, ref val);
		TArray<FAnimNotifyEvent> val3 = new TArray<FAnimNotifyEvent>();
		HashSet<string> hashSet = new HashSet<string>();
		for (int i = 0; i < val.Num(); i++)
		{
			UAnimationAsset element = val.GetElement(i);
			UAnimSequence val4 = (UAnimSequence)(object)((element is UAnimSequence) ? element : null);
			if (val4 == null)
			{
				continue;
			}
			val3.Empty(true);
			UKuroStaticLibrary.GetAnimSequenceNotifies((UAnimSequenceBase)(object)val4, ref val3);
			for (int j = 0; j < val3.Num(); j++)
			{
				FAnimNotifyEvent val5 = val3.Get(j);
				if (!(val5.NotifyStateClass is AnimNotifyStateEffect animNotifyStateEffect) || !((UnrealObject)animNotifyStateEffect).IsValid())
				{
					continue;
				}
				bool flag = false;
				if (initialPaths != null)
				{
					flag = val5.bEnabled && TEnumAsByte<EAnimLinkMethod>.op_Implicit(((FAnimLinkableElement)val5).CachedLinkMethod) == 0 && ((FAnimLinkableElement)val5).LinkValue + val5.TriggerTimeOffset <= 1f / 30f && ((FAnimLinkableElement)val5).LinkValue + val5.Duration + val5.EndTriggerTimeOffset > 0f;
				}
				string text3 = ((FSoftObjectPtr)animNotifyStateEffect.EffectDataAssetRef).ToAssetPathName();
				if (!string.IsNullOrEmpty(text3) && !(text3 == "None"))
				{
					string item = (dictionary.TryGetValue(text3, out var value) ? value : text3);
					hashSet.Add(item);
					if (flag)
					{
						initialPaths?.Add(item);
					}
				}
			}
		}
		return new List<string>(hashSet);
	}
}
