using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IInteractiveItemsFunction : EnableFunction
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IInteractiveItemsFunction Instance;

	public override EEnableFunctionType Type => (EEnableFunctionType)Instance.Type;

	public virtual bool Enable => Instance.Enable;

	public static IInteractiveItemsFunction Create(Aki.UniverseEditor.Interface.Fbs.Action.IInteractiveItemsFunction? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInteractiveItemsFunction
		{
			Instance = instance.Value
		};
	}
}
