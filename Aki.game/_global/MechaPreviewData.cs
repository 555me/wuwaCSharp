using System;
using Aki.Config;

public class MechaPreviewData : MechaBaseData
{
	private int AttrWorldLevel;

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
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		SuitData.Clear();
		AttributeData.Clear();
		AttrWorldLevel = WorldLevelModel.Instance.CurWorldLevel;
		AttributeData.FillAllLevelAttrFromConfig(ModelId, AttrWorldLevel);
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

	public void RefreshAttrIfWorldLevelChanged()
	{
		int curWorldLevel = WorldLevelModel.Instance.CurWorldLevel;
		if (AttrWorldLevel != curWorldLevel)
		{
			AttrWorldLevel = curWorldLevel;
			AttributeData.Clear();
			AttributeData.FillAllLevelAttrFromConfig(ModelId, AttrWorldLevel);
		}
	}
}
