using System;
using Aki.Config;

public class MechaPreviewData : MechaBaseData
{
	public MechaPreviewData(int modelId)
		: base(modelId)
	{
	}

	public override bool IsTrialMecha()
	{
		return false;
	}

	public void RefreshFromConfig()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		SuitData.Clear();
		AttributeData.Clear();
		AttributeData.FillLevelBaseAttrFromConfig(ModelId, Level);
		for (int i = 1; i <= 5; i++)
		{
			SuitData.SetAppearance(i, 0);
		}
		Nullable mechaModelStuntInfo = MechaSystemConfig.Instance.GetMechaModelStuntInfo(ModelId);
		if (mechaModelStuntInfo.HasValue)
		{
			MechaModelStuntInfo valueOrDefault = mechaModelStuntInfo.GetValueOrDefault();
			StuntData.RefreshFreeStuntWheelSlots(valueOrDefault.GetDefaultFreeStuntsArray());
			StuntData.RefreshDynamicStuntMap(valueOrDefault.DefaultDynamicStuntsIter());
		}
	}
}
