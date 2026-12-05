using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICreateStageConfigT
{
	public float PerformDuration { get; set; }

	public ICreateBulletConfigT BulletConfig { get; set; }

	public List<IActionInfoT> Actions { get; set; }

	public byte NullMask { get; set; }

	public ICreateStageConfigT()
	{
		PerformDuration = 0f;
		BulletConfig = null;
		Actions = null;
		NullMask = 0;
	}
}
