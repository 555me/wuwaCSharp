using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IInstrumentConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IInstrumentConfig Instance;

	private IInstrumentKeyConfigs? _KeyConfigsCache;

	private bool _KeyConfigsInited;

	public virtual int Id => Instance.Id;

	public virtual EInstrumentType InstrumentType => (EInstrumentType)Instance.InstrumentType;

	public virtual IInstrumentKeyConfigs KeyConfigs
	{
		get
		{
			if (_KeyConfigsInited)
			{
				return _KeyConfigsCache;
			}
			_KeyConfigsInited = true;
			_KeyConfigsCache = IInstrumentKeyConfigs.Create(Instance.KeyConfigs);
			return _KeyConfigsCache;
		}
	}

	public static IInstrumentConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IInstrumentConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInstrumentConfig
		{
			Instance = instance.Value
		};
	}
}
