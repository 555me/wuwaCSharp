using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IBvbEvolution : IBvbPlayerOperationType
{
	protected new Aki.TDConfigMgr.Action.Fb.IBvbEvolution? FbInstance;

	protected new IBvbEvolution_SetValue? PocoInterface;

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

	private IBvbEvolution_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBvbEvolution 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBvbEvolution_SetValue());
	}

	public static IBvbEvolution Create(Aki.TDConfigMgr.Action.Fb.IBvbEvolution? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBvbEvolution
		{
			FbInstance = instance
		};
	}

	public static IBvbEvolution CreateFromSetValue(IBvbEvolution_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBvbEvolution
		{
			PocoInterface = value
		};
	}

	public new IBvbEvolution_SetValue ToSetValue()
	{
		return new IBvbEvolution_SetValue
		{
			Type = Type,
			HandCardIndex = HandCardIndex,
			BoardPosIndex = BoardPosIndex,
			BoardPosIndexList = BoardPosIndexList
		};
	}
}
