using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class Record_Int_IFlowTextConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.Record_Int_IFlowTextConfig Instance;

	private IFlowTextConfig? _ValueCache;

	private bool _ValueInited;

	public virtual int Key => Instance.Key;

	public virtual IFlowTextConfig Value
	{
		get
		{
			if (_ValueInited)
			{
				return _ValueCache;
			}
			_ValueInited = true;
			_ValueCache = IFlowTextConfig.Create(Instance.Value);
			return _ValueCache;
		}
	}

	public static Record_Int_IFlowTextConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.Record_Int_IFlowTextConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new Record_Int_IFlowTextConfig
		{
			Instance = instance.Value
		};
	}
}
