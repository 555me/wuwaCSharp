using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISequenceInteractStageT
{
	public List<TInteractEffectUnion> EnterStageEffects { get; set; }

	public List<IInteractPointT> InteractPoints { get; set; }

	public string UiTipText { get; set; }

	public bool IsResetAfterStageEnd { get; set; }

	public byte NullMask { get; set; }

	public ISequenceInteractStageT()
	{
		EnterStageEffects = null;
		InteractPoints = null;
		UiTipText = null;
		IsResetAfterStageEnd = false;
		NullMask = 0;
	}
}
