using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IRenderPlayerRoleMontageControl
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IRenderPlayerRoleMontageControl Instance;

	public virtual ERenderPlayerRoleMontageControlType Type => (ERenderPlayerRoleMontageControlType)Instance.Type;

	public static IRenderPlayerRoleMontageControl Create(Aki.UniverseEditor.Interface.Fbs.Action.IRenderPlayerRoleMontageControl? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRenderPlayerRoleMontageControl
		{
			Instance = instance.Value
		};
	}
}
