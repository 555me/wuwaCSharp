using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ICheckPlayerInputBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ICheckPlayerInputBase Instance;

	public virtual ECheckPlayerInputType Type => (ECheckPlayerInputType)Instance.Type;

	public static ICheckPlayerInputBase Create(Aki.UniverseEditor.Interface.Fbs.Quest.ICheckPlayerInputBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICheckPlayerInputBase
		{
			Instance = instance.Value
		};
	}
}
