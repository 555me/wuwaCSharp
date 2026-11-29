using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IBlendFunction
{
	protected Aki.TDConfigMgr.Action.Fb.IBlendFunction? FbInstance;

	protected IBlendFunction_SetValue? PocoInterface;

	public virtual EViewTargetBlendFunction Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EViewTargetBlendFunction.Linear;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual float BlendExp
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BlendExp;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.BlendExp;
		}
		set
		{
			GetOrCreatePoco().BlendExp = value;
		}
	}

	public virtual string? CurveAsset
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CurveAsset;
			}
			return PocoInterface?.CurveAsset;
		}
		set
		{
			GetOrCreatePoco().CurveAsset = value;
		}
	}

	private IBlendFunction_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBlendFunction 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBlendFunction_SetValue());
	}

	public static IBlendFunction Create(Aki.TDConfigMgr.Action.Fb.IBlendFunction? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBlendFunction
		{
			FbInstance = instance
		};
	}

	public static IBlendFunction CreateFromSetValue(IBlendFunction_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBlendFunction
		{
			PocoInterface = value
		};
	}

	public IBlendFunction_SetValue ToSetValue()
	{
		return new IBlendFunction_SetValue
		{
			Type = Type,
			BlendExp = BlendExp,
			CurveAsset = CurveAsset
		};
	}
}
