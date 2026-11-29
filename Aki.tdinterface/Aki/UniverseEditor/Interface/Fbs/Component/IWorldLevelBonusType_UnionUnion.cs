using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWorldLevelBonusType_UnionUnion
{
	public IWorldLevelBonusType_Union Type { get; set; }

	public object Value { get; set; }

	public IWorldLevelBonusType_UnionUnion()
	{
		Type = IWorldLevelBonusType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IWorldLevelBonusTypeT AsIWorldLevelBonusType()
	{
		return As<IWorldLevelBonusTypeT>();
	}

	public static IWorldLevelBonusType_UnionUnion FromIWorldLevelBonusType(IWorldLevelBonusTypeT _iworldlevelbonustype)
	{
		return new IWorldLevelBonusType_UnionUnion
		{
			Type = IWorldLevelBonusType_Union.IWorldLevelBonusType,
			Value = _iworldlevelbonustype
		};
	}

	public IAreaBounsT AsIAreaBouns()
	{
		return As<IAreaBounsT>();
	}

	public static IWorldLevelBonusType_UnionUnion FromIAreaBouns(IAreaBounsT _iareabouns)
	{
		return new IWorldLevelBonusType_UnionUnion
		{
			Type = IWorldLevelBonusType_Union.IAreaBouns,
			Value = _iareabouns
		};
	}

	public IWorldLevelTableT AsIWorldLevelTable()
	{
		return As<IWorldLevelTableT>();
	}

	public static IWorldLevelBonusType_UnionUnion FromIWorldLevelTable(IWorldLevelTableT _iworldleveltable)
	{
		return new IWorldLevelBonusType_UnionUnion
		{
			Type = IWorldLevelBonusType_Union.IWorldLevelTable,
			Value = _iworldleveltable
		};
	}

	public static int Pack(FlatBufferBuilder builder, IWorldLevelBonusType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IWorldLevelBonusType_Union.IWorldLevelBonusType => IWorldLevelBonusType.Pack(builder, _o.AsIWorldLevelBonusType()).Value, 
			IWorldLevelBonusType_Union.IAreaBouns => IAreaBouns.Pack(builder, _o.AsIAreaBouns()).Value, 
			IWorldLevelBonusType_Union.IWorldLevelTable => IWorldLevelTable.Pack(builder, _o.AsIWorldLevelTable()).Value, 
			_ => 0, 
		};
	}
}
