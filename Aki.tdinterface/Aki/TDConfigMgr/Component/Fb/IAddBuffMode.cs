using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IAddBuffMode
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IAddBuffMode Instance;

	public virtual EBuffProducerMode Type => (EBuffProducerMode)Instance.Type;

	public static IAddBuffMode Create(Aki.UniverseEditor.Interface.Fbs.Component.IAddBuffMode? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAddBuffMode
		{
			Instance = instance.Value
		};
	}
}
