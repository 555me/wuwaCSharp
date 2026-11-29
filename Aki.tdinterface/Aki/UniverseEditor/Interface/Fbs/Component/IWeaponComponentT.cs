namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWeaponComponentT
{
	public bool Disabled { get; set; }

	public int WeaponId { get; set; }

	public byte NullMask { get; set; }

	public IWeaponComponentT()
	{
		Disabled = false;
		WeaponId = 0;
		NullMask = 0;
	}
}
