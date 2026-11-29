using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IOpenQuickHackCameraFovConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IOpenQuickHackCameraFovConfig Instance;

	public virtual int DefaultValue => Instance.DefaultValue;

	public virtual int Min => Instance.Min;

	public virtual int Max => Instance.Max;

	public static IOpenQuickHackCameraFovConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IOpenQuickHackCameraFovConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IOpenQuickHackCameraFovConfig
		{
			Instance = instance.Value
		};
	}
}
