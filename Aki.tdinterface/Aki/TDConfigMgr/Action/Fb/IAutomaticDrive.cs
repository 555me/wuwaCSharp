using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IAutomaticDrive
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IAutomaticDrive Instance;

	public virtual float StandbyTime => Instance.StandbyTime;

	public static IAutomaticDrive Create(Aki.UniverseEditor.Interface.Fbs.Action.IAutomaticDrive? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAutomaticDrive
		{
			Instance = instance.Value
		};
	}
}
