namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IInstrumentConfigT
{
	public int Id { get; set; }

	public EInstrumentType InstrumentType { get; set; }

	public IInstrumentKeyConfigsT KeyConfigs { get; set; }

	public IInstrumentConfigT()
	{
		Id = 0;
		InstrumentType = EInstrumentType.ChineseZither;
		KeyConfigs = null;
	}
}
