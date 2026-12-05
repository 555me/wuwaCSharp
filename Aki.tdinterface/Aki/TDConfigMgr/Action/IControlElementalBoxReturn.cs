using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IControlElementalBoxReturn : IControlElementalBoxTypeBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IControlElementalBoxReturn? FbInstance;

	protected new IControlElementalBoxReturn_SetValue? PocoInterface;

	public override EControlElementalBoxType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EControlElementalBoxType.Capture;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string? ReturnBeforeMoveSeq
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ReturnBeforeMoveSeq;
			}
			return PocoInterface?.ReturnBeforeMoveSeq;
		}
		set
		{
			GetOrCreatePoco().ReturnBeforeMoveSeq = value;
		}
	}

	private IControlElementalBoxReturn_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IControlElementalBoxReturn 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IControlElementalBoxReturn_SetValue());
	}

	public static IControlElementalBoxReturn Create(Aki.TDConfigMgr.Action.Fb.IControlElementalBoxReturn? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IControlElementalBoxReturn
		{
			FbInstance = instance
		};
	}

	public static IControlElementalBoxReturn CreateFromSetValue(IControlElementalBoxReturn_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IControlElementalBoxReturn
		{
			PocoInterface = value
		};
	}

	public new IControlElementalBoxReturn_SetValue ToSetValue()
	{
		return new IControlElementalBoxReturn_SetValue
		{
			Type = Type,
			ReturnBeforeMoveSeq = ReturnBeforeMoveSeq
		};
	}
}
