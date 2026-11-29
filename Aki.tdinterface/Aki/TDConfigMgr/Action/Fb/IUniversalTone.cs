using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IUniversalTone
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IUniversalTone Instance;

	public virtual int UniversalToneId => Instance.UniversalToneId;

	public virtual int? TimberId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.TimberId;
		}
	}

	public static IUniversalTone Create(Aki.UniverseEditor.Interface.Fbs.Action.IUniversalTone? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IUniversalTone
		{
			Instance = instance.Value
		};
	}
}
