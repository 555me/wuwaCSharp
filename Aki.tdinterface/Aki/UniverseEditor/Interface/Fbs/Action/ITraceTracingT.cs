using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITraceTracingT
{
	public ESimpleGameplayType Type { get; set; }

	public ETraceTracingImageType ImageResourceType { get; set; }

	public ITraceTracingGridBoardT BoardConfig { get; set; }

	public int StepLimit { get; set; }

	public List<ITraceTracingMaxStepRewardRuleItemT> MaxStepRewardRule { get; set; }

	public bool RemainUiAfterCompletion { get; set; }

	public byte NullMask { get; set; }

	public ITraceTracingT()
	{
		Type = ESimpleGameplayType.Cipher;
		ImageResourceType = ETraceTracingImageType.None;
		BoardConfig = null;
		StepLimit = 0;
		MaxStepRewardRule = null;
		RemainUiAfterCompletion = false;
		NullMask = 0;
	}
}
