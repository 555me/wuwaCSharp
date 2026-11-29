using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IWordArtResourceType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IWordArtResourceType Instance;

	public virtual EWordArtResourceType Type => (EWordArtResourceType)Instance.Type;

	public static IWordArtResourceType Create(Aki.UniverseEditor.Interface.Fbs.Quest.IWordArtResourceType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWordArtResourceType
		{
			Instance = instance.Value
		};
	}
}
