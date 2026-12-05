using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IOpenPanelQteQte : IOpenQteConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IOpenPanelQteQte Instance;

	public override EOpenQteType Type => (EOpenQteType)Instance.Type;

	public virtual int Id => Instance.Id;

	public static IOpenPanelQteQte Create(Aki.UniverseEditor.Interface.Fbs.Action.IOpenPanelQteQte? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IOpenPanelQteQte
		{
			Instance = instance.Value
		};
	}
}
