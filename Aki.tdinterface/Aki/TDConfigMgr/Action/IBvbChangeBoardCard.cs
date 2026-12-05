using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IBvbChangeBoardCard : IBvbPlayerOperationType
{
	protected new Aki.TDConfigMgr.Action.Fb.IBvbChangeBoardCard? FbInstance;

	protected new IBvbChangeBoardCard_SetValue? PocoInterface;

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

	private IBvbChangeBoardCard_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBvbChangeBoardCard 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBvbChangeBoardCard_SetValue());
	}

	public static IBvbChangeBoardCard Create(Aki.TDConfigMgr.Action.Fb.IBvbChangeBoardCard? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBvbChangeBoardCard
		{
			FbInstance = instance
		};
	}

	public static IBvbChangeBoardCard CreateFromSetValue(IBvbChangeBoardCard_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBvbChangeBoardCard
		{
			PocoInterface = value
		};
	}

	public new IBvbChangeBoardCard_SetValue ToSetValue()
	{
		return new IBvbChangeBoardCard_SetValue
		{
			Type = Type,
			BoardPosIndex = BoardPosIndex,
			BoardPosIndexList = BoardPosIndexList
		};
	}
}
