namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISpringComponentT
{
	public bool Disabled { get; set; }

	public bool IsNormalSpring { get; set; }

	public bool IsHitNormalSpring { get; set; }

	public ISettingSpringDirT SettingDir { get; set; }

	public int SpringPow { get; set; }

	public byte NullMask { get; set; }

	public ISpringComponentT()
	{
		Disabled = false;
		IsNormalSpring = false;
		IsHitNormalSpring = false;
		SettingDir = null;
		SpringPow = 0;
		NullMask = 0;
	}
}
