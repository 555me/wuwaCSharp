using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IWordArtDefaultResourceType : IWordArtResourceType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IWordArtDefaultResourceType Instance;

	public override EWordArtResourceType Type => (EWordArtResourceType)Instance.Type;

	public virtual float? Scale
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Scale;
		}
	}

	public static IWordArtDefaultResourceType Create(Aki.UniverseEditor.Interface.Fbs.Quest.IWordArtDefaultResourceType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWordArtDefaultResourceType
		{
			Instance = instance.Value
		};
	}
}
