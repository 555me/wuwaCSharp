using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITrackAreaText
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITrackAreaText Instance;

	public virtual bool Show => Instance.Show;

	public virtual string Tid => Instance.Tid;

	public virtual string? EdTid => null;

	public static ITrackAreaText Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITrackAreaText? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITrackAreaText
		{
			Instance = instance.Value
		};
	}
}
