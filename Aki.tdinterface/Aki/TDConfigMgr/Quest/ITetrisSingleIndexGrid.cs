using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITetrisSingleIndexGrid
{
	protected Aki.TDConfigMgr.Quest.Fb.ITetrisSingleIndexGrid? FbInstance;

	protected ITetrisSingleIndexGrid_SetValue? PocoInterface;

	private ITetrisSingleGrid _ValueCache;

	private bool _ValueInited;

	public virtual int Index
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Index;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Index;
		}
		set
		{
			GetOrCreatePoco().Index = value;
		}
	}

	public virtual ITetrisSingleGrid Value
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
				_ValueCache = ITetrisSingleGrid.Create(FbInstance.Value);
			}
			else
			{
				_ValueCache = PocoInterface?.Value;
			}
			return _ValueCache;
		}
		set
		{
			GetOrCreatePoco().Value = value;
			_ValueInited = false;
		}
	}

	private ITetrisSingleIndexGrid_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITetrisSingleIndexGrid 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITetrisSingleIndexGrid_SetValue());
	}

	public static ITetrisSingleIndexGrid Create(Aki.TDConfigMgr.Quest.Fb.ITetrisSingleIndexGrid? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITetrisSingleIndexGrid
		{
			FbInstance = instance
		};
	}

	public static ITetrisSingleIndexGrid CreateFromSetValue(ITetrisSingleIndexGrid_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITetrisSingleIndexGrid
		{
			PocoInterface = value
		};
	}

	public ITetrisSingleIndexGrid_SetValue ToSetValue()
	{
		return new ITetrisSingleIndexGrid_SetValue
		{
			Index = Index,
			Value = Value
		};
	}
}
