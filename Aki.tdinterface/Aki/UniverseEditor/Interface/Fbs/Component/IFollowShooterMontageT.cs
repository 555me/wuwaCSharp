namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFollowShooterMontageT
{
	public EFollowShooterMontageType Name { get; set; }

	public string Path { get; set; }

	public IFollowShooterMontageT()
	{
		Name = EFollowShooterMontageType.Born;
		Path = null;
	}
}
