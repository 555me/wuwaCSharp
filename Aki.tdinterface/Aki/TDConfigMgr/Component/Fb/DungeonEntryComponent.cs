using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class DungeonEntryComponent : IComponentBase
{
	private IDungeonEntryComponent Instance;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public static DungeonEntryComponent Create(IDungeonEntryComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new DungeonEntryComponent
		{
			Instance = instance.Value
		};
	}
}
