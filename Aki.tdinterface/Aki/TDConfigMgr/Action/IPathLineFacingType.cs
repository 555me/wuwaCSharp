using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPathLineFacingType
{
	protected Aki.TDConfigMgr.Action.Fb.IPathLineFacingType? FbInstance;

	protected IPathLineFacingType_SetValue? PocoInterface;

	public virtual EPathLineFacingType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPathLineFacingType.Current;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IPathLineFacingType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPathLineFacingType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPathLineFacingType_SetValue());
	}

	public static IPathLineFacingType Create(Aki.TDConfigMgr.Action.Fb.IPathLineFacingType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPathLineFacingType
		{
			FbInstance = instance
		};
	}

	public static IPathLineFacingType CreateFromSetValue(IPathLineFacingType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPathLineFacingType
		{
			PocoInterface = value
		};
	}

	public IPathLineFacingType_SetValue ToSetValue()
	{
		return new IPathLineFacingType_SetValue
		{
			Type = Type
		};
	}
}
