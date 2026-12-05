using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IParallaxAlignQuestConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public IVectorInfoT SourcePos { get; set; }

	public IVectorInfoT TargetPos { get; set; }

	public float ErrorRange { get; set; }

	public List<IParallaxPointPairT> ExtraPairs { get; set; }

	public bool DetectMisaligned { get; set; }

	public int BallEntity { get; set; }

	public float BrightnessAdjustRange { get; set; }

	public float DefaultBrightness { get; set; }

	public IColorT FinalColor { get; set; }

	public float FixationTime { get; set; }

	public byte NullMask { get; set; }

	public IParallaxAlignQuestConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		SourcePos = null;
		TargetPos = null;
		ErrorRange = 0f;
		ExtraPairs = null;
		DetectMisaligned = false;
		BallEntity = 0;
		BrightnessAdjustRange = 0f;
		DefaultBrightness = 0f;
		FinalColor = null;
		FixationTime = 0f;
		NullMask = 0;
	}
}
