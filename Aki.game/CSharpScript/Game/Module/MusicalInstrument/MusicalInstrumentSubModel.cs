using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.MusicalInstrument;

public abstract class MusicalInstrumentSubModel
{
	private MusicalInstrumentQteData? QteData;

	public bool IsInputRestricted;

	public new abstract EInstrumentType GetType();

	public abstract void OnRegister();

	public abstract void OnClear();

	public MusicalInstrumentQteData? GetQteData()
	{
		return QteData;
	}

	public void SetQteData(MusicalInstrumentQteData data)
	{
		QteData = data;
	}

	public void ClearQteData()
	{
		QteData = null;
	}
}
