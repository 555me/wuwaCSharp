using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IBatchBulletItemT
{
	public int Time { get; set; }

	public List<IBatchBulletCasterT> CasterList { get; set; }

	public IBatchBulletItemT()
	{
		Time = 0;
		CasterList = null;
	}
}
