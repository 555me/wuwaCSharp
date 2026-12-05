using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IBaseRoleNpcPerform : ISpecialNpcPerformType
{
	protected new Aki.TDConfigMgr.Component.Fb.IBaseRoleNpcPerform? FbInstance;

	protected new IBaseRoleNpcPerform_SetValue? PocoInterface;

	public override ESpecialNpcType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESpecialNpcType.BaseRoleNpc;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IBaseRoleNpcPerform_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBaseRoleNpcPerform 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBaseRoleNpcPerform_SetValue());
	}

	public static IBaseRoleNpcPerform Create(Aki.TDConfigMgr.Component.Fb.IBaseRoleNpcPerform? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBaseRoleNpcPerform
		{
			FbInstance = instance
		};
	}

	public static IBaseRoleNpcPerform CreateFromSetValue(IBaseRoleNpcPerform_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBaseRoleNpcPerform
		{
			PocoInterface = value
		};
	}

	public new IBaseRoleNpcPerform_SetValue ToSetValue()
	{
		return new IBaseRoleNpcPerform_SetValue
		{
			Type = Type
		};
	}
}
