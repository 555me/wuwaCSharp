using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISpecialNpcPerformType
{
	protected Aki.TDConfigMgr.Component.Fb.ISpecialNpcPerformType? FbInstance;

	protected ISpecialNpcPerformType_SetValue? PocoInterface;

	public virtual ESpecialNpcType Type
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

	private ISpecialNpcPerformType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISpecialNpcPerformType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISpecialNpcPerformType_SetValue());
	}

	public static ISpecialNpcPerformType Create(Aki.TDConfigMgr.Component.Fb.ISpecialNpcPerformType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISpecialNpcPerformType
		{
			FbInstance = instance
		};
	}

	public static ISpecialNpcPerformType CreateFromSetValue(ISpecialNpcPerformType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISpecialNpcPerformType
		{
			PocoInterface = value
		};
	}

	public ISpecialNpcPerformType_SetValue ToSetValue()
	{
		return new ISpecialNpcPerformType_SetValue
		{
			Type = Type
		};
	}
}
