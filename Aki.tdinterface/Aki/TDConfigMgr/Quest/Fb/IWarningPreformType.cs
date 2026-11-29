using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IWarningPreformType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IWarningPreformType Instance;

	public virtual EWarningPreformType Type => (EWarningPreformType)Instance.Type;

	public static IWarningPreformType Create(Aki.UniverseEditor.Interface.Fbs.Quest.IWarningPreformType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWarningPreformType
		{
			Instance = instance.Value
		};
	}
}
