using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class THideRangeConfigUnion
{
	public THideRangeConfig Type { get; set; }

	public object Value { get; set; }

	public THideRangeConfigUnion()
	{
		Type = THideRangeConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IHideWorldEntityAndLevelPlayT AsIHideWorldEntityAndLevelPlay()
	{
		return As<IHideWorldEntityAndLevelPlayT>();
	}

	public static THideRangeConfigUnion FromIHideWorldEntityAndLevelPlay(IHideWorldEntityAndLevelPlayT _ihideworldentityandlevelplay)
	{
		return new THideRangeConfigUnion
		{
			Type = THideRangeConfig.IHideWorldEntityAndLevelPlay,
			Value = _ihideworldentityandlevelplay
		};
	}

	public IHideWorldMonsterAndMonsterTreasureT AsIHideWorldMonsterAndMonsterTreasure()
	{
		return As<IHideWorldMonsterAndMonsterTreasureT>();
	}

	public static THideRangeConfigUnion FromIHideWorldMonsterAndMonsterTreasure(IHideWorldMonsterAndMonsterTreasureT _ihideworldmonsterandmonstertreasure)
	{
		return new THideRangeConfigUnion
		{
			Type = THideRangeConfig.IHideWorldMonsterAndMonsterTreasure,
			Value = _ihideworldmonsterandmonstertreasure
		};
	}

	public IHideSpecifyEntityT AsIHideSpecifyEntity()
	{
		return As<IHideSpecifyEntityT>();
	}

	public static THideRangeConfigUnion FromIHideSpecifyEntity(IHideSpecifyEntityT _ihidespecifyentity)
	{
		return new THideRangeConfigUnion
		{
			Type = THideRangeConfig.IHideSpecifyEntity,
			Value = _ihidespecifyentity
		};
	}

	public static int Pack(FlatBufferBuilder builder, THideRangeConfigUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			THideRangeConfig.IHideWorldEntityAndLevelPlay => IHideWorldEntityAndLevelPlay.Pack(builder, _o.AsIHideWorldEntityAndLevelPlay()).Value, 
			THideRangeConfig.IHideWorldMonsterAndMonsterTreasure => IHideWorldMonsterAndMonsterTreasure.Pack(builder, _o.AsIHideWorldMonsterAndMonsterTreasure()).Value, 
			THideRangeConfig.IHideSpecifyEntity => IHideSpecifyEntity.Pack(builder, _o.AsIHideSpecifyEntity()).Value, 
			_ => 0, 
		};
	}
}
