using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IRoleMotionInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IRoleMotionInteractType Instance;

	public virtual ERoleMotionInteractType Type => (ERoleMotionInteractType)Instance.Type;

	public static IRoleMotionInteractType Create(Aki.UniverseEditor.Interface.Fbs.Component.IRoleMotionInteractType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRoleMotionInteractType
		{
			Instance = instance.Value
		};
	}
}
