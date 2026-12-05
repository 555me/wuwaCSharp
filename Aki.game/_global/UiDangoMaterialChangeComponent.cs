using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class UiDangoMaterialChangeComponent : UiModelComponentBase
{
	private const string SELECT_MATERIAL_PATH = "/Game/Aki/Character/NPC/Tuanzi/HYtuanzi_jinxi/Model/MI_Tuanzi_Stroke_90001.MI_Tuanzi_Stroke_90001";

	protected UiModelActorComponent UiModelActorComponent;

	private UMaterialInstance ReplaceMaterial;

	private readonly Dictionary<int, UMaterialInterface> OriginalMaterialMap = new Dictionary<int, UMaterialInterface>();

	private readonly FName[] SlotNameList = new FName[3]
	{
		new FName("OL_Hair"),
		new FName("OL_Face"),
		new FName("OL_Item")
	};

	protected override void OnInit()
	{
		UiModelActorComponent = Owner.CheckGetComponent<UiModelActorComponent>();
		ResourceSystem.Instance.LoadAsync<UMaterialInstance>("/Game/Aki/Character/NPC/Tuanzi/HYtuanzi_jinxi/Model/MI_Tuanzi_Stroke_90001.MI_Tuanzi_Stroke_90001", (Action<UMaterialInstance, string>)((UMaterialInstance? materialInstance, string _) =>
		{
			if (materialInstance != null && ((UnrealObject)materialInstance).IsValid())
			{
				ReplaceMaterial = materialInstance;
			}
		}), 100, "Ui.UiSceneModel");
	}

	protected override void OnStart()
	{
		EventSystem.Instance.AddWithTarget(Owner, EEventName.OnUiModelLoadComplete, OnModelLoadComplete);
	}

	protected override void OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget(Owner, EEventName.OnUiModelLoadComplete, OnModelLoadComplete);
	}

	private void OnModelLoadComplete()
	{
		InitOriginalMaterialMap();
	}

	private void InitOriginalMaterialMap()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		OriginalMaterialMap.Clear();
		USkeletalMeshComponent mainMeshComponent = UiModelActorComponent.MainMeshComponent;
		FName[] slotNameList = SlotNameList;
		foreach (FName val in slotNameList)
		{
			int materialIndex = ((UMeshComponent)mainMeshComponent).GetMaterialIndex(val);
			if (materialIndex >= 0)
			{
				UMaterialInterface material = ((UPrimitiveComponent)mainMeshComponent).GetMaterial(materialIndex);
				if (material != null)
				{
					OriginalMaterialMap[materialIndex] = material;
				}
			}
		}
	}

	public void ReplaceSelectMaterial(bool isReplace)
	{
		CharRenderingComponent charRenderingComponent = UiModelActorComponent.CharRenderingComponent;
		if (isReplace)
		{
			charRenderingComponent.SetMaterialReplaceV2((UMaterialInterface)(object)ReplaceMaterial, (EKuroCharBodySpecifiedType)0, (EKuroCharSlotSpecifiedType)3, (EKuroCharMeshPart)17);
		}
		else
		{
			charRenderingComponent.RemoveExternalMaterialReplaceV2((EKuroCharBodySpecifiedType)0, (EKuroCharSlotSpecifiedType)3, (EKuroCharMeshPart)17);
		}
	}

	public UiDangoMaterialChangeComponent()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
	}
}
