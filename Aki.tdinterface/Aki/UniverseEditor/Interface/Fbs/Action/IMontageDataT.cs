using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMontageDataT
{
	public int ActorIndex { get; set; }

	public int MontageId { get; set; }

	public bool IsAbpMontage { get; set; }

	public bool IsLoop { get; set; }

	public bool KeepPose { get; set; }

	public float DelayTime { get; set; }

	public bool EndLoopingMontage { get; set; }

	public bool EndMontageDirectly { get; set; }

	public bool StartFromLoop { get; set; }

	public IMontageParamT OverlayMontage { get; set; }

	public int FaceExpressionId { get; set; }

	public bool KeepFaceExpression { get; set; }

	public List<IActorFxEmotePlayT> FxEmote { get; set; }

	public ushort NullMask { get; set; }

	public IMontageDataT()
	{
		ActorIndex = 0;
		MontageId = 0;
		IsAbpMontage = false;
		IsLoop = false;
		KeepPose = false;
		DelayTime = 0f;
		EndLoopingMontage = false;
		EndMontageDirectly = false;
		StartFromLoop = false;
		OverlayMontage = null;
		FaceExpressionId = 0;
		KeepFaceExpression = false;
		FxEmote = null;
		NullMask = 0;
	}
}
