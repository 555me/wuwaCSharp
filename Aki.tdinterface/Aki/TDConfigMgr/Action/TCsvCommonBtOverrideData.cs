using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class TCsvCommonBtOverrideData
{
	private Aki.TDConfigMgr.Action.Fb.TCsvCommonBtOverrideData FbInstance;

	private ICommonBtOverride _DataCache;

	private bool _DataInited;

	public virtual int Id => FbInstance.Id;

	public virtual ICommonBtOverride Data
	{
		get
		{
			if (_DataInited)
			{
				return _DataCache;
			}
			_DataInited = true;
			if (FbInstance != null)
			{
				_DataCache = ICommonBtOverride.Create(FbInstance.Data);
			}
			return _DataCache;
		}
	}

	public static TCsvCommonBtOverrideData Create(Aki.TDConfigMgr.Action.Fb.TCsvCommonBtOverrideData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new TCsvCommonBtOverrideData
		{
			FbInstance = instance
		};
	}
}
