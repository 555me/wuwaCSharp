using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMonsterCombatInteractionFrequencyPaint : IMonsterCombatInteractionConfig
{
	protected new Aki.TDConfigMgr.Component.Fb.IMonsterCombatInteractionFrequencyPaint? FbInstance;

	protected new IMonsterCombatInteractionFrequencyPaint_SetValue? PocoInterface;

	public override EMonsterCombatInteractionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMonsterCombatInteractionType.WaterBoxStagnation;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int FrequencyPaintTableId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FrequencyPaintTableId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.FrequencyPaintTableId;
		}
		set
		{
			GetOrCreatePoco().FrequencyPaintTableId = value;
		}
	}

	private IMonsterCombatInteractionFrequencyPaint_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMonsterCombatInteractionFrequencyPaint 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMonsterCombatInteractionFrequencyPaint_SetValue());
	}

	public static IMonsterCombatInteractionFrequencyPaint Create(Aki.TDConfigMgr.Component.Fb.IMonsterCombatInteractionFrequencyPaint? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMonsterCombatInteractionFrequencyPaint
		{
			FbInstance = instance
		};
	}

	public static IMonsterCombatInteractionFrequencyPaint CreateFromSetValue(IMonsterCombatInteractionFrequencyPaint_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMonsterCombatInteractionFrequencyPaint
		{
			PocoInterface = value
		};
	}

	public new IMonsterCombatInteractionFrequencyPaint_SetValue ToSetValue()
	{
		return new IMonsterCombatInteractionFrequencyPaint_SetValue
		{
			Type = Type,
			FrequencyPaintTableId = FrequencyPaintTableId
		};
	}
}
