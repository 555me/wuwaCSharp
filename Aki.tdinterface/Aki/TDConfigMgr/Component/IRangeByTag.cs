using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IRangeByTag
{
	protected Aki.TDConfigMgr.Component.Fb.IRangeByTag? FbInstance;

	protected IRangeByTag_SetValue? PocoInterface;

	public virtual int Tag
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Tag;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Tag;
		}
		set
		{
			GetOrCreatePoco().Tag = value;
		}
	}

	public virtual float Range
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Range;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Range;
		}
		set
		{
			GetOrCreatePoco().Range = value;
		}
	}

	public virtual float? ExitRange
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ExitRange;
			}
			return PocoInterface?.ExitRange;
		}
		set
		{
			GetOrCreatePoco().ExitRange = value;
		}
	}

	private IRangeByTag_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRangeByTag 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRangeByTag_SetValue());
	}

	public static IRangeByTag Create(Aki.TDConfigMgr.Component.Fb.IRangeByTag? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRangeByTag
		{
			FbInstance = instance
		};
	}

	public static IRangeByTag CreateFromSetValue(IRangeByTag_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRangeByTag
		{
			PocoInterface = value
		};
	}

	public IRangeByTag_SetValue ToSetValue()
	{
		return new IRangeByTag_SetValue
		{
			Tag = Tag,
			Range = Range,
			ExitRange = ExitRange
		};
	}
}
