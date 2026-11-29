using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class Record_Int_IFlowTextConfig
{
	private Aki.TDConfigMgr.Action.Fb.Record_Int_IFlowTextConfig FbInstance;

	private IFlowTextConfig _ValueCache;

	private bool _ValueInited;

	public virtual int Key => FbInstance.Key;

	public virtual IFlowTextConfig Value
	{
		get
		{
			if (_ValueInited)
			{
				return _ValueCache;
			}
			_ValueInited = true;
			if (FbInstance != null)
			{
				_ValueCache = IFlowTextConfig.Create(FbInstance.Value);
			}
			return _ValueCache;
		}
	}

	public static Record_Int_IFlowTextConfig Create(Aki.TDConfigMgr.Action.Fb.Record_Int_IFlowTextConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new Record_Int_IFlowTextConfig
		{
			FbInstance = instance
		};
	}
}
