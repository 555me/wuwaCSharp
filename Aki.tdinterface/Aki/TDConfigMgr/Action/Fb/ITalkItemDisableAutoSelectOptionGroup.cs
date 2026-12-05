using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkItemDisableAutoSelectOptionGroup
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkItemDisableAutoSelectOptionGroup Instance;

	public virtual string? TextKey => Instance.TextKey;

	public virtual int? IconId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IconId;
		}
	}

	public static ITalkItemDisableAutoSelectOptionGroup Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkItemDisableAutoSelectOptionGroup? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkItemDisableAutoSelectOptionGroup
		{
			Instance = instance.Value
		};
	}
}
