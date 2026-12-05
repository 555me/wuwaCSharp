using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ITargetGearGroupSuccessContdion
{
	protected Aki.TDConfigMgr.Component.Fb.ITargetGearGroupSuccessContdion? FbInstance;

	protected ITargetGearGroupSuccessContdion_SetValue? PocoInterface;

	public virtual ETargetGearGroupSuccessCondition Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETargetGearGroupSuccessCondition.SameSpecificState;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ITargetGearGroupSuccessContdion_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITargetGearGroupSuccessContdion 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITargetGearGroupSuccessContdion_SetValue());
	}

	public static ITargetGearGroupSuccessContdion Create(Aki.TDConfigMgr.Component.Fb.ITargetGearGroupSuccessContdion? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITargetGearGroupSuccessContdion
		{
			FbInstance = instance
		};
	}

	public static ITargetGearGroupSuccessContdion CreateFromSetValue(ITargetGearGroupSuccessContdion_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITargetGearGroupSuccessContdion
		{
			PocoInterface = value
		};
	}

	public ITargetGearGroupSuccessContdion_SetValue ToSetValue()
	{
		return new ITargetGearGroupSuccessContdion_SetValue
		{
			Type = Type
		};
	}
}
