using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITrackEffectType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITrackEffectType Instance;

	public virtual ETrackEffectType Type => (ETrackEffectType)Instance.Type;

	public static ITrackEffectType Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITrackEffectType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITrackEffectType
		{
			Instance = instance.Value
		};
	}
}
