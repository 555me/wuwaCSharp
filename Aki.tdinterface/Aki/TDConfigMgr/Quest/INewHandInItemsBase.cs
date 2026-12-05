using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class INewHandInItemsBase
{
	protected Aki.TDConfigMgr.Quest.Fb.INewHandInItemsBase? FbInstance;

	protected INewHandInItemsBase_SetValue? PocoInterface;

	public virtual ENewHandInItemsType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ENewHandInItemsType.ProjectionMachine;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private INewHandInItemsBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INewHandInItemsBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INewHandInItemsBase_SetValue());
	}

	public static INewHandInItemsBase Create(Aki.TDConfigMgr.Quest.Fb.INewHandInItemsBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INewHandInItemsBase
		{
			FbInstance = instance
		};
	}

	public static INewHandInItemsBase CreateFromSetValue(INewHandInItemsBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INewHandInItemsBase
		{
			PocoInterface = value
		};
	}

	public INewHandInItemsBase_SetValue ToSetValue()
	{
		return new INewHandInItemsBase_SetValue
		{
			Type = Type
		};
	}
}
