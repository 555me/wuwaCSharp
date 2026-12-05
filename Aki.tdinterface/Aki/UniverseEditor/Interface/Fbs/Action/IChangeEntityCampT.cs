using Aki.UniverseEditor.Interface.Fbs.Match;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IChangeEntityCampT
{
	public int TargetEntity { get; set; }

	public ECamp Camp { get; set; }

	public IChangeEntityCampT()
	{
		TargetEntity = 0;
		Camp = ECamp.Player;
	}
}
