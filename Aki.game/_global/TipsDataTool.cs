public class TipsDataTool
{
	public static CommonComponentDefine.TipsAttributeData GetCommonTipsAttributeData(double propValue, double ratio, bool isRatio, int propId)
	{
		double attributeValue = GetAttributeValue(propValue, ratio, isRatio);
		return new CommonComponentDefine.TipsAttributeData(propId, attributeValue, isRatio);
	}

	public static double GetAttributeValue(double propValue, double ratio, bool isRatio)
	{
		double num = 0.0;
		if (isRatio)
		{
			return propValue / 10000.0 * (ratio / 10000.0);
		}
		return propValue * (ratio / 10000.0);
	}

	public static double GetPropRatioValue(double propValue, bool isRatio)
	{
		double num = 0.0;
		if (isRatio)
		{
			return propValue / 10000.0;
		}
		return propValue;
	}
}
