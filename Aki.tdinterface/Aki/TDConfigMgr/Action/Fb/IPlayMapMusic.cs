using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPlayMapMusic : IAkEventMapType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPlayMapMusic Instance;

	public override EAkEventMap Type => (EAkEventMap)Instance.Type;

	public static IPlayMapMusic Create(Aki.UniverseEditor.Interface.Fbs.Action.IPlayMapMusic? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPlayMapMusic
		{
			Instance = instance.Value
		};
	}
}
