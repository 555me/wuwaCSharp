using System.Collections.Generic;
using UnrealEngine;

public class KuroHitResultCache
{
	public int HitCount;

	public List<AActor> Actors = new List<AActor>();

	public List<FName> BoneNameArray = new List<FName>();

	public List<TWeakObjectPtr<UPrimitiveComponent>> Components = new List<TWeakObjectPtr<UPrimitiveComponent>>();

	public List<float> ImpactPointX = new List<float>();

	public List<float> ImpactPointY = new List<float>();

	public List<float> ImpactPointZ = new List<float>();

	[StaticVariableRuleIgnore]
	private static readonly Stat stat = Stat.Create("KuroHitResultCache", "", "");

	public void Append(UKuroHitResult ueObj)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		int hitCount = ueObj.GetHitCount();
		HitCount += hitCount;
		TArray<TWeakObjectPtr<AActor>> actors = ueObj.Actors;
		TArray<string> boneNameArray = ueObj.BoneNameArray;
		TArray<TWeakObjectPtr<UPrimitiveComponent>> components = ueObj.Components;
		TArray<float> impactPointX_Array = ueObj.ImpactPointX_Array;
		TArray<float> impactPointY_Array = ueObj.ImpactPointY_Array;
		TArray<float> impactPointZ_Array = ueObj.ImpactPointZ_Array;
		for (int i = 0; i < hitCount; i++)
		{
			Actors.Add(TWeakObjectPtr<AActor>.op_Implicit(actors.Get(i)));
			BoneNameArray.Add(FNameUtil.GetDynamicFName(boneNameArray.Get(i)).Value);
			Components.Add(components.Get(i));
			ImpactPointX.Add(impactPointX_Array.Get(i));
			ImpactPointY.Add(impactPointY_Array.Get(i));
			ImpactPointZ.Add(impactPointZ_Array.Get(i));
		}
	}
}
