using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IFollowShooterMontage
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IFollowShooterMontage Instance;

	public virtual EFollowShooterMontageType Name => (EFollowShooterMontageType)Instance.Name;

	public virtual string Path => Instance.Path;

	public static IFollowShooterMontage Create(Aki.UniverseEditor.Interface.Fbs.Component.IFollowShooterMontage? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFollowShooterMontage
		{
			Instance = instance.Value
		};
	}
}
