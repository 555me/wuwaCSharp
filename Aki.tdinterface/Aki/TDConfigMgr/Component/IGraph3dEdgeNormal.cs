using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IGraph3dEdgeNormal : IGraph3dEdgeBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IGraph3dEdgeNormal? FbInstance;

	protected new IGraph3dEdgeNormal_SetValue? PocoInterface;

	public override int Id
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

	public override int From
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

	public override int To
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

	private IGraph3dEdgeNormal_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IGraph3dEdgeNormal 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IGraph3dEdgeNormal_SetValue());
	}

	public static IGraph3dEdgeNormal Create(Aki.TDConfigMgr.Component.Fb.IGraph3dEdgeNormal? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IGraph3dEdgeNormal
		{
			FbInstance = instance
		};
	}

	public static IGraph3dEdgeNormal CreateFromSetValue(IGraph3dEdgeNormal_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IGraph3dEdgeNormal
		{
			PocoInterface = value
		};
	}

	public new IGraph3dEdgeNormal_SetValue ToSetValue()
	{
		return new IGraph3dEdgeNormal_SetValue
		{
			Id = Id,
			From = From,
			To = To
		};
	}
}
