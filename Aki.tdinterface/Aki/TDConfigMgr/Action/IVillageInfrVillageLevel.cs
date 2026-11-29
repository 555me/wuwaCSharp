using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVillageInfrVillageLevel : IVillageInfrBuildOption
{
	protected new Aki.TDConfigMgr.Action.Fb.IVillageInfrVillageLevel? FbInstance;

	protected new IVillageInfrVillageLevel_SetValue? PocoInterface;

	public override EVillageInfrBuildType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EVillageInfrBuildType.Village;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int Level
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Level;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Level;
		}
		set
		{
			GetOrCreatePoco().Level = value;
		}
	}

	private IVillageInfrVillageLevel_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVillageInfrVillageLevel 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVillageInfrVillageLevel_SetValue());
	}

	public static IVillageInfrVillageLevel Create(Aki.TDConfigMgr.Action.Fb.IVillageInfrVillageLevel? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVillageInfrVillageLevel
		{
			FbInstance = instance
		};
	}

	public static IVillageInfrVillageLevel CreateFromSetValue(IVillageInfrVillageLevel_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVillageInfrVillageLevel
		{
			PocoInterface = value
		};
	}

	public new IVillageInfrVillageLevel_SetValue ToSetValue()
	{
		return new IVillageInfrVillageLevel_SetValue
		{
			Type = Type,
			Level = Level
		};
	}
}
