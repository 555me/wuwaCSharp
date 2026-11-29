namespace CSharpScript.Game.Module.Kurotato;

public interface IKurotatoWeaponData
{
	int WeaponId { get; set; }

	int IncId { get; set; }

	int SellPrice { get; set; }

	int PreWaveDealtDamage { get; set; }
}
