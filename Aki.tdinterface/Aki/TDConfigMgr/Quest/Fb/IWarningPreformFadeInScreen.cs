using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IWarningPreformFadeInScreen : IWarningPreformType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IWarningPreformFadeInScreen Instance;

	public override EWarningPreformType Type => (EWarningPreformType)Instance.Type;

	public static IWarningPreformFadeInScreen Create(Aki.UniverseEditor.Interface.Fbs.Quest.IWarningPreformFadeInScreen? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWarningPreformFadeInScreen
		{
			Instance = instance.Value
		};
	}
}
