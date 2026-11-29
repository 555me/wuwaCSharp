using System;
using System.Collections.Generic;
using CSharpScript.Game.Effect;
using UnrealEngine;

namespace CSharpScript.Game.Render;

internal sealed class SceneCharacterWaterScreenEffect
{
	private const string MECH_WATER_TAG = "角色.机甲通用.状态.水中";

	private const string MECH_ENTER_PATH = "/Game/Aki/Effect/EffectGroup/Common/DA_Fx_Group_JiJia_ShuiDi_RuShui_Screen.DA_Fx_Group_JiJia_ShuiDi_RuShui_Screen";

	private const string MECH_EXIT_PATH = "/Game/Aki/Effect/EffectGroup/Common/DA_Fx_Group_JiJia_ShuiDi_ChuShui_Screen.DA_Fx_Group_JiJia_ShuiDi_ChuShui_Screen";

	private TsBaseCharacter? Owner;

	private BaseTagComponent? TagComponent;

	private bool WasMechInWater;

	private int Generation;

	private readonly List<int> Handles = new List<int>();

	public void Update(TsBaseCharacter? owner)
	{
		if (owner == null || !((UnrealObject)owner).IsValid() || owner != Global.BaseCharacter)
		{
			Reset();
			return;
		}
		CharacterActorComponent? characterActorComponent = owner.CharacterActorComponent;
		object obj;
		if (characterActorComponent == null)
		{
			obj = null;
		}
		else
		{
			Entity entity = ((EntityComponent)characterActorComponent).Entity;
			obj = ((entity != null) ? entity.GetComponent<BaseTagComponent>() : null);
		}
		BaseTagComponent baseTagComponent = (BaseTagComponent)obj;
		if (baseTagComponent == null || !((EntityComponent)baseTagComponent).Valid)
		{
			Reset();
			return;
		}
		bool flag = HasTag(baseTagComponent, "角色.机甲通用.状态.水中");
		if (Owner != owner || TagComponent != baseTagComponent)
		{
			Reset();
			Owner = owner;
			TagComponent = baseTagComponent;
			WasMechInWater = flag;
			return;
		}
		for (int num = Handles.Count - 1; num >= 0; num--)
		{
			if (!EffectSystem.Instance.IsValid(Handles[num]))
			{
				Handles.RemoveAt(num);
			}
		}
		bool wasMechInWater = WasMechInWater;
		WasMechInWater = flag;
		if (wasMechInWater != flag)
		{
			SpawnScreenEffect(owner, flag ? "/Game/Aki/Effect/EffectGroup/Common/DA_Fx_Group_JiJia_ShuiDi_RuShui_Screen.DA_Fx_Group_JiJia_ShuiDi_RuShui_Screen" : "/Game/Aki/Effect/EffectGroup/Common/DA_Fx_Group_JiJia_ShuiDi_ChuShui_Screen.DA_Fx_Group_JiJia_ShuiDi_ChuShui_Screen");
		}
	}

	private static bool HasTag(BaseTagComponent tagComponent, string tagName)
	{
		if (GameplayTagDefine.EGameplayTagId.TryGetValue(tagName, out var value))
		{
			return tagComponent.HasTag(value);
		}
		return false;
	}

	private void SpawnScreenEffect(TsBaseCharacter owner, string effectPath)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		int generation = Generation;
		EffectSystem instance = EffectSystem.Instance;
		TsBaseCharacter worldContext = owner;
		Nullable transform = ((AActor)owner).D_GetTransform();
		CharacterActorComponent? characterActorComponent = owner.CharacterActorComponent;
		int num = instance.SpawnUnloopedEffect((UObject?)(object)worldContext, in transform, effectPath, "[SceneCharacterWaterScreenEffect.SpawnScreenEffect]", new EffectContext((characterActorComponent == null) ? ((int?)null) : ((ObjectBase)(((EntityComponent)characterActorComponent).Entity?)).Id, (UObject?)(object)owner), EEffectType.Fight, null, null, (int effectId) =>
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			if (generation == Generation && Owner == owner && ((UnrealObject)owner).IsValid() && owner == Global.BaseCharacter)
			{
				BaseTagComponent? tagComponent = TagComponent;
				if (tagComponent != null && ((EntityComponent)tagComponent).Valid)
				{
					OneOf<KuroEffectActorHandle, AActor> effectActor = EffectSystem.Instance.GetEffectActor(effectId);
					if (effectActor.HasValue)
					{
						effectActor.K2_AttachToActor((AActor?)(object)owner, (Nullable)null, (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)2, bWeldSimulatedBodies: false);
					}
					return;
				}
			}
			EffectSystem.Instance.StopEffectById(effectId, "[SceneCharacterWaterScreenEffect.StaleEffect]", immediately: true);
		}, prepare: false, forceCreateActor: true);
		if (EffectSystem.Instance.IsValid(num))
		{
			if (generation == Generation)
			{
				Handles.Add(num);
			}
			else
			{
				EffectSystem.Instance.StopEffectById(num, "[SceneCharacterWaterScreenEffect.StaleSpawn]", immediately: true);
			}
		}
	}

	public void Reset()
	{
		Generation++;
		foreach (int handle in Handles)
		{
			if (EffectSystem.Instance.IsValid(handle))
			{
				EffectSystem.Instance.StopEffectById(handle, "[SceneCharacterWaterScreenEffect.Reset]", immediately: true);
			}
		}
		Handles.Clear();
		Owner = null;
		TagComponent = null;
		WasMechInWater = false;
	}
}
