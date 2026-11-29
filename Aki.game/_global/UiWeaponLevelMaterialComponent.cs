using System;
using AkiClient.Game.Aki.Data.Entity.Struct;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.WeaponLevelMaterial;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class UiWeaponLevelMaterialComponent : UiModelComponentBase
{
	private UiModelDataComponent? ModelDataComponent;

	private UiModelActorComponent? ActorComponent;

	private UiModelLoadComponent? LoadComponent;

	private int BreachLevel;

	private bool IsTypeLoaded;

	protected override void OnInit()
	{
		ModelDataComponent = Owner.CheckGetComponent<UiModelDataComponent>();
		ActorComponent = Owner.CheckGetComponent<UiModelActorComponent>();
		LoadComponent = Owner.CheckGetComponent<UiModelLoadComponent>();
	}

	protected override void OnStart()
	{
		EventSystem.Instance.AddWithTarget(Owner, EEventName.OnUiModelLoadComplete, TryApply);
		ResourceSystem.Instance.LoadTypeAsync("BP_CharacterRenderingFunctionLibrary_C", (Action)(() =>
		{
			IsTypeLoaded = true;
			TryApply();
		}), "Ui.WeaponUi");
	}

	protected override void OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget(Owner, EEventName.OnUiModelLoadComplete, TryApply);
	}

	public void SetBreachLevel(int breachLevel)
	{
		BreachLevel = breachLevel;
	}

	public void TryApply()
	{
		if (!IsTypeLoaded || ModelDataComponent.GetModelLoadState() != EUiModelLoadState.LoadComplete)
		{
			return;
		}
		USkeletalMeshComponent val = ActorComponent?.MainMeshComponent;
		if (val != null)
		{
			WeaponModel.Instance.SetWeaponBreachLevelForMesh(val, BreachLevel);
			SModelConfig? modelConfig = ModelUtil.GetModelConfig(ModelDataComponent.ModelConfigId);
			object obj;
			if (modelConfig == null)
			{
				obj = null;
			}
			else
			{
				FSoftObjectPath dA = modelConfig.DA;
				obj = ((dA != null) ? dA.GetAssetPathString() : null);
			}
			string text = (string)obj;
			if (!string.IsNullOrEmpty(text) && LoadComponent?.GetLoadedResource(text) is PD_WeaponLevelMaterialDatas_C data)
			{
				WeaponController.Instance.ApplyWeaponLevelMaterial((USkinnedMeshComponent)(object)val, data, BreachLevel);
			}
		}
	}
}
