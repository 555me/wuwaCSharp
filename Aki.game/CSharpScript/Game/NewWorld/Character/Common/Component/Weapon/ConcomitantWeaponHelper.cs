using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Data.Entity.Struct;
using CSharpScript.Game.Module.Skin;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Weapon;

public class ConcomitantWeaponHelper
{
	public static string[]? GetConcomitantWeaponSubMeshNames(Entity entity)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		CreatureDataComponent component = entity.GetComponent<CreatureDataComponent>();
		if (component == null || !component.IsConcomitantEntity)
		{
			return null;
		}
		int summonCfgId = component.SummonCfgId;
		if (summonCfgId == 0)
		{
			return null;
		}
		Nullable config = ConfigSummonCfgById.GetConfig(summonCfgId, true);
		if (!config.HasValue)
		{
			return null;
		}
		SummonCfg value = config.Value;
		string[] array = value.ShowWeaponSubMesh();
		if (array.Length == 0)
		{
			return null;
		}
		return array;
	}

	public static void SyncWeaponToConcomitants(Entity ownerEntity)
	{
		CreatureDataComponent component = ownerEntity.GetComponent<CreatureDataComponent>();
		if (component == null)
		{
			return;
		}
		IList<long> customServerEntityIds = component.CustomServerEntityIds;
		if (customServerEntityIds.Count == 0)
		{
			return;
		}
		CharacterWeaponComponent component2 = ownerEntity.GetComponent<CharacterWeaponComponent>();
		if (component2 == null)
		{
			return;
		}
		foreach (long item in customServerEntityIds)
		{
			SyncWeaponToSingleConcomitant(item, component2);
		}
	}

	private static void SyncWeaponToSingleConcomitant(long concomitantServerId, CharacterWeaponComponent ownerWeaponComp)
	{
		EntityHandle entity = CreatureModel.Instance.GetEntity(concomitantServerId);
		if (entity == null || !entity.Valid || entity.Entity == null)
		{
			return;
		}
		CharacterActorComponent component = ((Entity)entity.Entity).GetComponent<CharacterActorComponent>();
		if (component != null)
		{
			string[] concomitantWeaponSubMeshNames = GetConcomitantWeaponSubMeshNames((Entity)(object)entity.Entity);
			if (concomitantWeaponSubMeshNames != null)
			{
				SyncWeaponByNames(component, ownerWeaponComp, concomitantWeaponSubMeshNames);
			}
		}
	}

	private static void SyncWeaponByNames(CharacterActorComponent concomitantActorComp, CharacterWeaponComponent ownerWeaponComp, string[] weaponNames)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		TArray<UActorComponent> val = ((AActor)concomitantActorComp.Actor).K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
		int[] ownerWeaponModelIds = GetOwnerWeaponModelIds(ownerWeaponComp);
		CharacterWeaponMesh weaponMesh = ownerWeaponComp.GetWeaponMesh();
		foreach (string text in weaponNames)
		{
			if (text == "")
			{
				continue;
			}
			USkeletalMeshComponent val2 = null;
			for (int j = 0; j < val.Num(); j++)
			{
				UActorComponent val3 = val.Get(j);
				USkeletalMeshComponent val4 = (USkeletalMeshComponent)(object)((val3 is USkeletalMeshComponent) ? val3 : null);
				if (((UnrealUObject)val4).GetName() == text)
				{
					val2 = val4;
					break;
				}
			}
			if (val2 == null)
			{
				continue;
			}
			int? num = null;
			for (int k = 0; k < weaponMesh.CharacterWeapons.Length; k++)
			{
				if (((UnrealUObject)weaponMesh.CharacterWeapons[k].Mesh).GetName() == text)
				{
					if (k < ownerWeaponModelIds.Length)
					{
						num = ownerWeaponModelIds[k];
					}
					break;
				}
			}
			if (num.HasValue && num != 0)
			{
				SetWeaponModel(val2, num.Value);
			}
		}
	}

	private static void SetWeaponModel(USkeletalMeshComponent targetMesh, int modelId)
	{
		SModelConfig modelConfig = ModelUtil.GetModelConfig(modelId);
		if ((UnrealScriptStructProxy)(object)modelConfig == (UnrealScriptStructProxy)null)
		{
			Log.Instance.Warn((ELogModule)29, (ELogAuthor)29, "武器模型配置不存在", new ReadOnlySpan<(string, object)>(("modelId", (object)modelId)));
			return;
		}
		ResourceSystem.Instance.LoadAsync<USkeletalMesh>(((FSoftObjectPtr)modelConfig.网格体).ToAssetPathName(), (Action<USkeletalMesh, string>)((USkeletalMesh? skeletalMesh, string _) =>
		{
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			if (skeletalMesh != null && targetMesh != null)
			{
				int numMaterials = ((UPrimitiveComponent)targetMesh).GetNumMaterials();
				for (int i = 0; i < numMaterials; i++)
				{
					((UPrimitiveComponent)targetMesh).SetMaterial(i, (UMaterialInterface)null);
				}
				TArray<FSkeletalMaterial> materials = skeletalMesh.Materials;
				int num = materials.Num();
				targetMesh.SetAnimClass(default(UClassStackOnlyPtr));
				((USkinnedMeshComponent)targetMesh).SetSkeletalMesh(skeletalMesh, false);
				for (int j = 0; j < num; j++)
				{
					((UPrimitiveComponent)targetMesh).SetMaterial(j, materials.Get(j).MaterialInterface);
				}
				string text = ((FSoftObjectPtr)modelConfig.动画蓝图).ToAssetPathName();
				if (text != "")
				{
					ResourceSystem.Instance.LoadAsync<UClass>(text, (Action<UClass, string>)((UClass? animInstanceClass, string text2) =>
					{
						//IL_0012: Unknown result type (might be due to invalid IL or missing references)
						if (animInstanceClass != null && targetMesh != null)
						{
							targetMesh.SetAnimClass(animInstanceClass.ClassStackOnlyPtr);
						}
					}), 100, "js_undefined");
				}
			}
		}), 100, "js_undefined");
	}

	private static int[] GetOwnerWeaponModelIds(CharacterWeaponComponent ownerWeaponComp)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		int num = ownerWeaponComp.ActorComp?.CreatureData.GetWeaponSkinId() ?? 0;
		if (num > 0)
		{
			WeaponSkin weaponSkinConfig = SkinConfig.Instance.GetWeaponSkinConfig(num);
			return weaponSkinConfig.Models();
		}
		WeaponEquipInfo? weaponEquipInfo = ownerWeaponComp.WeaponEquipInfo;
		object obj;
		if (weaponEquipInfo == null)
		{
			obj = null;
		}
		else
		{
			ref Nullable weaponConfig = ref weaponEquipInfo._WeaponConfig;
			if (!weaponConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				WeaponConf valueOrDefault = weaponConfig.GetValueOrDefault();
				obj = valueOrDefault.Models();
			}
		}
		if (obj == null)
		{
			obj = Array.Empty<int>();
		}
		return (int[])obj;
	}
}
