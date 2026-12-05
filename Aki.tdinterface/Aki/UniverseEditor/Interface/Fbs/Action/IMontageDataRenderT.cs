using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMontageDataRenderT
{
	public int ActorIndex { get; set; }

	public IMontageParamT BaseMontage { get; set; }

	public bool EndLoopingMontage { get; set; }

	public bool EndMontageDirectly { get; set; }

	public bool StartFromLoop { get; set; }

	public IMontageParamT OverlayMontage { get; set; }

	public int FaceExpressionId { get; set; }

	public bool KeepFaceExpression { get; set; }

	public float DelayTime { get; set; }

	public List<IActorFxEmotePlayT> FxEmote { get; set; }

	public byte NullMask { get; set; }

	public IMontageDataRenderT()
	{
		ActorIndex = 0;
		BaseMontage = null;
		EndLoopingMontage = false;
		EndMontageDirectly = false;
		StartFromLoop = false;
		OverlayMontage = null;
		FaceExpressionId = 0;
		KeepFaceExpression = false;
		DelayTime = 0f;
		FxEmote = null;
		NullMask = 0;
	}
}
