using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IGraph3dEdgeBase
{
	protected Aki.TDConfigMgr.Component.Fb.IGraph3dEdgeBase? FbInstance;

	protected IGraph3dEdgeBase_SetValue? PocoInterface;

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

	public virtual int From
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.From;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.From;
		}
		set
		{
			GetOrCreatePoco().From = value;
		}
	}

	public virtual int To
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.To;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.To;
		}
		set
		{
			GetOrCreatePoco().To = value;
		}
	}

	private IGraph3dEdgeBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IGraph3dEdgeBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IGraph3dEdgeBase_SetValue());
	}

	public static IGraph3dEdgeBase Create(Aki.TDConfigMgr.Component.Fb.IGraph3dEdgeBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IGraph3dEdgeBase
		{
			FbInstance = instance
		};
	}

	public static IGraph3dEdgeBase CreateFromSetValue(IGraph3dEdgeBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IGraph3dEdgeBase
		{
			PocoInterface = value
		};
	}

	public IGraph3dEdgeBase_SetValue ToSetValue()
	{
		return new IGraph3dEdgeBase_SetValue
		{
			Id = Id,
			From = From,
			To = To
		};
	}
}
