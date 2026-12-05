using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFoldable
{
	protected Aki.TDConfigMgr.Action.Fb.IFoldable? FbInstance;

	protected IFoldable_SetValue? PocoInterface;

	public virtual bool? _Folded
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance._Folded;
			}
			return PocoInterface?._folded;
		}
		set
		{
			GetOrCreatePoco()._folded = value;
		}
	}

	private IFoldable_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFoldable 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFoldable_SetValue());
	}

	public static IFoldable Create(Aki.TDConfigMgr.Action.Fb.IFoldable? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFoldable
		{
			FbInstance = instance
		};
	}

	public static IFoldable CreateFromSetValue(IFoldable_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFoldable
		{
			PocoInterface = value
		};
	}

	public IFoldable_SetValue ToSetValue()
	{
		return new IFoldable_SetValue
		{
			_folded = _Folded
		};
	}
}
