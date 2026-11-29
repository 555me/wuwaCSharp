using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IBeamLayoutConfigWall : IBeamLayoutConfig
{
	protected new Aki.TDConfigMgr.Component.Fb.IBeamLayoutConfigWall? FbInstance;

	protected new IBeamLayoutConfigWall_SetValue? PocoInterface;

	public override EBeamLayoutType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EBeamLayoutType.BeamWall;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int Count
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Count;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Count;
		}
		set
		{
			GetOrCreatePoco().Count = value;
		}
	}

	public virtual float Distance
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Distance;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Distance;
		}
		set
		{
			GetOrCreatePoco().Distance = value;
		}
	}

	private IBeamLayoutConfigWall_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBeamLayoutConfigWall 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBeamLayoutConfigWall_SetValue());
	}

	public static IBeamLayoutConfigWall Create(Aki.TDConfigMgr.Component.Fb.IBeamLayoutConfigWall? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBeamLayoutConfigWall
		{
			FbInstance = instance
		};
	}

	public static IBeamLayoutConfigWall CreateFromSetValue(IBeamLayoutConfigWall_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBeamLayoutConfigWall
		{
			PocoInterface = value
		};
	}

	public new IBeamLayoutConfigWall_SetValue ToSetValue()
	{
		return new IBeamLayoutConfigWall_SetValue
		{
			Type = Type,
			Count = Count,
			Distance = Distance
		};
	}
}
