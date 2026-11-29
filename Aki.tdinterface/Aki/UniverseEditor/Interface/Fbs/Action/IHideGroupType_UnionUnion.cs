using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IHideGroupType_UnionUnion
{
	public IHideGroupType_Union Type { get; set; }

	public object Value { get; set; }

	public IHideGroupType_UnionUnion()
	{
		Type = IHideGroupType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IHideGroupTypeT AsIHideGroupType()
	{
		return As<IHideGroupTypeT>();
	}

	public static IHideGroupType_UnionUnion FromIHideGroupType(IHideGroupTypeT _ihidegrouptype)
	{
		return new IHideGroupType_UnionUnion
		{
			Type = IHideGroupType_Union.IHideGroupType,
			Value = _ihidegrouptype
		};
	}

	public IHideWorldMonsterAndMonsterTreasureGroupT AsIHideWorldMonsterAndMonsterTreasureGroup()
	{
		return As<IHideWorldMonsterAndMonsterTreasureGroupT>();
	}

	public static IHideGroupType_UnionUnion FromIHideWorldMonsterAndMonsterTreasureGroup(IHideWorldMonsterAndMonsterTreasureGroupT _ihideworldmonsterandmonstertreasuregroup)
	{
		return new IHideGroupType_UnionUnion
		{
			Type = IHideGroupType_Union.IHideWorldMonsterAndMonsterTreasureGroup,
			Value = _ihideworldmonsterandmonstertreasuregroup
		};
	}

	public IHideWorldEntityAndLevelPlayGroupT AsIHideWorldEntityAndLevelPlayGroup()
	{
		return As<IHideWorldEntityAndLevelPlayGroupT>();
	}

	public static IHideGroupType_UnionUnion FromIHideWorldEntityAndLevelPlayGroup(IHideWorldEntityAndLevelPlayGroupT _ihideworldentityandlevelplaygroup)
	{
		return new IHideGroupType_UnionUnion
		{
			Type = IHideGroupType_Union.IHideWorldEntityAndLevelPlayGroup,
			Value = _ihideworldentityandlevelplaygroup
		};
	}

	public IHideSpecifyEntityGroupT AsIHideSpecifyEntityGroup()
	{
		return As<IHideSpecifyEntityGroupT>();
	}

	public static IHideGroupType_UnionUnion FromIHideSpecifyEntityGroup(IHideSpecifyEntityGroupT _ihidespecifyentitygroup)
	{
		return new IHideGroupType_UnionUnion
		{
			Type = IHideGroupType_Union.IHideSpecifyEntityGroup,
			Value = _ihidespecifyentitygroup
		};
	}

	public IHideSpecifyLevelPlayGroupT AsIHideSpecifyLevelPlayGroup()
	{
		return As<IHideSpecifyLevelPlayGroupT>();
	}

	public static IHideGroupType_UnionUnion FromIHideSpecifyLevelPlayGroup(IHideSpecifyLevelPlayGroupT _ihidespecifylevelplaygroup)
	{
		return new IHideGroupType_UnionUnion
		{
			Type = IHideGroupType_Union.IHideSpecifyLevelPlayGroup,
			Value = _ihidespecifylevelplaygroup
		};
	}

	public IHideSpecifyDataLayersT AsIHideSpecifyDataLayers()
	{
		return As<IHideSpecifyDataLayersT>();
	}

	public static IHideGroupType_UnionUnion FromIHideSpecifyDataLayers(IHideSpecifyDataLayersT _ihidespecifydatalayers)
	{
		return new IHideGroupType_UnionUnion
		{
			Type = IHideGroupType_Union.IHideSpecifyDataLayers,
			Value = _ihidespecifydatalayers
		};
	}

	public static int Pack(FlatBufferBuilder builder, IHideGroupType_UnionUnion _o)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IHideGroupType_Union.IHideGroupType => IHideGroupType.Pack(builder, _o.AsIHideGroupType()).Value, 
			IHideGroupType_Union.IHideWorldMonsterAndMonsterTreasureGroup => IHideWorldMonsterAndMonsterTreasureGroup.Pack(builder, _o.AsIHideWorldMonsterAndMonsterTreasureGroup()).Value, 
			IHideGroupType_Union.IHideWorldEntityAndLevelPlayGroup => IHideWorldEntityAndLevelPlayGroup.Pack(builder, _o.AsIHideWorldEntityAndLevelPlayGroup()).Value, 
			IHideGroupType_Union.IHideSpecifyEntityGroup => IHideSpecifyEntityGroup.Pack(builder, _o.AsIHideSpecifyEntityGroup()).Value, 
			IHideGroupType_Union.IHideSpecifyLevelPlayGroup => IHideSpecifyLevelPlayGroup.Pack(builder, _o.AsIHideSpecifyLevelPlayGroup()).Value, 
			IHideGroupType_Union.IHideSpecifyDataLayers => IHideSpecifyDataLayers.Pack(builder, _o.AsIHideSpecifyDataLayers()).Value, 
			_ => 0, 
		};
	}
}
