using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IStateRepPerfEffects : IStateRepPerfBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IStateRepPerfEffects? FbInstance;

	protected new IStateRepPerfEffects_SetValue? PocoInterface;

	public override EStateRepPerfType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EStateRepPerfType.SkillId;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<int> GamePlayCues
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.GamePlayCues;
			}
			return PocoInterface?.GamePlayCues;
		}
		set
		{
			GetOrCreatePoco().GamePlayCues = value;
		}
	}

	private IStateRepPerfEffects_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IStateRepPerfEffects 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IStateRepPerfEffects_SetValue());
	}

	public static IStateRepPerfEffects Create(Aki.TDConfigMgr.Component.Fb.IStateRepPerfEffects? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IStateRepPerfEffects
		{
			FbInstance = instance
		};
	}

	public static IStateRepPerfEffects CreateFromSetValue(IStateRepPerfEffects_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IStateRepPerfEffects
		{
			PocoInterface = value
		};
	}

	public new IStateRepPerfEffects_SetValue ToSetValue()
	{
		return new IStateRepPerfEffects_SetValue
		{
			Type = Type,
			GamePlayCues = GamePlayCues
		};
	}
}
