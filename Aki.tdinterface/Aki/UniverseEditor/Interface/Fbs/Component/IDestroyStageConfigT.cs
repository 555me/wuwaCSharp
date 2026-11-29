using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDestroyStageConfigT
{
	public float PerformDuration { get; set; }

	public long BulletId { get; set; }

	public List<IActionInfoT> Actions { get; set; }

	public byte NullMask { get; set; }

	public IDestroyStageConfigT()
	{
		PerformDuration = 0f;
		BulletId = 0L;
		Actions = null;
		NullMask = 0;
	}
}
