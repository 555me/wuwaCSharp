using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IRtSize
{
	protected Aki.TDConfigMgr.Component.Fb.IRtSize? FbInstance;

	protected IRtSize_SetValue? PocoInterface;

	public virtual int Length
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Length;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Length;
		}
		set
		{
			GetOrCreatePoco().Length = value;
		}
	}

	public virtual int Width
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Width;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Width;
		}
		set
		{
			GetOrCreatePoco().Width = value;
		}
	}

	private IRtSize_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRtSize 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRtSize_SetValue());
	}

	public static IRtSize Create(Aki.TDConfigMgr.Component.Fb.IRtSize? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRtSize
		{
			FbInstance = instance
		};
	}

	public static IRtSize CreateFromSetValue(IRtSize_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRtSize
		{
			PocoInterface = value
		};
	}

	public IRtSize_SetValue ToSetValue()
	{
		return new IRtSize_SetValue
		{
			Length = Length,
			Width = Width
		};
	}
}
