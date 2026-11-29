using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetFlowTemplateT
{
	public bool _Folded { get; set; }

	public IFlowTemplateModeT TemplateMode { get; set; }

	public IPosAndRotT TargetPos { get; set; }

	public ISetCameraAnimT CameraAnim { get; set; }

	public IVectorInfoT CameraOffset { get; set; }

	public IVectorInfoT CameraRotate { get; set; }

	public ICameraPosAndRotT CameraPosAndRot { get; set; }

	public ICameraSettingT CameraSetting { get; set; }

	public TShowTalkCameraMotionUnion CameraMotion { get; set; }

	public IFlowTemplateBlurTransitionEffectT TransitionEffect { get; set; }

	public List<IFlowActorIndexDataT> ActorIndexArray { get; set; }

	public List<IFlowTemplateInitialLookAtT> InitialLookAtArray { get; set; }

	public List<IActorVisibilityT> ActorVisibilityArray { get; set; }

	public float DelayTime { get; set; }

	public byte NullMask { get; set; }

	public ISetFlowTemplateT()
	{
		_Folded = false;
		TemplateMode = null;
		TargetPos = null;
		CameraAnim = null;
		CameraOffset = null;
		CameraRotate = null;
		CameraPosAndRot = null;
		CameraSetting = null;
		CameraMotion = null;
		TransitionEffect = null;
		ActorIndexArray = null;
		InitialLookAtArray = null;
		ActorVisibilityArray = null;
		DelayTime = 0f;
		NullMask = 0;
	}
}
