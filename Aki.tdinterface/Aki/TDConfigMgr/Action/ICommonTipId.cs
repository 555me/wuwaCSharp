using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICommonTipId : ICommonTipType
{
	protected new Aki.TDConfigMgr.Action.Fb.ICommonTipId? FbInstance;

	protected new ICommonTipId_SetValue? PocoInterface;

	public override ECommonTipType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECommonTipType.ChallengeCondition;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int Id
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Id;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Id;
		}
		set
		{
			GetOrCreatePoco().Id = value;
		}
	}

	private ICommonTipId_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICommonTipId 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICommonTipId_SetValue());
	}

	public static ICommonTipId Create(Aki.TDConfigMgr.Action.Fb.ICommonTipId? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICommonTipId
		{
			FbInstance = instance
		};
	}

	public static ICommonTipId CreateFromSetValue(ICommonTipId_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICommonTipId
		{
			PocoInterface = value
		};
	}

	public new ICommonTipId_SetValue ToSetValue()
	{
		return new ICommonTipId_SetValue
		{
			Type = Type,
			Id = Id
		};
	}
}
