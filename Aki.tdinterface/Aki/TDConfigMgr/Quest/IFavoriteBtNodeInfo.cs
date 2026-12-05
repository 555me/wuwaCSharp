using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IFavoriteBtNodeInfo
{
	protected Aki.TDConfigMgr.Quest.Fb.IFavoriteBtNodeInfo? FbInstance;

	protected IFavoriteBtNodeInfo_SetValue? PocoInterface;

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

	public virtual string Desc
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Desc;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Desc;
		}
		set
		{
			GetOrCreatePoco().Desc = value;
		}
	}

	private IFavoriteBtNodeInfo_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFavoriteBtNodeInfo 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFavoriteBtNodeInfo_SetValue());
	}

	public static IFavoriteBtNodeInfo Create(Aki.TDConfigMgr.Quest.Fb.IFavoriteBtNodeInfo? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFavoriteBtNodeInfo
		{
			FbInstance = instance
		};
	}

	public static IFavoriteBtNodeInfo CreateFromSetValue(IFavoriteBtNodeInfo_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFavoriteBtNodeInfo
		{
			PocoInterface = value
		};
	}

	public IFavoriteBtNodeInfo_SetValue ToSetValue()
	{
		return new IFavoriteBtNodeInfo_SetValue
		{
			Id = Id,
			Desc = Desc
		};
	}
}
