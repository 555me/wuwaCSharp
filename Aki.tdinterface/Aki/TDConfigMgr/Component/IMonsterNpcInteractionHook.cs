using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMonsterNpcInteractionHook : IMonsterNpcInteractionConfig
{
	protected new Aki.TDConfigMgr.Component.Fb.IMonsterNpcInteractionHook? FbInstance;

	protected new IMonsterNpcInteractionHook_SetValue? PocoInterface;

	public override EMonsterNpcInteractionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMonsterNpcInteractionType.WallRun;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IMonsterNpcInteractionHook_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMonsterNpcInteractionHook 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMonsterNpcInteractionHook_SetValue());
	}

	public static IMonsterNpcInteractionHook Create(Aki.TDConfigMgr.Component.Fb.IMonsterNpcInteractionHook? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMonsterNpcInteractionHook
		{
			FbInstance = instance
		};
	}

	public static IMonsterNpcInteractionHook CreateFromSetValue(IMonsterNpcInteractionHook_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMonsterNpcInteractionHook
		{
			PocoInterface = value
		};
	}

	public new IMonsterNpcInteractionHook_SetValue ToSetValue()
	{
		return new IMonsterNpcInteractionHook_SetValue
		{
			Type = Type
		};
	}
}
