namespace CSharpScript.Game.Module.Menu;

public class FunctionItemViewTool
{
	public static float GetSliderPosition(float[] rangeList, float value, int digit = 0)
	{
		float num = rangeList[0];
		float num2 = rangeList[1];
		float rangePct = MathUtils.Instance.GetRangePct(num, num2, value);
		return MathUtils.Instance.GetFloatPointFloor(rangePct * num2, digit);
	}

	public static float GetSliderDisplayValue(MenuData data, float actualValue)
	{
		float[] sliderRange = data.SliderRange;
		float num = sliderRange[0];
		float num2 = sliderRange[1];
		float[] sliderRangeDisplay = data.SliderRangeDisplay;
		float num3 = sliderRangeDisplay[0];
		float num4 = sliderRangeDisplay[1];
		float num5 = MathUtils.Instance.RangeClamp(actualValue, num, num2, num3, num4);
		return (float)MathUtils.Instance.GetRoundToNDecimalPlaces((double)num5, data.SliderDigits);
	}

	public static float GetActualSliderStep(MenuData data, float displayStep)
	{
		float[] sliderRange = data.SliderRange;
		float num = sliderRange[0];
		float num2 = sliderRange[1];
		float[] sliderRangeDisplay = data.SliderRangeDisplay;
		float num3 = sliderRangeDisplay[0];
		float num4 = sliderRangeDisplay[1];
		return displayStep / (num4 - num3) * (num2 - num);
	}
}
