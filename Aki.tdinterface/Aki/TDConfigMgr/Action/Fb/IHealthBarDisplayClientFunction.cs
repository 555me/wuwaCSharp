using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IHealthBarDisplayClientFunction : EnableClientFunction
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IHealthBarDisplayClientFunction Instance;

	public override EEnableClientFunctionType Type => (EEnableClientFunctionType)Instance.Type;

	public virtual int EntityId => Instance.EntityId;

	public virtual bool IsVisible => Instance.IsVisible;

	public static IHealthBarDisplayClientFunction Create(Aki.UniverseEditor.Interface.Fbs.Action.IHealthBarDisplayClientFunction? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHealthBarDisplayClientFunction
		{
			Instance = instance.Value
		};
	}
}
