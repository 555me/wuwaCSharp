using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVillageInfrTreeProcess : IVillageInfrBuildOption
{
	protected new Aki.TDConfigMgr.Action.Fb.IVillageInfrTreeProcess? FbInstance;

	protected new IVillageInfrTreeProcess_SetValue? PocoInterface;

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

	private IVillageInfrTreeProcess_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVillageInfrTreeProcess 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVillageInfrTreeProcess_SetValue());
	}

	public static IVillageInfrTreeProcess Create(Aki.TDConfigMgr.Action.Fb.IVillageInfrTreeProcess? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVillageInfrTreeProcess
		{
			FbInstance = instance
		};
	}

	public static IVillageInfrTreeProcess CreateFromSetValue(IVillageInfrTreeProcess_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVillageInfrTreeProcess
		{
			PocoInterface = value
		};
	}

	public new IVillageInfrTreeProcess_SetValue ToSetValue()
	{
		return new IVillageInfrTreeProcess_SetValue
		{
			Type = Type,
			Id = Id
		};
	}
}
