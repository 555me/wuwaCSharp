using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITakePhoto2ConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public string TidConditionDescription { get; set; }

	public string TargetPreviewImagePath { get; set; }

	public ITakePhoto2TimeConditionT TimeCondition { get; set; }

	public ITakePhoto2PosConditionT PosCondition { get; set; }

	public ITakePhoto2CameraFovConditionT FovCondition { get; set; }

	public ITakePhoto2SequenceConditionT SequenceCondition { get; set; }

	public string BoundCameraSeqPath { get; set; }

	public string BackgroundImagePath { get; set; }

	public List<TTakePhoto2TargetConfigUnion> PhotoTargets { get; set; }

	public ITakePhoto2BeforeYourEyesModeT PhotoMode { get; set; }

	public bool CanDetectWhenNotTracking { get; set; }

	public ITakePhoto2CustomFovRangeT CustomFovRange { get; set; }

	public byte NullMask { get; set; }

	public ITakePhoto2ConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		TidConditionDescription = null;
		TargetPreviewImagePath = null;
		TimeCondition = null;
		PosCondition = null;
		FovCondition = null;
		SequenceCondition = null;
		BoundCameraSeqPath = null;
		BackgroundImagePath = null;
		PhotoTargets = null;
		PhotoMode = null;
		CanDetectWhenNotTracking = false;
		CustomFovRange = null;
		NullMask = 0;
	}
}
