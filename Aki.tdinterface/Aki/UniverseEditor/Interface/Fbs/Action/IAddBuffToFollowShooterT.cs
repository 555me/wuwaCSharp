using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAddBuffToFollowShooterT
{
	public List<long> BuffIds { get; set; }

	public int FollowShooterId { get; set; }

	public byte NullMask { get; set; }

	public IAddBuffToFollowShooterT()
	{
		BuffIds = null;
		FollowShooterId = 0;
		NullMask = 0;
	}
}
