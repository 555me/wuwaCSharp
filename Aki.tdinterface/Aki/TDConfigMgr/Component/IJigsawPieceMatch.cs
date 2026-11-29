using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IJigsawPieceMatch
{
	protected Aki.TDConfigMgr.Component.Fb.IJigsawPieceMatch? FbInstance;

	protected IJigsawPieceMatch_SetValue? PocoInterface;

	private IPieceIndex _IndexCache;

	private bool _IndexInited;

	public virtual int EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
		}
	}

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

	private IJigsawPieceMatch_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IJigsawPieceMatch 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IJigsawPieceMatch_SetValue());
	}

	public static IJigsawPieceMatch Create(Aki.TDConfigMgr.Component.Fb.IJigsawPieceMatch? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IJigsawPieceMatch
		{
			FbInstance = instance
		};
	}

	public static IJigsawPieceMatch CreateFromSetValue(IJigsawPieceMatch_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IJigsawPieceMatch
		{
			PocoInterface = value
		};
	}

	public IJigsawPieceMatch_SetValue ToSetValue()
	{
		return new IJigsawPieceMatch_SetValue
		{
			EntityId = EntityId,
			Index = Index
		};
	}
}
