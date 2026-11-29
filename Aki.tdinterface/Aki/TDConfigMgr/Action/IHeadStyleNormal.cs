using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IHeadStyleNormal : IHeadStyle
{
	protected new Aki.TDConfigMgr.Action.Fb.IHeadStyleNormal? FbInstance;

	protected new IHeadStyleNormal_SetValue? PocoInterface;

	public override EHeadStyle Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EHeadStyle.Normal;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int WhoId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.WhoId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.WhoId;
		}
		set
		{
			GetOrCreatePoco().WhoId = value;
		}
	}

	private IHeadStyleNormal_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHeadStyleNormal 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHeadStyleNormal_SetValue());
	}

	public static IHeadStyleNormal Create(Aki.TDConfigMgr.Action.Fb.IHeadStyleNormal? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHeadStyleNormal
		{
			FbInstance = instance
		};
	}

	public static IHeadStyleNormal CreateFromSetValue(IHeadStyleNormal_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHeadStyleNormal
		{
			PocoInterface = value
		};
	}

	public new IHeadStyleNormal_SetValue ToSetValue()
	{
		return new IHeadStyleNormal_SetValue
		{
			Type = Type,
			WhoId = WhoId
		};
	}
}
