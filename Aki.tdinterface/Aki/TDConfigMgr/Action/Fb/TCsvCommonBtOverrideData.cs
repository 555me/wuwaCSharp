using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class TCsvCommonBtOverrideData
{
	private Aki.UniverseEditor.Interface.Fbs.Action.TCsvCommonBtOverrideData Instance;

	private ICommonBtOverride? _DataCache;

	private bool _DataInited;

	public virtual int Id => Instance.Id;

	public virtual ICommonBtOverride Data
	{
		get
		{
			if (_DataInited)
			{
				return _DataCache;
			}
			_DataInited = true;
			_DataCache = ICommonBtOverride.Create(Instance.Data);
			return _DataCache;
		}
	}

	public static TCsvCommonBtOverrideData Create(Aki.UniverseEditor.Interface.Fbs.Action.TCsvCommonBtOverrideData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new TCsvCommonBtOverrideData
		{
			Instance = instance.Value
		};
	}
}
