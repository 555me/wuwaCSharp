using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IRenderTrajectoryConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IRenderTrajectoryConfig Instance;

	public virtual float Time => Instance.Time;

	public virtual string Effect => Instance.Effect;

	public static IRenderTrajectoryConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IRenderTrajectoryConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRenderTrajectoryConfig
		{
			Instance = instance.Value
		};
	}
}
