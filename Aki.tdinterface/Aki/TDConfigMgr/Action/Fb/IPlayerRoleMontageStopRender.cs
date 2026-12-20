using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPlayerRoleMontageStopRender : IRenderPlayerRoleMontageControl
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPlayerRoleMontageStopRender Instance;

	public override ERenderPlayerRoleMontageControlType Type => (ERenderPlayerRoleMontageControlType)Instance.Type;

	public static IPlayerRoleMontageStopRender Create(Aki.UniverseEditor.Interface.Fbs.Action.IPlayerRoleMontageStopRender? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPlayerRoleMontageStopRender
		{
			Instance = instance.Value
		};
	}
}
