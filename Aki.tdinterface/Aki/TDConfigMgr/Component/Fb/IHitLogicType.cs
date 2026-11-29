using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IHitLogicType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IHitLogicType Instance;

	public virtual EHitLogicType Type => (EHitLogicType)Instance.Type;

	public static IHitLogicType Create(Aki.UniverseEditor.Interface.Fbs.Component.IHitLogicType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHitLogicType
		{
			Instance = instance.Value
		};
	}
}
