using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class ICharacterAirCurrentConfigT
{
	public long BulletId { get; set; }

	public IVectorInfoT Range { get; set; }

	public IVectorInfoT Offset { get; set; }

	public ICharacterAirCurrentConfigT()
	{
		BulletId = 0L;
		Range = null;
		Offset = null;
	}
}
