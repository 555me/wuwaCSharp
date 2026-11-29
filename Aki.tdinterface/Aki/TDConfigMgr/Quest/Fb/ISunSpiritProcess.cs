using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ISunSpiritProcess
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ISunSpiritProcess Instance;

	public virtual int LauncherId => Instance.LauncherId;

	public virtual bool? IsRecycle
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsRecycle;
		}
	}

	public static ISunSpiritProcess Create(Aki.UniverseEditor.Interface.Fbs.Quest.ISunSpiritProcess? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISunSpiritProcess
		{
			Instance = instance.Value
		};
	}
}
