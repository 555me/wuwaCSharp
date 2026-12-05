using System.Collections.Generic;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialContainer;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class CharMaterialSlot
{
	public UMaterialInstanceDynamic? DynamicMaterial;

	public Dictionary<string, float[]>? FloatParamMap;

	public Dictionary<string, ColorTempContainer?[]>? VectorParamMap;

	public Dictionary<string, UTexture?[]>? TextureParamMap;

	public List<UMaterialInstanceDynamic>? ReplaceMaterialArray;

	public string SlotName = string.Empty;

	public int MaterialIndex;

	public int SectionIndex;

	public bool IsStarScar;

	public ECharacterMeshPart MaterialPartType;

	public ECharacterSlotType SlotType;

	public bool MaterialDirty;

	private bool FloatParamDirty;

	private bool VectorParamDirty;

	private bool TextureParamDirty;

	private const string STAR_SCAR_SLOT_NAME = "MI_Star";

	private const int ORIGINAL_INDEX = 0;

	private const int CACHE_INDEX = 1;

	private const int TARGET_INDEX = 2;

	public void Init(int materialIndex, string slotName, UMaterialInstanceDynamic? dynamicMaterial)
	{
		SlotName = slotName;
		MaterialIndex = materialIndex;
		SectionIndex = 99999;
		FloatParamDirty = false;
		VectorParamDirty = false;
		TextureParamDirty = false;
		IsStarScar = slotName == "MI_Star";
		SlotType = RenderConfig.GetMaterialSlotType(slotName);
		MaterialPartType = RenderConfig.GetMaterialPartType(slotName);
		SetDynamicMaterial(dynamicMaterial);
		ReplaceMaterialArray = new List<UMaterialInstanceDynamic>();
	}

	public void SetDynamicMaterial(UMaterialInstanceDynamic? dynamicMaterial)
	{
		DynamicMaterial = dynamicMaterial;
		if (dynamicMaterial != null)
		{
			FloatParamMap = new Dictionary<string, float[]>();
			VectorParamMap = new Dictionary<string, ColorTempContainer[]>();
			TextureParamMap = new Dictionary<string, UTexture[]>();
		}
		MaterialDirty = true;
	}

	public void SetSkeletalMeshMaterial(USkeletalMeshComponent skeletalComp)
	{
		if (MaterialDirty)
		{
			MaterialDirty = false;
			int count = ReplaceMaterialArray.Count;
			if (count > 0)
			{
				((UPrimitiveComponent)skeletalComp).SetMaterial(MaterialIndex, (UMaterialInterface)(object)ReplaceMaterialArray[count - 1]);
			}
			else
			{
				((UPrimitiveComponent)skeletalComp).SetMaterial(MaterialIndex, (UMaterialInterface)(((object)DynamicMaterial) ?? ((object)RenderDataManager.Instance.GetEmptyMaterial())));
			}
		}
	}

	public int UpdateMaterialParam()
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		if (!IsDynamicMaterialValid())
		{
			return 0;
		}
		UMaterialInstanceDynamic dynamicMaterial = DynamicMaterial;
		int num = 0;
		if (FloatParamDirty)
		{
			FloatParamDirty = false;
			foreach (KeyValuePair<string, float[]> item in FloatParamMap)
			{
				string key = item.Key;
				float[] value = item.Value;
				if (value[1] != value[2])
				{
					value[1] = value[2];
					dynamicMaterial.SetScalarParameterValue(FNameUtil.GetDynamicFName(key).Value, value[2]);
					num++;
				}
			}
		}
		if (VectorParamDirty)
		{
			VectorParamDirty = false;
			foreach (KeyValuePair<string, ColorTempContainer[]> item2 in VectorParamMap)
			{
				string key2 = item2.Key;
				ColorTempContainer[] value2 = item2.Value;
				if (value2[1] != value2[2])
				{
					value2[1] = value2[2];
					ColorTempContainer colorTempContainer = value2[2];
					FLinearColor val = new FLinearColor(colorTempContainer.ColorR, colorTempContainer.ColorG, colorTempContainer.ColorB, colorTempContainer.ColorA);
					dynamicMaterial.SetVectorParameterValue(FNameUtil.GetDynamicFName(key2).Value, val);
					num++;
				}
			}
		}
		if (TextureParamDirty)
		{
			TextureParamDirty = false;
			foreach (KeyValuePair<string, UTexture[]> item3 in TextureParamMap)
			{
				string key3 = item3.Key;
				UTexture[] value3 = item3.Value;
				UTexture val2 = value3[2];
				if (val2 != null && value3[1] != val2)
				{
					value3[1] = val2;
					dynamicMaterial.SetTextureParameterValue(FNameUtil.GetDynamicFName(key3).Value, val2);
					num++;
				}
			}
		}
		return num;
	}

	public void SetReplaceMaterial(UMaterialInstanceDynamic replaceMaterial)
	{
		ReplaceMaterialArray.Add(replaceMaterial);
		MaterialDirty = true;
	}

	public bool RevertReplaceMaterial(UMaterialInstanceDynamic replaceMaterial)
	{
		List<UMaterialInstanceDynamic> list = new List<UMaterialInstanceDynamic>();
		bool result = false;
		for (int i = 0; i < ReplaceMaterialArray.Count; i++)
		{
			if (ReplaceMaterialArray[i] != replaceMaterial)
			{
				list.Add(ReplaceMaterialArray[i]);
			}
			else
			{
				result = true;
			}
		}
		ReplaceMaterialArray = list;
		MaterialDirty = true;
		return result;
	}

	public void SetFloat(FName property, float value)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (IsDynamicMaterialValid())
		{
			string key = ((object)property/*cast due to constrained. prefix*/).ToString();
			FloatParamDirty = true;
			if (!FloatParamMap.ContainsKey(key))
			{
				FloatParamMap[key] = new float[3]
				{
					DynamicMaterial.K2_GetScalarParameterValue(property),
					value + 1f,
					value
				};
			}
			else
			{
				FloatParamMap[key][2] = value;
			}
		}
	}

	public void RevertFloat(string propertyStr)
	{
		if (IsDynamicMaterialValid() && FloatParamMap.ContainsKey(propertyStr))
		{
			FloatParamDirty = true;
			float[] array = FloatParamMap[propertyStr];
			array[2] = array[0];
		}
	}

	public void SetColor(FName property, FLinearColor value)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		if (IsDynamicMaterialValid())
		{
			string key = ((object)property/*cast due to constrained. prefix*/).ToString();
			VectorParamDirty = true;
			ColorTempContainer colorTempContainer = new ColorTempContainer
			{
				ColorR = value.R,
				ColorG = value.G,
				ColorB = value.B,
				ColorA = value.A
			};
			if (!VectorParamMap.ContainsKey(key))
			{
				FLinearColor val = DynamicMaterial.K2_GetVectorParameterValue(property);
				ColorTempContainer colorTempContainer2 = new ColorTempContainer
				{
					ColorR = val.R,
					ColorG = val.G,
					ColorB = val.B,
					ColorA = val.A
				};
				VectorParamMap[key] = new ColorTempContainer[3] { colorTempContainer2, null, colorTempContainer };
			}
			else
			{
				VectorParamMap[key][2] = colorTempContainer;
			}
		}
	}

	public void RevertColor(string propertyStr)
	{
		if (IsDynamicMaterialValid() && VectorParamMap.ContainsKey(propertyStr))
		{
			VectorParamDirty = true;
			ColorTempContainer[] array = VectorParamMap[propertyStr];
			array[2] = array[0];
		}
	}

	public void SetTexture(FName property, UTexture value)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (IsDynamicMaterialValid())
		{
			string key = ((object)property/*cast due to constrained. prefix*/).ToString();
			TextureParamDirty = true;
			if (!TextureParamMap.ContainsKey(key))
			{
				TextureParamMap[key] = new UTexture[3]
				{
					DynamicMaterial.K2_GetTextureParameterValue(property),
					default,
					value
				};
			}
			else
			{
				TextureParamMap[key][2] = value;
			}
		}
	}

	public void RevertTexture(string propertyStr)
	{
		if (IsDynamicMaterialValid() && TextureParamMap.ContainsKey(propertyStr))
		{
			TextureParamDirty = true;
			UTexture[] array = TextureParamMap[propertyStr];
			array[2] = array[0];
		}
	}

	public void RevertProperty(FName property)
	{
		if (IsDynamicMaterialValid())
		{
			string propertyStr = ((object)property/*cast due to constrained. prefix*/).ToString();
			RevertColor(propertyStr);
			RevertFloat(propertyStr);
			RevertTexture(propertyStr);
		}
	}

	public void SetStarScarEnergy(float energy)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (IsDynamicMaterialValid() && IsStarScar)
		{
			SetFloat(RenderConfig.StarScarEnergyControl, energy);
		}
	}

	public bool IsDynamicMaterialValid()
	{
		if (DynamicMaterial != null)
		{
			return ((UnrealObject)DynamicMaterial).IsValid();
		}
		return false;
	}
}
