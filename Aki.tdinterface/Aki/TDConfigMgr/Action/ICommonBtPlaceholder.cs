using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICommonBtPlaceholder
{
	protected Aki.TDConfigMgr.Action.Fb.ICommonBtPlaceholder? FbInstance;

	protected ICommonBtPlaceholder_SetValue? PocoInterface;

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

	public virtual string Name
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Name;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Name;
		}
		set
		{
			GetOrCreatePoco().Name = value;
		}
	}

	public virtual ICommonBtOverrideTaskInfoBase Value
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Value;
			}
			return PocoInterface?.Value;
		}
		set
		{
			GetOrCreatePoco().Value = value;
		}
	}

	public virtual List<int> RefTaskIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RefTaskIds;
			}
			return PocoInterface?.RefTaskIds;
		}
		set
		{
			GetOrCreatePoco().RefTaskIds = value;
		}
	}

	private ICommonBtPlaceholder_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICommonBtPlaceholder 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICommonBtPlaceholder_SetValue());
	}

	public static ICommonBtPlaceholder Create(Aki.TDConfigMgr.Action.Fb.ICommonBtPlaceholder? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICommonBtPlaceholder
		{
			FbInstance = instance
		};
	}

	public static ICommonBtPlaceholder CreateFromSetValue(ICommonBtPlaceholder_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICommonBtPlaceholder
		{
			PocoInterface = value
		};
	}

	public ICommonBtPlaceholder_SetValue ToSetValue()
	{
		return new ICommonBtPlaceholder_SetValue
		{
			Id = Id,
			Name = Name,
			Value = Value,
			RefTaskIds = RefTaskIds
		};
	}
}
