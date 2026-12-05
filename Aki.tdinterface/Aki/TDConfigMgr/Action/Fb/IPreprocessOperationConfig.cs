using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPreprocessOperationConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPreprocessOperationConfig Instance;

	public virtual EPreprocessOperation Type => (EPreprocessOperation)Instance.Type;

	public static IPreprocessOperationConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IPreprocessOperationConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPreprocessOperationConfig
		{
			Instance = instance.Value
		};
	}
}
