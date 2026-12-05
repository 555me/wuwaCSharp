using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class THideGroupConfigUnion
{
	public THideGroupConfig Type { get; set; }

	public object Value { get; set; }

	public THideGroupConfigUnion()
	{
		Type = THideGroupConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IHideSpecifyDataLayersT AsIHideSpecifyDataLayers()
	{
		return As<IHideSpecifyDataLayersT>();
	}

	public static THideGroupConfigUnion FromIHideSpecifyDataLayers(IHideSpecifyDataLayersT _ihidespecifydatalayers)
	{
		return new THideGroupConfigUnion
		{
			Type = THideGroupConfig.IHideSpecifyDataLayers,
			Value = _ihidespecifydatalayers
		};
	}

	public IHideSpecifyEntityGroupT AsIHideSpecifyEntityGroup()
	{
		return As<IHideSpecifyEntityGroupT>();
	}

	public static THideGroupConfigUnion FromIHideSpecifyEntityGroup(IHideSpecifyEntityGroupT _ihidespecifyentitygroup)
	{
		return new THideGroupConfigUnion
		{
			Type = THideGroupConfig.IHideSpecifyEntityGroup,
			Value = _ihidespecifyentitygroup
		};
	}

	public IHideSpecifyLevelPlayGroupT AsIHideSpecifyLevelPlayGroup()
	{
		return As<IHideSpecifyLevelPlayGroupT>();
	}

	public static THideGroupConfigUnion FromIHideSpecifyLevelPlayGroup(IHideSpecifyLevelPlayGroupT _ihidespecifylevelplaygroup)
	{
		return new THideGroupConfigUnion
		{
			Type = THideGroupConfig.IHideSpecifyLevelPlayGroup,
			Value = _ihidespecifylevelplaygroup
		};
	}

	public IHideWorldEntityAndLevelPlayGroupT AsIHideWorldEntityAndLevelPlayGroup()
	{
		return As<IHideWorldEntityAndLevelPlayGroupT>();
	}

	public static THideGroupConfigUnion FromIHideWorldEntityAndLevelPlayGroup(IHideWorldEntityAndLevelPlayGroupT _ihideworldentityandlevelplaygroup)
	{
		return new THideGroupConfigUnion
		{
			Type = THideGroupConfig.IHideWorldEntityAndLevelPlayGroup,
			Value = _ihideworldentityandlevelplaygroup
		};
	}

	public IHideWorldMonsterAndMonsterTreasureGroupT AsIHideWorldMonsterAndMonsterTreasureGroup()
	{
		return As<IHideWorldMonsterAndMonsterTreasureGroupT>();
	}

	public static THideGroupConfigUnion FromIHideWorldMonsterAndMonsterTreasureGroup(IHideWorldMonsterAndMonsterTreasureGroupT _ihideworldmonsterandmonstertreasuregroup)
	{
		return new THideGroupConfigUnion
		{
			Type = THideGroupConfig.IHideWorldMonsterAndMonsterTreasureGroup,
			Value = _ihideworldmonsterandmonstertreasuregroup
		};
	}

	public static int Pack(FlatBufferBuilder builder, THideGroupConfigUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			THideGroupConfig.IHideSpecifyDataLayers => IHideSpecifyDataLayers.Pack(builder, _o.AsIHideSpecifyDataLayers()).Value, 
			THideGroupConfig.IHideSpecifyEntityGroup => IHideSpecifyEntityGroup.Pack(builder, _o.AsIHideSpecifyEntityGroup()).Value, 
			THideGroupConfig.IHideSpecifyLevelPlayGroup => IHideSpecifyLevelPlayGroup.Pack(builder, _o.AsIHideSpecifyLevelPlayGroup()).Value, 
			THideGroupConfig.IHideWorldEntityAndLevelPlayGroup => IHideWorldEntityAndLevelPlayGroup.Pack(builder, _o.AsIHideWorldEntityAndLevelPlayGroup()).Value, 
			THideGroupConfig.IHideWorldMonsterAndMonsterTreasureGroup => IHideWorldMonsterAndMonsterTreasureGroup.Pack(builder, _o.AsIHideWorldMonsterAndMonsterTreasureGroup()).Value, 
			_ => 0, 
		};
	}
}
