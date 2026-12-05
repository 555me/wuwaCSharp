using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.SimpleCombat._3_3Pinball.GameBase.SpawnObj;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.KuroSimpleCombat.PB;

public class PinballBattleFeverBarController
{
	private UKSC_AttrSet? AttrSet;

	private UMaterialInstanceDynamic? FeverBarMaterial;

	private FName MaterialParamName;

	private float FeverValue;

	private float FeverMaxValue;

	private float DissolveMin;

	private float DissolveMax = 1f;

	private float DissolveRange = 1f;

	private FOnKSCAttrChange? DelegateFeverAttrChange;

	private FOnKSCAttrChange? DelegateFeverMaxAttrChange;

	private bool IsInProgress;

	[StaticVariableRuleIgnore]
	private static readonly Stat UpdateStat = Stat.Create("PinballBattlePlayerBarController.UpdateFeverBar", "", "");

	public void Init(BP_Fever_Bar_C feverBar, float dissolveMin, float dissolveMax, UMaterialInstance? material)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected Obj, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		MaterialParamName = new FName("Dissolve_Dissolve");
		TArray<UActorComponent> val = ((AActor)feverBar).K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UStaticMeshComponent.StaticClass()));
		if (val != null)
		{
			for (int i = 0; i < val.Num(); i++)
			{
				UStaticMeshComponent val2 = (UStaticMeshComponent)val.Get(i);
				string name = ((UnrealUObject)val2).GetName();
				if (name == "Mesh")
				{
					UMaterialInstanceDynamic val3 = ((UPrimitiveComponent)val2).CreateDynamicMaterialInstance(0, ((UPrimitiveComponent)val2).GetMaterial(0), default(FName));
					if (val3 != null)
					{
						val3.SetScalarParameterValue(MaterialParamName, 0f);
						FeverBarMaterial = val3;
					}
				}
				else if (name == "Bg")
				{
					if (material != null)
					{
						((UPrimitiveComponent)val2).SetMaterial(0, (UMaterialInterface)(object)material);
					}
					((UMeshComponent)val2).SetScalarParameterValueOnMaterials(MaterialParamName, 1f);
				}
			}
		}
		DissolveMin = dissolveMin;
		DissolveMax = dissolveMax;
		DissolveRange = DissolveMax - DissolveMin;
	}

	public void BindAttr(AKSC_Shape2D_Entity_TeamPlayer kscTeamPlayer)
	{
		UKSC_SkillComp skillComp = ((AKSC_Entity)kscTeamPlayer).GetSkillComp();
		UKSC_AttrSet val = ((skillComp != null) ? skillComp.AttrSet_ : null);
		if (val != null)
		{
			AttrSet = val;
			TMap<EKSC_AttrType, int> attrs_ = val.Attrs_;
			FeverValue = ((attrs_ != null) ? DictionaryExtension.GetValueOrNull<EKSC_AttrType, int>((IReadOnlyDictionary<EKSC_AttrType, int>)attrs_, (EKSC_AttrType)80) : ((int?)null)).GetValueOrDefault();
			TMap<EKSC_AttrType, int> attrs_2 = val.Attrs_;
			FeverMaxValue = ((attrs_2 != null) ? DictionaryExtension.GetValueOrNull<EKSC_AttrType, int>((IReadOnlyDictionary<EKSC_AttrType, int>)attrs_2, (EKSC_AttrType)81) : ((int?)null)).GetValueOrDefault();
			DelegateFeverAttrChange = DelegateUtils.ToManualReleaseDelegate<FOnKSCAttrChange>((Delegate)new Action<EKSC_AttrType, int>(OnFeverAttrChange));
			DelegateFeverMaxAttrChange = DelegateUtils.ToManualReleaseDelegate<FOnKSCAttrChange>((Delegate)new Action<EKSC_AttrType, int>(OnFeverMaxAttrChange));
			val.AssignAttrListen((EKSC_AttrType)80, ref DelegateFeverAttrChange);
			val.AssignAttrListen((EKSC_AttrType)81, ref DelegateFeverMaxAttrChange);
			UpdateFeverBar();
		}
	}

	public void Destroy()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		MaterialParamName = default;
		if (AttrSet != null)
		{
			if (DelegateFeverAttrChange != null)
			{
				AttrSet.RemoveAttrListen((EKSC_AttrType)80, ref DelegateFeverAttrChange);
			}
			if (DelegateFeverMaxAttrChange != null)
			{
				AttrSet.RemoveAttrListen((EKSC_AttrType)81, ref DelegateFeverMaxAttrChange);
			}
			AttrSet = null;
		}
		if (DelegateFeverAttrChange != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<EKSC_AttrType, int>(OnFeverAttrChange));
			DelegateFeverAttrChange = null;
		}
		if (DelegateFeverMaxAttrChange != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<EKSC_AttrType, int>(OnFeverMaxAttrChange));
			DelegateFeverMaxAttrChange = null;
		}
	}

	private void UpdateFeverBar()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		float num = ((FeverMaxValue > 0f) ? (FeverValue / FeverMaxValue) : 0f);
		float num2 = DissolveMin + num * DissolveRange;
		UMaterialInstanceDynamic? feverBarMaterial = FeverBarMaterial;
		if (feverBarMaterial != null)
		{
			feverBarMaterial.SetScalarParameterValue(MaterialParamName, num2);
		}
	}

	private void OnFeverAttrChange(EKSC_AttrType attrType, int value)
	{
		FeverValue = value;
		RefreshFever();
		UpdateFeverBar();
	}

	private void OnFeverMaxAttrChange(EKSC_AttrType attrType, int value)
	{
		FeverMaxValue = value;
		RefreshFever();
		UpdateFeverBar();
	}

	private void RefreshFever()
	{
		bool flag = FeverValue <= 0f;
		bool flag2 = FeverValue >= FeverMaxValue;
		if (!flag && !flag2)
		{
			IsInProgress = true;
		}
		else if (IsInProgress)
		{
			IsInProgress = false;
			if (flag2)
			{
				EventSystem.Instance.Emit(EEventName.OnPinballFeverChange, p1: true);
			}
			else if (flag)
			{
				EventSystem.Instance.Emit(EEventName.OnPinballFeverChange, p1: false);
			}
		}
	}
}
