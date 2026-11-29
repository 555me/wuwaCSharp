using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class ItemMaterialSimpleController : ItemMaterialControllerBase
{
	protected AActor Actor;

	protected List<Tuple<UPrimitiveComponent, List<UMaterialInterface>, List<UMaterialInstanceDynamic?>>> CachedMaterials = new List<Tuple<UPrimitiveComponent, List<UMaterialInterface>, List<UMaterialInstanceDynamic>>>();

	public Dictionary<FName, float>? ScalarParameterValue;

	public Dictionary<FName, FLinearColor>? VectorParameterValue;

	public ItemMaterialSimpleController(AActor actor)
	{
		Actor = actor;
		ForEachComponent(Actor, (UPrimitiveComponent component) =>
		{
			if (CheckMaterial(component))
			{
				CachedComponentMaterials(component);
			}
		});
	}

	public AActor? GetActor()
	{
		if (!((UnrealObject)Actor).IsValid())
		{
			return null;
		}
		return Actor;
	}

	public void ForEachComponent(AActor? actor, Action<UPrimitiveComponent> exec)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			return;
		}
		TArray<UActorComponent> val = actor.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UPrimitiveComponent.StaticClass()));
		int num = val.Num();
		for (int i = 0; i < num; i++)
		{
			UActorComponent val2 = val.Get(i);
			UPrimitiveComponent val3 = (UPrimitiveComponent)(object)((val2 is UPrimitiveComponent) ? val2 : null);
			if (val3 != null)
			{
				exec(val3);
			}
		}
	}

	public bool CheckMaterial(UPrimitiveComponent? component)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		if (component == null || !((UnrealObject)component).IsValid())
		{
			return false;
		}
		BP_EWorldType worldType = UKuroRenderingRuntimeBPPluginBPLibrary.GetWorldType((UObject)(object)component);
		if ((int)worldType == 2 || (int)worldType == 4)
		{
			int numMaterials = component.GetNumMaterials();
			for (int i = 0; i < numMaterials; i++)
			{
				UMaterialInterface material = component.GetMaterial(i);
				if (material != null && !UKuroRenderingRuntimeBPPluginBPLibrary.MaterialHasParameter_EditorOnly(material, ((object)RenderConfig.E_Action_UseScanning/*cast due to constrained. prefix*/).ToString()))
				{
					return false;
				}
			}
		}
		return true;
	}

	public void CachedComponentMaterials(UPrimitiveComponent? component)
	{
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		if (component == null || !((UnrealObject)component).IsValid())
		{
			return;
		}
		int num = CachedMaterials.FindIndex((Tuple<UPrimitiveComponent, List<UMaterialInterface>, List<UMaterialInstanceDynamic?>> cached) => cached.Item1 == component);
		if (num >= 0)
		{
			return;
		}
		Tuple<UPrimitiveComponent, List<UMaterialInterface>, List<UMaterialInstanceDynamic>> item = Tuple.Create<UPrimitiveComponent, List<UMaterialInterface>, List<UMaterialInstanceDynamic>>(component, new List<UMaterialInterface>(), new List<UMaterialInstanceDynamic>());
		CachedMaterials.Add(item);
		num = CachedMaterials.Count - 1;
		int numMaterials = component.GetNumMaterials();
		for (int num2 = 0; num2 < numMaterials; num2++)
		{
			UMaterialInterface material = component.GetMaterial(num2);
			UMaterialInstanceDynamic val = null;
			CachedMaterials[num].Item2.Add(material);
			if (material == null)
			{
				CachedMaterials[num].Item3.Add(null);
			}
			else
			{
				UMaterialInstanceDynamic val2 = (UMaterialInstanceDynamic)(object)((material is UMaterialInstanceDynamic) ? material : null);
				if (val2 != null)
				{
					val = val2;
					CachedMaterials[num].Item3.Add(val);
				}
				else
				{
					val = component.CreateDynamicMaterialInstance(num2, material, default(FName));
					CachedMaterials[num].Item3.Add(val);
				}
			}
			if (val == null)
			{
				Log.Instance.Error((ELogModule)24, (ELogAuthor)33, "材质控制器 - 使用了空材质", new ReadOnlySpan<(string, object)>(("Actor", (object)((UActorComponent)component).GetOwner())));
			}
		}
	}

	public void UpdateParameters()
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		foreach (Tuple<UPrimitiveComponent, List<UMaterialInterface>, List<UMaterialInstanceDynamic>> cachedMaterial in CachedMaterials)
		{
			if (cachedMaterial.Item3 == null)
			{
				continue;
			}
			foreach (UMaterialInstanceDynamic item in cachedMaterial.Item3)
			{
				if (item == null || !((UnrealObject)item).IsValid() || ScalarParameterValue == null)
				{
					continue;
				}
				foreach (FName key in ScalarParameterValue.Keys)
				{
					item.SetScalarParameterValue(key, ScalarParameterValue[key]);
				}
			}
		}
		foreach (Tuple<UPrimitiveComponent, List<UMaterialInterface>, List<UMaterialInstanceDynamic>> cachedMaterial2 in CachedMaterials)
		{
			if (cachedMaterial2.Item3 == null)
			{
				continue;
			}
			foreach (UMaterialInstanceDynamic item2 in cachedMaterial2.Item3)
			{
				if (item2 == null || !((UnrealObject)item2).IsValid() || VectorParameterValue == null)
				{
					continue;
				}
				foreach (FName key2 in VectorParameterValue.Keys)
				{
					item2.SetVectorParameterValue(key2, VectorParameterValue[key2]);
				}
			}
		}
	}
}
