using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IHideRangeType_UnionUnion
{
	public IHideRangeType_Union Type { get; set; }

	public object Value { get; set; }

	public IHideRangeType_UnionUnion()
	{
		Type = IHideRangeType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IHideRangeTypeT AsIHideRangeType()
	{
		return As<IHideRangeTypeT>();
	}

	public static IHideRangeType_UnionUnion FromIHideRangeType(IHideRangeTypeT _ihiderangetype)
	{
		return new IHideRangeType_UnionUnion
		{
			Type = IHideRangeType_Union.IHideRangeType,
			Value = _ihiderangetype
		};
	}

	public IHideWorldMonsterAndMonsterTreasureT AsIHideWorldMonsterAndMonsterTreasure()
	{
		return As<IHideWorldMonsterAndMonsterTreasureT>();
	}

	public static IHideRangeType_UnionUnion FromIHideWorldMonsterAndMonsterTreasure(IHideWorldMonsterAndMonsterTreasureT _ihideworldmonsterandmonstertreasure)
	{
		return new IHideRangeType_UnionUnion
		{
			Type = IHideRangeType_Union.IHideWorldMonsterAndMonsterTreasure,
			Value = _ihideworldmonsterandmonstertreasure
		};
	}

	public IHideWorldEntityAndLevelPlayT AsIHideWorldEntityAndLevelPlay()
	{
		return As<IHideWorldEntityAndLevelPlayT>();
	}

	public static IHideRangeType_UnionUnion FromIHideWorldEntityAndLevelPlay(IHideWorldEntityAndLevelPlayT _ihideworldentityandlevelplay)
	{
		return new IHideRangeType_UnionUnion
		{
			Type = IHideRangeType_Union.IHideWorldEntityAndLevelPlay,
			Value = _ihideworldentityandlevelplay
		};
	}

	public IHideSpecifyEntityT AsIHideSpecifyEntity()
	{
		return As<IHideSpecifyEntityT>();
	}

	public static IHideRangeType_UnionUnion FromIHideSpecifyEntity(IHideSpecifyEntityT _ihidespecifyentity)
	{
		return new IHideRangeType_UnionUnion
		{
			Type = IHideRangeType_Union.IHideSpecifyEntity,
			Value = _ihidespecifyentity
		};
	}

	public static int Pack(FlatBufferBuilder builder, IHideRangeType_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IHideRangeType_Union.IHideRangeType => IHideRangeType.Pack(builder, _o.AsIHideRangeType()).Value, 
			IHideRangeType_Union.IHideWorldMonsterAndMonsterTreasure => IHideWorldMonsterAndMonsterTreasure.Pack(builder, _o.AsIHideWorldMonsterAndMonsterTreasure()).Value, 
			IHideRangeType_Union.IHideWorldEntityAndLevelPlay => IHideWorldEntityAndLevelPlay.Pack(builder, _o.AsIHideWorldEntityAndLevelPlay()).Value, 
			IHideRangeType_Union.IHideSpecifyEntity => IHideSpecifyEntity.Pack(builder, _o.AsIHideSpecifyEntity()).Value, 
			_ => 0, 
		};
	}
}
