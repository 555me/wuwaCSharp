using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TMonsterCombatInteractionConfigUnion
{
	public TMonsterCombatInteractionConfig Type { get; set; }

	public object Value { get; set; }

	public TMonsterCombatInteractionConfigUnion()
	{
		Type = TMonsterCombatInteractionConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IMonsterCombatInteractionFrequencyPaintT AsIMonsterCombatInteractionFrequencyPaint()
	{
		return As<IMonsterCombatInteractionFrequencyPaintT>();
	}

	public static TMonsterCombatInteractionConfigUnion FromIMonsterCombatInteractionFrequencyPaint(IMonsterCombatInteractionFrequencyPaintT _imonstercombatinteractionfrequencypaint)
	{
		return new TMonsterCombatInteractionConfigUnion
		{
			Type = TMonsterCombatInteractionConfig.IMonsterCombatInteractionFrequencyPaint,
			Value = _imonstercombatinteractionfrequencypaint
		};
	}

	public IMonsterCombatInteractionWaterBoxStagnationT AsIMonsterCombatInteractionWaterBoxStagnation()
	{
		return As<IMonsterCombatInteractionWaterBoxStagnationT>();
	}

	public static TMonsterCombatInteractionConfigUnion FromIMonsterCombatInteractionWaterBoxStagnation(IMonsterCombatInteractionWaterBoxStagnationT _imonstercombatinteractionwaterboxstagnation)
	{
		return new TMonsterCombatInteractionConfigUnion
		{
			Type = TMonsterCombatInteractionConfig.IMonsterCombatInteractionWaterBoxStagnation,
			Value = _imonstercombatinteractionwaterboxstagnation
		};
	}

	public static int Pack(FlatBufferBuilder builder, TMonsterCombatInteractionConfigUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TMonsterCombatInteractionConfig.IMonsterCombatInteractionFrequencyPaint => IMonsterCombatInteractionFrequencyPaint.Pack(builder, _o.AsIMonsterCombatInteractionFrequencyPaint()).Value, 
			TMonsterCombatInteractionConfig.IMonsterCombatInteractionWaterBoxStagnation => IMonsterCombatInteractionWaterBoxStagnation.Pack(builder, _o.AsIMonsterCombatInteractionWaterBoxStagnation()).Value, 
			_ => 0, 
		};
	}
}
