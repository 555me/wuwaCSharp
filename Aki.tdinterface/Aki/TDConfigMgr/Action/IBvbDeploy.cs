using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IBvbDeploy : IBvbPlayerOperationType
{
	protected new Aki.TDConfigMgr.Action.Fb.IBvbDeploy? FbInstance;

	protected new IBvbDeploy_SetValue? PocoInterface;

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

	public virtual int? HandCardIndex
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HandCardIndex;
			}
			return PocoInterface?.HandCardIndex;
		}
		set
		{
			GetOrCreatePoco().HandCardIndex = value;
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

	private IBvbDeploy_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBvbDeploy 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBvbDeploy_SetValue());
	}

	public static IBvbDeploy Create(Aki.TDConfigMgr.Action.Fb.IBvbDeploy? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBvbDeploy
		{
			FbInstance = instance
		};
	}

	public static IBvbDeploy CreateFromSetValue(IBvbDeploy_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBvbDeploy
		{
			PocoInterface = value
		};
	}

	public new IBvbDeploy_SetValue ToSetValue()
	{
		return new IBvbDeploy_SetValue
		{
			Type = Type,
			HandCardIndex = HandCardIndex,
			BoardPosIndex = BoardPosIndex,
			BoardPosIndexList = BoardPosIndexList
		};
	}
}
