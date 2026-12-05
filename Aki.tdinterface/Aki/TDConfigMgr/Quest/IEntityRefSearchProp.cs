using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IEntityRefSearchProp
{
	protected Aki.TDConfigMgr.Quest.Fb.IEntityRefSearchProp? FbInstance;

	protected IEntityRefSearchProp_SetValue? PocoInterface;

	public virtual string SearchText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SearchText;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.SearchText;
		}
		set
		{
			GetOrCreatePoco().SearchText = value;
		}
	}

	public virtual int? ResultCount
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ResultCount;
			}
			return PocoInterface?.ResultCount;
		}
		set
		{
			GetOrCreatePoco().ResultCount = value;
		}
	}

	public virtual int? ResultIndex
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ResultIndex;
			}
			return PocoInterface?.ResultIndex;
		}
		set
		{
			GetOrCreatePoco().ResultIndex = value;
		}
	}

	private IEntityRefSearchProp_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEntityRefSearchProp 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEntityRefSearchProp_SetValue());
	}

	public static IEntityRefSearchProp Create(Aki.TDConfigMgr.Quest.Fb.IEntityRefSearchProp? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEntityRefSearchProp
		{
			FbInstance = instance
		};
	}

	public static IEntityRefSearchProp CreateFromSetValue(IEntityRefSearchProp_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEntityRefSearchProp
		{
			PocoInterface = value
		};
	}

	public IEntityRefSearchProp_SetValue ToSetValue()
	{
		return new IEntityRefSearchProp_SetValue
		{
			SearchText = SearchText,
			ResultCount = ResultCount,
			ResultIndex = ResultIndex
		};
	}
}
