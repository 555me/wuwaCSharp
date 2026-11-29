namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWeaponDamageT
{
	public int DefaultValue { get; set; }

	public int GreatSword { get; set; }

	public int Dagger { get; set; }

	public int Pistol { get; set; }

	public int Pugilism { get; set; }

	public int Ring { get; set; }

	public byte NullMask { get; set; }

	public IWeaponDamageT()
	{
		DefaultValue = 0;
		GreatSword = 0;
		Dagger = 0;
		Pistol = 0;
		Pugilism = 0;
		Ring = 0;
		NullMask = 0;
	}
}
