using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IGroupAiModeDefault : IGroupAiMode
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IGroupAiModeDefault Instance;

	public override EGroupAiMode Type => (EGroupAiMode)Instance.Type;

	public static IGroupAiModeDefault Create(Aki.UniverseEditor.Interface.Fbs.Component.IGroupAiModeDefault? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IGroupAiModeDefault
		{
			Instance = instance.Value
		};
	}
}
