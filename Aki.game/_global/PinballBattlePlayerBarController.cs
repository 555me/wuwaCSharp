using System;
using System.Collections.Generic;
using CSharpScript.Game.KuroSimpleCombat.PB;
using UnrealEngine;

public class PinballBattlePlayerBarController
{
	private FName MaterialParamName;

	private int Combo;

	private int ComboLevel;

	private int[] LevelComboCounts = Array.Empty<int>();

	private int MaxCombo;

	private Dictionary<int, UMaterialInstanceDynamic>? MaterialMap;

	private UNiagaraComponent? FullComboEffect;

	private bool IsShowFullComboEffect;

	private PinballBattleSubModel? Model;

	[StaticVariableRuleIgnore]
	private static readonly Stat UpdateStat = Stat.Create("PinballBattlePlayerBarController.UpdatePlayerBar", "", "");

	public void Init(AKSC_Shape2D_Entity_Bar playerBar, PinballBattleSubModel model)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected Obj, but got Unknown
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected Obj, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		Model = model;
		MaterialMap = new Dictionary<int, UMaterialInstanceDynamic>();
		MaterialParamName = new FName("Dissolve_Dissolve");
		FName val = new FName("Dissolve_Smooth");
		TArray<UActorComponent> val2 = ((AActor)playerBar).K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UStaticMeshComponent.StaticClass()));
		if (val2 != null)
		{
			for (int i = 0; i < val2.Num(); i++)
			{
				UStaticMeshComponent val3 = (UStaticMeshComponent)val2.Get(i);
				string name = ((UnrealUObject)val3).GetName();
				switch (name)
				{
				case "Level1":
				case "Level2":
				case "Level3":
				{
					int key = int.Parse(name[5].ToString());
					UMaterialInstanceDynamic val4 = ((UPrimitiveComponent)val3).CreateDynamicMaterialInstance(0, ((UPrimitiveComponent)val3).GetMaterial(0), default(FName));
					if (val4 != null)
					{
						val4.SetScalarParameterValue(MaterialParamName, 0f);
						val4.SetScalarParameterValue(val, 100000f);
						MaterialMap[key] = val4;
					}
					break;
				}
				case "Bg":
					((UMeshComponent)val3).SetScalarParameterValueOnMaterials(MaterialParamName, 1f);
					break;
				}
			}
		}
		TArray<UActorComponent> val5 = ((AActor)playerBar).K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UNiagaraComponent.StaticClass()));
		if (val5 != null)
		{
			for (int j = 0; j < val5.Num(); j++)
			{
				UNiagaraComponent val6 = (UNiagaraComponent)val5.Get(j);
				if (((UnrealUObject)val6).GetName() == "FullCombo")
				{
					FullComboEffect = val6;
					break;
				}
			}
		}
		UKSC_DA_Shape2D_World shapeWorldDa = model.ShapeWorldDa;
		if (shapeWorldDa != null)
		{
			float comboEfficiency = model.ComboEfficiency;
			LevelComboCounts = new int[4]
			{
				0,
				(int)Math.Ceiling((float)shapeWorldDa.PowerCollisionCount1 * Math.Max(1f - comboEfficiency, 0f)),
				(int)Math.Ceiling((float)shapeWorldDa.PowerCollisionCount2 * Math.Max(1f - comboEfficiency, 0f)),
				(int)Math.Ceiling((float)shapeWorldDa.PowerCollisionCount3 * Math.Max(1f - comboEfficiency, 0f))
			};
			MaxCombo = LevelComboCounts[3];
		}
		ResetPlayerBar();
	}

	public void Destroy()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Model = null;
		MaterialMap?.Clear();
		MaterialParamName = default;
		FullComboEffect = null;
	}

	public void Update()
	{
		if (Model == null)
		{
			return;
		}
		int combo = Model.Combo;
		if (combo != Combo)
		{
			Combo = combo;
			if (combo != 0)
			{
				UpdatePlayerBar();
			}
			else
			{
				ComboLevel = 0;
				ResetPlayerBar();
			}
		}
		if (MaxCombo > 0)
		{
			ShowFullComboEffect(combo >= MaxCombo);
		}
	}

	private void UpdatePlayerBar()
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 1; i < LevelComboCounts.Length; i++)
		{
			int num = LevelComboCounts[i];
			int num2 = LevelComboCounts[i - 1];
			if (Combo >= num)
			{
				if (ComboLevel < i)
				{
					ComboLevel = i;
					if (MaterialMap != null && MaterialMap.TryGetValue(i, out UMaterialInstanceDynamic value))
					{
						value.SetScalarParameterValue(MaterialParamName, 1f);
					}
				}
			}
			else if (ComboLevel == i - 1)
			{
				float num3 = Math.Min((float)(Combo - num2) / (float)(num - num2), 1f);
				if (MaterialMap != null && MaterialMap.TryGetValue(i, out UMaterialInstanceDynamic value2))
				{
					value2.SetScalarParameterValue(MaterialParamName, num3);
				}
			}
		}
	}

	private void ResetPlayerBar()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (MaterialMap == null)
		{
			return;
		}
		foreach (UMaterialInstanceDynamic value in MaterialMap.Values)
		{
			value.SetScalarParameterValue(MaterialParamName, 0f);
		}
	}

	private void ShowFullComboEffect(bool isShow)
	{
		if (isShow != IsShowFullComboEffect)
		{
			IsShowFullComboEffect = isShow;
			UNiagaraComponent? fullComboEffect = FullComboEffect;
			if (fullComboEffect != null)
			{
				((USceneComponent)fullComboEffect).SetHiddenInGame(!isShow, false);
			}
		}
	}
}
