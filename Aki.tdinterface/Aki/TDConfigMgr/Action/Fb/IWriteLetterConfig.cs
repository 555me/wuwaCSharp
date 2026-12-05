using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IWriteLetterConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IWriteLetterConfig Instance;

	public virtual int LetterId => Instance.LetterId;

	public static IWriteLetterConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IWriteLetterConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWriteLetterConfig
		{
			Instance = instance.Value
		};
	}
}
