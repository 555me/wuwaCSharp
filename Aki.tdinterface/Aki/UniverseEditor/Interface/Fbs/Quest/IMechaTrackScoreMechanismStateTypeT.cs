using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IMechaTrackScoreMechanismStateTypeT
{
	public IStaticEntitiyMatchT EntitiyMatch { get; set; }

	public string State { get; set; }

	public int ScoreId { get; set; }

	public IMechaTrackScoreMechanismStateTypeT()
	{
		EntitiyMatch = null;
		State = null;
		ScoreId = 0;
	}
}
