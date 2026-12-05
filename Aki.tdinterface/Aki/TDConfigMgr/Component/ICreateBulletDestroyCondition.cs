using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICreateBulletDestroyCondition : ITeleControlDestroyCondition
{
	protected new Aki.TDConfigMgr.Component.Fb.ICreateBulletDestroyCondition? FbInstance;

	protected new ICreateBulletDestroyCondition_SetValue? PocoInterface;

	public override ETeleControlDestroyCondition Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETeleControlDestroyCondition.LetGo;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ICreateBulletDestroyCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICreateBulletDestroyCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICreateBulletDestroyCondition_SetValue());
	}

	public static ICreateBulletDestroyCondition Create(Aki.TDConfigMgr.Component.Fb.ICreateBulletDestroyCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICreateBulletDestroyCondition
		{
			FbInstance = instance
		};
	}

	public static ICreateBulletDestroyCondition CreateFromSetValue(ICreateBulletDestroyCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICreateBulletDestroyCondition
		{
			PocoInterface = value
		};
	}

	public new ICreateBulletDestroyCondition_SetValue ToSetValue()
	{
		return new ICreateBulletDestroyCondition_SetValue
		{
			Type = Type
		};
	}
}
