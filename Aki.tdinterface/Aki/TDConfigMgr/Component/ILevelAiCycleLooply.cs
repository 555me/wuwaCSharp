using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ILevelAiCycleLooply : ILevelAiCycleModeType
{
	protected new Aki.TDConfigMgr.Component.Fb.ILevelAiCycleLooply? FbInstance;

	protected new ILevelAiCycleLooply_SetValue? PocoInterface;

	public override ELevelAiCycleMode Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELevelAiCycleMode.Loop;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual bool IsCircle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsCircle;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsCircle;
		}
		set
		{
			GetOrCreatePoco().IsCircle = value;
		}
	}

	private ILevelAiCycleLooply_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILevelAiCycleLooply 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILevelAiCycleLooply_SetValue());
	}

	public static ILevelAiCycleLooply Create(Aki.TDConfigMgr.Component.Fb.ILevelAiCycleLooply? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILevelAiCycleLooply
		{
			FbInstance = instance
		};
	}

	public static ILevelAiCycleLooply CreateFromSetValue(ILevelAiCycleLooply_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILevelAiCycleLooply
		{
			PocoInterface = value
		};
	}

	public new ILevelAiCycleLooply_SetValue ToSetValue()
	{
		return new ILevelAiCycleLooply_SetValue
		{
			Type = Type,
			IsCircle = IsCircle
		};
	}
}
