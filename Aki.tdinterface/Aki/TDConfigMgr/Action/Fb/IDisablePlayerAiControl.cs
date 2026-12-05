using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDisablePlayerAiControl : IPlayerAiControlBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDisablePlayerAiControl Instance;

	public override EPlayerAiControlType Type => (EPlayerAiControlType)Instance.Type;

	public static IDisablePlayerAiControl Create(Aki.UniverseEditor.Interface.Fbs.Action.IDisablePlayerAiControl? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDisablePlayerAiControl
		{
			Instance = instance.Value
		};
	}
}
