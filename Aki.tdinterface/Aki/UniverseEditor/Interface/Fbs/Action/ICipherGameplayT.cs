namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICipherGameplayT
{
	public ESimpleGameplayType Type { get; set; }

	public string CipherId { get; set; }

	public ICipherGameplayT()
	{
		Type = ESimpleGameplayType.Cipher;
		CipherId = null;
	}
}
