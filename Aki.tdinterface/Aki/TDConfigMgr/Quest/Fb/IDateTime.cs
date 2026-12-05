using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IDateTime
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IDateTime Instance;

	public virtual int Hours => Instance.Hours;

	public virtual int Minutes => Instance.Minutes;

	public virtual int? Days
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Days;
		}
	}

	public static IDateTime Create(Aki.UniverseEditor.Interface.Fbs.Quest.IDateTime? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDateTime
		{
			Instance = instance.Value
		};
	}
}
