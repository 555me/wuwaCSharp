using System;

namespace CSharpScript.Game.Module.Menu.SubViews.BasicGraphicSetting;

public abstract class BasicGraphicSettingSliderData
{
	protected float MinValueInternal;

	protected float MaxValueInternal;

	protected float CurValueInternal;

	protected float DefaultValueInternal;

	protected string TitleInternal = "";

	protected EFunction? FunctionId;

	protected MenuData? MetaData;

	public Action<float> OnChangeValue = (float value) =>
	{
	};

	public MenuData MenuData => MetaData;

	public float MinValue => MinValueInternal;

	public float MaxValue => MaxValueInternal;

	public float CurValue => CurValueInternal;

	public float DefaultCurValue => DefaultValueInternal;

	public string Title => TitleInternal;

	public BasicGraphicSettingSliderData(MenuData metaData)
	{
		FunctionId = metaData.FunctionId;
		MinValueInternal = metaData.SliderRange[0];
		MaxValueInternal = metaData.SliderRange[1];
		CurValueInternal = ((float?)GameSettingsManager.Instance.GetCurrentValue(metaData.FunctionId)) ?? metaData.SliderDefault;
		DefaultValueInternal = metaData.SliderDefault;
		TitleInternal = metaData.FunctionName;
		MetaData = metaData;
	}

	public void OnApplyValue()
	{
		GameSettingsManager.Instance.HandleValueChange(FunctionId.Value, (int)CurValueInternal, EGameSettingsApplyReason.WhenUi);
	}
}
