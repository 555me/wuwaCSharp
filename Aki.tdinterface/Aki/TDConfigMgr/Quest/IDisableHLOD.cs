using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IDisableHLOD : IOperation
{
	protected new Aki.TDConfigMgr.Quest.Fb.IDisableHLOD? FbInstance;

	protected new IDisableHLOD_SetValue? PocoInterface;

	public override EOperation Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EOperation.DisableHLOD;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual bool IsDisable
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsDisable;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsDisable;
		}
		set
		{
			GetOrCreatePoco().IsDisable = value;
		}
	}

	private IDisableHLOD_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDisableHLOD 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDisableHLOD_SetValue());
	}

	public static IDisableHLOD Create(Aki.TDConfigMgr.Quest.Fb.IDisableHLOD? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDisableHLOD
		{
			FbInstance = instance
		};
	}

	public static IDisableHLOD CreateFromSetValue(IDisableHLOD_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDisableHLOD
		{
			PocoInterface = value
		};
	}

	public new IDisableHLOD_SetValue ToSetValue()
	{
		return new IDisableHLOD_SetValue
		{
			Type = Type,
			IsDisable = IsDisable
		};
	}
}
