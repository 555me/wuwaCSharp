using System;
using System.Collections.Generic;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Utils;
using UnrealEngine;

public class UiSceneActorEffectsManagementComponent
{
	private readonly List<int> EffectCacheList = new List<int>();

	private readonly FTransformDouble CacheTransform;

	private readonly FName DefaultSocketName;

	public int PlayEffect(string effectId, USceneComponent parent, Nullable transform = null, Nullable socketName = null, Action<ELoadEffectResult, int>? callback = null)
	{
		string effectPath = EffectUtil.GetEffectPath(effectId);
		return PlayEffectByPath(effectPath, parent, transform, socketName, callback);
	}

	public int PlayEffectByPath(string effectPath, USceneComponent parent, Nullable transform = null, Nullable socketName = null, Action<ELoadEffectResult, int>? callback = null)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		int num = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(transform ?? CacheTransform), effectPath, "[RoleAnimStateEffectManager.PlayEffect]", new EffectContext(null, (UObject?)(object)parent), EEffectType.UiScene3D, null, callback);
		if (EffectSystem.Instance.IsValid(num))
		{
			EffectCacheList.Add(num);
		}
		Nullable val = socketName;
		if (val.HasValue)
		{
			FName value = val.Value;
			if (!value.IsNone())
			{
				goto IL_0093;
			}
		}
		val = DefaultSocketName;
		goto IL_0093;
		IL_0093:
		if (EffectSystem.Instance.IsValid(num))
		{
			EffectSystem.Instance.GetEffectActor(num).K2_AttachToComponent(parent, val.Value, (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, bWeldSimulatedBodies: false);
		}
		return num;
	}

	public void PlayEffectList(TArray<TSoftObjectPtr<UObject>> effects, USceneComponent parent, Nullable transform = null, Nullable socketName = null)
	{
		if (effects != null)
		{
			for (int i = 0; i < effects.Num(); i++)
			{
				TSoftObjectPtr<UObject> val = effects.Get(i);
				PlayEffectByPath(((FSoftObjectPtr)val).ToAssetPathName(), parent, transform, socketName);
			}
		}
	}

	public void AttachEffect(int effectHandle)
	{
		EffectCacheList.Add(effectHandle);
	}

	public void DestroyEffect()
	{
		if (EffectCacheList == null || EffectCacheList.Count == 0)
		{
			return;
		}
		foreach (int effectCache in EffectCacheList)
		{
			EffectSystem.Instance.StopEffectById(effectCache, "[RoleAnimStateEffectManager.RecycleEffect]", immediately: true);
		}
		EffectCacheList.Clear();
	}

	public void StopEffect(int effectHandle)
	{
		EffectSystem.Instance.StopEffectById(effectHandle, "[RoleAnimStateEffectManager.StopEffect]", immediately: true);
	}

	public UiSceneActorEffectsManagementComponent()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		FRotator val = new FRotator(0f, 0f, 0f);
		FVectorDouble val2 = new FVectorDouble(0.0, 0.0, 0.0);
		FVectorDouble val3 = new FVectorDouble(1.0, 1.0, 1.0);
		FVector val4 = FVectorDouble.op_Implicit(ref val3);
		CacheTransform = new FTransformDouble(ref val, ref val2, ref val4);
		DefaultSocketName = CharacterNameDefines.Instance.ROOT;
		base._002Ector();
	}
}
