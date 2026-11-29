using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IResetPresentationFailureT
{
	public EResetPresentationType Type { get; set; }

	public float Duration { get; set; }

	public List<int> GamePlayCues { get; set; }

	public IResetPresentationFailureT()
	{
		Type = EResetPresentationType.Failure;
		Duration = 0f;
		GamePlayCues = null;
	}
}
