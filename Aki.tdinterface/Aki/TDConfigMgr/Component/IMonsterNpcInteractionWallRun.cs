using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMonsterNpcInteractionWallRun : IMonsterNpcInteractionConfig
{
	protected new Aki.TDConfigMgr.Component.Fb.IMonsterNpcInteractionWallRun? FbInstance;

	protected new IMonsterNpcInteractionWallRun_SetValue? PocoInterface;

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

	private IMonsterNpcInteractionWallRun_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMonsterNpcInteractionWallRun 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMonsterNpcInteractionWallRun_SetValue());
	}

	public static IMonsterNpcInteractionWallRun Create(Aki.TDConfigMgr.Component.Fb.IMonsterNpcInteractionWallRun? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMonsterNpcInteractionWallRun
		{
			FbInstance = instance
		};
	}

	public static IMonsterNpcInteractionWallRun CreateFromSetValue(IMonsterNpcInteractionWallRun_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMonsterNpcInteractionWallRun
		{
			PocoInterface = value
		};
	}

	public new IMonsterNpcInteractionWallRun_SetValue ToSetValue()
	{
		return new IMonsterNpcInteractionWallRun_SetValue
		{
			Type = Type
		};
	}
}
