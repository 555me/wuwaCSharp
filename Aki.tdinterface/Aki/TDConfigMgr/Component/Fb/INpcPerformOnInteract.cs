using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class INpcPerformOnInteract
{
	private Aki.UniverseEditor.Interface.Fbs.Component.INpcPerformOnInteract Instance;

	public virtual string Montage => Instance.Montage;

	public virtual bool? NotInterruptMontageWhenFinishedInteract
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.NotInterruptMontageWhenFinishedInteract;
		}
	}

	public static INpcPerformOnInteract Create(Aki.UniverseEditor.Interface.Fbs.Component.INpcPerformOnInteract? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcPerformOnInteract
		{
			Instance = instance.Value
		};
	}
}
