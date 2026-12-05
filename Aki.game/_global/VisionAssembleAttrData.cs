using System;
using Aki.Config;

public class VisionAssembleAttrData
{
	public bool CompareMode;

	public int AttrId;

	public bool IfPercentage;

	public int CurrentValue;

	public int CompareValue;

	public bool IsHighLight;

	public int GetPriority()
	{
		int[] visionAttrSortArray = PhantomBattleConfig.Instance.GetVisionAttrSortArray();
		int num = -1;
		for (int i = 0; i < visionAttrSortArray.Length; i++)
		{
			if (visionAttrSortArray[i] == AttrId)
			{
				num = i;
				break;
			}
		}
		if (num == -1)
		{
			return 0;
		}
		return 999 - num;
	}

	public int GetId()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(AttrId);
		if (!propertyIndexInfo.HasValue)
		{
			return 0;
		}
		PropertyIndex value = propertyIndexInfo.Value;
		return value.Id;
	}
}
