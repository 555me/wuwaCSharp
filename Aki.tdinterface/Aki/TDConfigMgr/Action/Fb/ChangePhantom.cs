using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ChangePhantom : ActionParams
{
	private IChangePhantom Instance;

	public virtual int Id => Instance.Id;

	public static ChangePhantom Create(IChangePhantom? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ChangePhantom
		{
			Instance = instance.Value
		};
	}
}
