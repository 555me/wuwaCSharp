using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IBubbleData : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.IBubbleData? FbInstance;

	protected IBubbleData_SetValue? PocoInterface;

	private IBubbleIndex _FlowIndexCache;

	private bool _FlowIndexInited;

	public virtual IBubbleIndex FlowIndex
	{
		get
		{
			if (_FlowIndexInited)
			{
				return _FlowIndexCache;
			}
			_FlowIndexInited = true;
			if (FbInstance != null)
			{
				_FlowIndexCache = IBubbleIndex.Create(FbInstance.FlowIndex);
			}
			else
			{
				_FlowIndexCache = PocoInterface?.FlowIndex;
			}
			return _FlowIndexCache;
		}
		set
		{
			GetOrCreatePoco().FlowIndex = value;
			_FlowIndexInited = false;
		}
	}

	public virtual int WaitTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.WaitTime;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.WaitTime;
		}
		set
		{
			GetOrCreatePoco().WaitTime = value;
		}
	}

	private IBubbleData_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBubbleData 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBubbleData_SetValue());
	}

	public static IBubbleData Create(Aki.TDConfigMgr.Action.Fb.IBubbleData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBubbleData
		{
			FbInstance = instance
		};
	}

	public static IBubbleData CreateFromSetValue(IBubbleData_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBubbleData
		{
			PocoInterface = value
		};
	}

	public IBubbleData_SetValue ToSetValue()
	{
		return new IBubbleData_SetValue
		{
			FlowIndex = FlowIndex,
			WaitTime = WaitTime
		};
	}
}
