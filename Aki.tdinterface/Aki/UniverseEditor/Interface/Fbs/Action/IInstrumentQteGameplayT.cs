namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IInstrumentQteGameplayT
{
	public ESimpleGameplayType Type { get; set; }

	public EInstrumentType InstrumentType { get; set; }

	public int Id { get; set; }

	public IInstrumentQteGameplayT()
	{
		Type = ESimpleGameplayType.Cipher;
		InstrumentType = EInstrumentType.ChineseZither;
		Id = 0;
	}
}
