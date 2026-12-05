using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IBubbleCylinderConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IBubbleCylinderConfig Instance;

	public virtual float Radius => Instance.Radius;

	public virtual float Height => Instance.Height;

	public static IBubbleCylinderConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IBubbleCylinderConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBubbleCylinderConfig
		{
			Instance = instance.Value
		};
	}
}
