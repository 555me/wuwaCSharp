using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISetJigsawFoundationType
{
	protected Aki.TDConfigMgr.Action.Fb.ISetJigsawFoundationType? FbInstance;

	protected ISetJigsawFoundationType_SetValue? PocoInterface;

	public virtual ESetJigsawFoundationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESetJigsawFoundationType.SetPieceState;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISetJigsawFoundationType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISetJigsawFoundationType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISetJigsawFoundationType_SetValue());
	}

	public static ISetJigsawFoundationType Create(Aki.TDConfigMgr.Action.Fb.ISetJigsawFoundationType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISetJigsawFoundationType
		{
			FbInstance = instance
		};
	}

	public static ISetJigsawFoundationType CreateFromSetValue(ISetJigsawFoundationType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISetJigsawFoundationType
		{
			PocoInterface = value
		};
	}

	public ISetJigsawFoundationType_SetValue ToSetValue()
	{
		return new ISetJigsawFoundationType_SetValue
		{
			Type = Type
		};
	}
}
