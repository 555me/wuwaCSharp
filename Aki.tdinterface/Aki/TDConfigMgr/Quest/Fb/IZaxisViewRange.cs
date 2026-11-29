using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IZaxisViewRange
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IZaxisViewRange Instance;

	public virtual int? Up
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Up;
		}
	}

	public virtual int? Down
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.Down;
		}
	}

	public static IZaxisViewRange Create(Aki.UniverseEditor.Interface.Fbs.Quest.IZaxisViewRange? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IZaxisViewRange
		{
			Instance = instance.Value
		};
	}
}
