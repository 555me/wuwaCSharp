using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITetrisSingleGrid
{
	protected Aki.TDConfigMgr.Quest.Fb.ITetrisSingleGrid? FbInstance;

	protected ITetrisSingleGrid_SetValue? PocoInterface;

	private ITetrisSingleBlock _BlockCache;

	private bool _BlockInited;

	public virtual ITetrisSingleBlock? Block
	{
		get
		{
			if (_BlockInited)
			{
				return _BlockCache;
			}
			_BlockInited = true;
			if (FbInstance != null)
			{
				_BlockCache = ITetrisSingleBlock.Create(FbInstance.Block);
			}
			else
			{
				_BlockCache = PocoInterface?.Block;
			}
			return _BlockCache;
		}
		set
		{
			GetOrCreatePoco().Block = value;
			_BlockInited = false;
		}
	}

	private ITetrisSingleGrid_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITetrisSingleGrid 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITetrisSingleGrid_SetValue());
	}

	public static ITetrisSingleGrid Create(Aki.TDConfigMgr.Quest.Fb.ITetrisSingleGrid? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITetrisSingleGrid
		{
			FbInstance = instance
		};
	}

	public static ITetrisSingleGrid CreateFromSetValue(ITetrisSingleGrid_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITetrisSingleGrid
		{
			PocoInterface = value
		};
	}

	public ITetrisSingleGrid_SetValue ToSetValue()
	{
		return new ITetrisSingleGrid_SetValue
		{
			Block = Block
		};
	}
}
