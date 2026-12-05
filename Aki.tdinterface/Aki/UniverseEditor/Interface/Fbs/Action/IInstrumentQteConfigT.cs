using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IInstrumentQteConfigT
{
	public int Id { get; set; }

	public EInstrumentType InstrumentType { get; set; }

	public string Description { get; set; }

	public List<IInstrumentQteConfig_QteSequenceRowT> QteSequence { get; set; }

	public string PreludeAsset { get; set; }

	public IInstrumentQteConfigT()
	{
		Id = 0;
		InstrumentType = EInstrumentType.ChineseZither;
		Description = null;
		QteSequence = null;
		PreludeAsset = null;
	}
}
