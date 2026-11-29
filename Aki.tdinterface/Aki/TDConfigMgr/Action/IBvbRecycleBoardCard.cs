using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IBvbRecycleBoardCard : IBvbPlayerOperationType
{
	protected new Aki.TDConfigMgr.Action.Fb.IBvbRecycleBoardCard? FbInstance;

	protected new IBvbRecycleBoardCard_SetValue? PocoInterface;

	public override EBvbPlayerOperationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EBvbPlayerOperationType.BvbDeploy;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int? BoardPosIndex
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BoardPosIndex;
			}
			return PocoInterface?.BoardPosIndex;
		}
		set
		{
			GetOrCreatePoco().BoardPosIndex = value;
		}
	}

	public virtual List<int>? BoardPosIndexList
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BoardPosIndexList;
			}
			return PocoInterface?.BoardPosIndexList;
		}
		set
		{
			GetOrCreatePoco().BoardPosIndexList = value;
		}
	}

	private IBvbRecycleBoardCard_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBvbRecycleBoardCard 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBvbRecycleBoardCard_SetValue());
	}

	public static IBvbRecycleBoardCard Create(Aki.TDConfigMgr.Action.Fb.IBvbRecycleBoardCard? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBvbRecycleBoardCard
		{
			FbInstance = instance
		};
	}

	public static IBvbRecycleBoardCard CreateFromSetValue(IBvbRecycleBoardCard_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBvbRecycleBoardCard
		{
			PocoInterface = value
		};
	}

	public new IBvbRecycleBoardCard_SetValue ToSetValue()
	{
		return new IBvbRecycleBoardCard_SetValue
		{
			Type = Type,
			BoardPosIndex = BoardPosIndex,
			BoardPosIndexList = BoardPosIndexList
		};
	}
}
