using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class IInstrumentQteConfig_SetValue
{
	public int Id;

	public EInstrumentType InstrumentType;

	public string Description;

	public List<List<int>> QteSequence;

	public string PreludeAsset;
}
