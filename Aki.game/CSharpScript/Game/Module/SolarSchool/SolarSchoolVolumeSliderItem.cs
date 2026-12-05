using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Menu;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolVolumeSliderItem : SyncGridProxyAbstract<EFunction>
{
	private class EComponents
	{
		public const int Title = 0;

		public const int Slider = 1;

		public const int Value = 2;
	}

	private EFunction FunctionId;

	private UUIExtendToggle? RootToggle;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUISliderComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = ((AActor)RootActor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIExtendToggle.StaticClass()));
		RootToggle = (UUIExtendToggle?)(object)((componentByClass is UUIExtendToggle) ? componentByClass : null);
		UUIExtendToggle? rootToggle = RootToggle;
		if (rootToggle != null)
		{
			rootToggle.SetToggleGroup((AActor)null);
		}
		UUIExtendToggle? rootToggle2 = RootToggle;
		if (rootToggle2 != null)
		{
			rootToggle2.SetToggleStateForce((EToggleState)0, false, true, false);
		}
		UUIExtendToggle? rootToggle3 = RootToggle;
		if (rootToggle3 != null)
		{
			rootToggle3.CanExecuteChange.Bind((Func<bool>)(() => false));
		}
		GetSlider(1).OnValueChangeCb.Bind((Action<float>)OnValueChange);
	}

	public override void Refresh(EFunction functionId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		FunctionId = functionId;
		Nullable menuConfigByFunctionId = MenuBaseConfig.Instance.GetMenuConfigByFunctionId((int)functionId);
		if (menuConfigByFunctionId.HasValue)
		{
			MenuData menuData = new MenuData(menuConfigByFunctionId.Value);
			LguiUtil.Instance.SetLocalTextNew(GetText(0), menuData.FunctionName);
			float[] sliderRange = menuData.SliderRange;
			float currentValueSafelyFloat = GameSettingsManager.Instance.GetCurrentValueSafelyFloat(functionId, menuData.SliderDefault);
			UUISliderComponent? slider = GetSlider(1);
			slider.SetMaxValue(sliderRange[1], true, false);
			slider.SetMinValue(sliderRange[0], true, false);
			slider.SetValue(MathUtils.Instance.Clamp(currentValueSafelyFloat, sliderRange[0], sliderRange[1]), false);
			RefreshValueText(currentValueSafelyFloat, menuData);
		}
	}

	protected override void OnBeforeDestroy()
	{
		UUIExtendToggle? rootToggle = RootToggle;
		if (rootToggle != null)
		{
			((FScriptDelegate)rootToggle.CanExecuteChange).Unbind();
		}
		RootToggle = null;
		((FScriptDelegate)GetSlider(1).OnValueChangeCb).Unbind();
	}

	private void OnValueChange(float value)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable menuConfigByFunctionId = MenuBaseConfig.Instance.GetMenuConfigByFunctionId((int)FunctionId);
		if (menuConfigByFunctionId.HasValue)
		{
			MenuData menuData = new MenuData(menuConfigByFunctionId.Value);
			float value2 = RefreshValueText(value, menuData);
			MenuController.Instance.HandleFireSaveMenuChange(menuData, value2);
		}
	}

	private float RefreshValueText(float value, MenuData menuData)
	{
		float sliderDisplayValue = FunctionItemViewTool.GetSliderDisplayValue(menuData, value);
		GetText(2).SetText(sliderDisplayValue.ToString(), true);
		return sliderDisplayValue;
	}
}
