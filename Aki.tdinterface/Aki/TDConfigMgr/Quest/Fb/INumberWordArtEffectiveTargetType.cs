using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class INumberWordArtEffectiveTargetType : IWordArtEffectiveTargetType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.INumberWordArtEffectiveTargetType Instance;

	public override EWordArtEffectiveTargetType Type => (EWordArtEffectiveTargetType)Instance.Type;

	public virtual bool? ShowUiMotion
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.ShowUiMotion;
		}
	}

	public static INumberWordArtEffectiveTargetType Create(Aki.UniverseEditor.Interface.Fbs.Quest.INumberWordArtEffectiveTargetType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INumberWordArtEffectiveTargetType
		{
			Instance = instance.Value
		};
	}
}
