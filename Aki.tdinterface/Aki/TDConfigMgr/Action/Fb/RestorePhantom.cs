using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class RestorePhantom : ActionParams
{
	private IRestorePhantom Instance;

	public static RestorePhantom Create(IRestorePhantom? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new RestorePhantom
		{
			Instance = instance.Value
		};
	}
}
