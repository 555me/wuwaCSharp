using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMonsterNpcInteractionGazePerform : IMonsterNpcInteractionConfig
{
	protected new Aki.TDConfigMgr.Component.Fb.IMonsterNpcInteractionGazePerform? FbInstance;

	protected new IMonsterNpcInteractionGazePerform_SetValue? PocoInterface;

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

	private IMonsterNpcInteractionGazePerform_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMonsterNpcInteractionGazePerform 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMonsterNpcInteractionGazePerform_SetValue());
	}

	public static IMonsterNpcInteractionGazePerform Create(Aki.TDConfigMgr.Component.Fb.IMonsterNpcInteractionGazePerform? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMonsterNpcInteractionGazePerform
		{
			FbInstance = instance
		};
	}

	public static IMonsterNpcInteractionGazePerform CreateFromSetValue(IMonsterNpcInteractionGazePerform_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMonsterNpcInteractionGazePerform
		{
			PocoInterface = value
		};
	}

	public new IMonsterNpcInteractionGazePerform_SetValue ToSetValue()
	{
		return new IMonsterNpcInteractionGazePerform_SetValue
		{
			Type = Type
		};
	}
}
