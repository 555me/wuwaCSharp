using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISetJigsawItemType
{
	protected Aki.TDConfigMgr.Action.Fb.ISetJigsawItemType? FbInstance;

	protected ISetJigsawItemType_SetValue? PocoInterface;

	public virtual ESetJigsawItemType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESetJigsawItemType.MoveJigsawItem;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISetJigsawItemType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISetJigsawItemType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISetJigsawItemType_SetValue());
	}

	public static ISetJigsawItemType Create(Aki.TDConfigMgr.Action.Fb.ISetJigsawItemType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISetJigsawItemType
		{
			FbInstance = instance
		};
	}

	public static ISetJigsawItemType CreateFromSetValue(ISetJigsawItemType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISetJigsawItemType
		{
			PocoInterface = value
		};
	}

	public ISetJigsawItemType_SetValue ToSetValue()
	{
		return new ISetJigsawItemType_SetValue
		{
			Type = Type
		};
	}
}
