using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IInteractSectorRange
{
	protected Aki.TDConfigMgr.Component.Fb.IInteractSectorRange? FbInstance;

	protected IInteractSectorRange_SetValue? PocoInterface;

	public virtual float Begin
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Begin;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Begin;
		}
		set
		{
			GetOrCreatePoco().Begin = value;
		}
	}

	public virtual float End
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.End;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.End;
		}
		set
		{
			GetOrCreatePoco().End = value;
		}
	}

	private IInteractSectorRange_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInteractSectorRange 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInteractSectorRange_SetValue());
	}

	public static IInteractSectorRange Create(Aki.TDConfigMgr.Component.Fb.IInteractSectorRange? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInteractSectorRange
		{
			FbInstance = instance
		};
	}

	public static IInteractSectorRange CreateFromSetValue(IInteractSectorRange_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInteractSectorRange
		{
			PocoInterface = value
		};
	}

	public IInteractSectorRange_SetValue ToSetValue()
	{
		return new IInteractSectorRange_SetValue
		{
			Begin = Begin,
			End = End
		};
	}
}
