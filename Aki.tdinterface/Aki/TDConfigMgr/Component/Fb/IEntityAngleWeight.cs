using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IEntityAngleWeight
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IEntityAngleWeight Instance;

	public virtual int Angle => Instance.Angle;

	public virtual int Weight => Instance.Weight;

	public static IEntityAngleWeight Create(Aki.UniverseEditor.Interface.Fbs.Component.IEntityAngleWeight? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEntityAngleWeight
		{
			Instance = instance.Value
		};
	}
}
