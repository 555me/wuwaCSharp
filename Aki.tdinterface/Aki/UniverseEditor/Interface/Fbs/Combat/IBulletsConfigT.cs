using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Combat;

public class IBulletsConfigT
{
	public List<IBulletConfigT> Bullets { get; set; }

	public IBulletsConfigT()
	{
		Bullets = null;
	}
}
