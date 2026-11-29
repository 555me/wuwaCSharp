using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMonsterCombatInteractionConfig_UnionUnion
{
	public IMonsterCombatInteractionConfig_Union Type { get; set; }

	public object Value { get; set; }

	public IMonsterCombatInteractionConfig_UnionUnion()
	{
		Type = IMonsterCombatInteractionConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IMonsterCombatInteractionConfigT AsIMonsterCombatInteractionConfig()
	{
		return As<IMonsterCombatInteractionConfigT>();
	}

	public static IMonsterCombatInteractionConfig_UnionUnion FromIMonsterCombatInteractionConfig(IMonsterCombatInteractionConfigT _imonstercombatinteractionconfig)
	{
		return new IMonsterCombatInteractionConfig_UnionUnion
		{
			Type = IMonsterCombatInteractionConfig_Union.IMonsterCombatInteractionConfig,
			Value = _imonstercombatinteractionconfig
		};
	}

	public IMonsterCombatInteractionWaterBoxStagnationT AsIMonsterCombatInteractionWaterBoxStagnation()
	{
		return As<IMonsterCombatInteractionWaterBoxStagnationT>();
	}

	public static IMonsterCombatInteractionConfig_UnionUnion FromIMonsterCombatInteractionWaterBoxStagnation(IMonsterCombatInteractionWaterBoxStagnationT _imonstercombatinteractionwaterboxstagnation)
	{
		return new IMonsterCombatInteractionConfig_UnionUnion
		{
			Type = IMonsterCombatInteractionConfig_Union.IMonsterCombatInteractionWaterBoxStagnation,
			Value = _imonstercombatinteractionwaterboxstagnation
		};
	}

	public IMonsterCombatInteractionFrequencyPaintT AsIMonsterCombatInteractionFrequencyPaint()
	{
		return As<IMonsterCombatInteractionFrequencyPaintT>();
	}

	public static IMonsterCombatInteractionConfig_UnionUnion FromIMonsterCombatInteractionFrequencyPaint(IMonsterCombatInteractionFrequencyPaintT _imonstercombatinteractionfrequencypaint)
	{
		return new IMonsterCombatInteractionConfig_UnionUnion
		{
			Type = IMonsterCombatInteractionConfig_Union.IMonsterCombatInteractionFrequencyPaint,
			Value = _imonstercombatinteractionfrequencypaint
		};
	}

	public static int Pack(FlatBufferBuilder builder, IMonsterCombatInteractionConfig_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IMonsterCombatInteractionConfig_Union.IMonsterCombatInteractionConfig => IMonsterCombatInteractionConfig.Pack(builder, _o.AsIMonsterCombatInteractionConfig()).Value, 
			IMonsterCombatInteractionConfig_Union.IMonsterCombatInteractionWaterBoxStagnation => IMonsterCombatInteractionWaterBoxStagnation.Pack(builder, _o.AsIMonsterCombatInteractionWaterBoxStagnation()).Value, 
			IMonsterCombatInteractionConfig_Union.IMonsterCombatInteractionFrequencyPaint => IMonsterCombatInteractionFrequencyPaint.Pack(builder, _o.AsIMonsterCombatInteractionFrequencyPaint()).Value, 
			_ => 0, 
		};
	}
}
