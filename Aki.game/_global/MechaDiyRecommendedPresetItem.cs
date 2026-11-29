using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.AutoAttach;
using UnrealEngine;

public class MechaDiyRecommendedPresetItem : AutoAttachItem<MechaPresetPlanData>, IStaticVariableResetter
{
	private enum EComponents
	{
		PresetBtn,
		MechaTexture,
		TagIconTexture,
		PresetNameTxt,
		QualityTexture
	}

	private const string PLACE_MECHA_MODEL_TEXTURE_PATH = "/Game/Aki/UI/UIResources/UiShop/Image/Mecha/T_MechaSkinTemp.T_MechaSkinTemp";

	public static UCurveFloat? ScaleCurve;

	public static UCurveFloat? AlphaCurve;

	private Action<int>? ClickCallback;

	private Action<int>? SelectCallback;

	static MechaDiyRecommendedPresetItem()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public MechaDiyRecommendedPresetItem(AActor? actor = null)
		: base(actor)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickPresetBtn));
		BtnBindInfo = list2;
	}

	protected override void OnRefreshItem(MechaPresetPlanData data)
	{
		((UUISelectableComponent)GetButton(0)).SetSelfInteractive(true);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), data.GetName());
		string path = (string.IsNullOrEmpty(data.GetIcon()) ? "/Game/Aki/UI/UIResources/UiShop/Image/Mecha/T_MechaSkinTemp.T_MechaSkinTemp" : data.GetIcon());
		SetTextureByPath(path, GetTexture(1));
		((UUIItem)GetTexture(2)).SetUIActive(false);
		((UUIItem)GetTexture(4)).SetUIActive(false);
	}

	protected override void OnMoveItem()
	{
		float currentMovePercentage = GetCurrentMovePercentage();
		RefreshScaleByCurve(currentMovePercentage);
		RefreshAlphaByCurve(currentMovePercentage);
	}

	protected override void OnBeforeDestroy()
	{
		ClickCallback = null;
		SelectCallback = null;
	}

	public static void CreateStaticDefaultValue()
	{
		ScaleCurve = null;
		AlphaCurve = null;
	}

	public static void ResetStaticDefaultValue()
	{
		ScaleCurve = null;
		AlphaCurve = null;
	}

	public override void OnSelect()
	{
		SelectCallback?.Invoke(GetCurrentShowItemIndex());
	}

	public void SetClickCallback(Action<int> callback)
	{
		ClickCallback = callback;
	}

	public void SetSelectCallback(Action<int> callback)
	{
		SelectCallback = callback;
	}

	public void RefreshHierarchyIndex()
	{
		UUIItem parentAsUIItem = RootItem.GetParentAsUIItem();
		if (parentAsUIItem == null)
		{
			return;
		}
		float alpha = RootItem.GetAlpha();
		TArray<UUIItem> uIChildren = parentAsUIItem.UIChildren;
		int num = 0;
		for (int i = 0; i < uIChildren.Num(); i++)
		{
			UUIItem val = uIChildren.Get(i);
			if (val != null && val.IsUIActiveSelf() && val.GetAlpha() < alpha)
			{
				num++;
			}
		}
		if (RootItem.GetHierarchyIndex() != num)
		{
			RootItem.SetHierarchyIndex(num);
		}
	}

	protected override void OnUnSelect()
	{
	}

	private void OnClickPresetBtn()
	{
		ClickCallback?.Invoke(GetCurrentShowItemIndex());
	}

	private void RefreshScaleByCurve(float percentage)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		float floatValue = ScaleCurve.GetFloatValue(percentage);
		RootItem.SetUIItemScale(new FVector(floatValue, floatValue, floatValue));
	}

	private void RefreshAlphaByCurve(float percentage)
	{
		RootItem.SetUIItemAlpha(AlphaCurve.GetFloatValue(percentage));
	}
}
