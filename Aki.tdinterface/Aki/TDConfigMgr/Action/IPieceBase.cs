using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPieceBase
{
	protected Aki.TDConfigMgr.Action.Fb.IPieceBase? FbInstance;

	protected IPieceBase_SetValue? PocoInterface;

	private IPieceIndex _IndexCache;

	private bool _IndexInited;

	public virtual IPieceIndex Index
	{
		get
		{
			if (_IndexInited)
			{
				return _IndexCache;
			}
			_IndexInited = true;
			if (FbInstance != null)
			{
				_IndexCache = IPieceIndex.Create(FbInstance.Index);
			}
			else
			{
				_IndexCache = PocoInterface?.Index;
			}
			return _IndexCache;
		}
		set
		{
			GetOrCreatePoco().Index = value;
			_IndexInited = false;
		}
	}

	public virtual bool Active
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Active;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.Active;
		}
		set
		{
			GetOrCreatePoco().Active = value;
		}
	}

	private IPieceBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPieceBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPieceBase_SetValue());
	}

	public static IPieceBase Create(Aki.TDConfigMgr.Action.Fb.IPieceBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPieceBase
		{
			FbInstance = instance
		};
	}

	public static IPieceBase CreateFromSetValue(IPieceBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPieceBase
		{
			PocoInterface = value
		};
	}

	public IPieceBase_SetValue ToSetValue()
	{
		return new IPieceBase_SetValue
		{
			Index = Index,
			Active = Active
		};
	}
}
