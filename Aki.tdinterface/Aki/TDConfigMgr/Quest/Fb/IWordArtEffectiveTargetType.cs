using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IWordArtEffectiveTargetType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IWordArtEffectiveTargetType Instance;

	public virtual EWordArtEffectiveTargetType Type => (EWordArtEffectiveTargetType)Instance.Type;

	public static IWordArtEffectiveTargetType Create(Aki.UniverseEditor.Interface.Fbs.Quest.IWordArtEffectiveTargetType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWordArtEffectiveTargetType
		{
			Instance = instance.Value
		};
	}
}
