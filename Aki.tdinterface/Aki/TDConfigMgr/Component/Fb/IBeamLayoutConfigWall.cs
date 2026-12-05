using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IBeamLayoutConfigWall : IBeamLayoutConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IBeamLayoutConfigWall Instance;

	public override EBeamLayoutType Type => (EBeamLayoutType)Instance.Type;

	public virtual int Count => Instance.Count;

	public virtual float Distance => Instance.Distance;

	public static IBeamLayoutConfigWall Create(Aki.UniverseEditor.Interface.Fbs.Component.IBeamLayoutConfigWall? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBeamLayoutConfigWall
		{
			Instance = instance.Value
		};
	}
}
