using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILifePointT
{
	public ESimpleGameplayType Type { get; set; }

	public ILifePointColorBoardT ColorBoard { get; set; }

	public int StepLimit { get; set; }

	public string TidDesc { get; set; }

	public List<ILifePointMaxStepRewardRuleItemT> MaxStepRewardRule { get; set; }

	public bool CloseUiAfterCompletion { get; set; }

	public byte NullMask { get; set; }

	public ILifePointT()
	{
		Type = ESimpleGameplayType.Cipher;
		ColorBoard = null;
		StepLimit = 0;
		TidDesc = null;
		MaxStepRewardRule = null;
		CloseUiAfterCompletion = false;
		NullMask = 0;
	}
}
