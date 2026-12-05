using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TWorldLevelBonusUnion
{
	public TWorldLevelBonus Type { get; set; }

	public object Value { get; set; }

	public TWorldLevelBonusUnion()
	{
		Type = TWorldLevelBonus.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAreaBounsT AsIAreaBouns()
	{
		return As<IAreaBounsT>();
	}

	public static TWorldLevelBonusUnion FromIAreaBouns(IAreaBounsT _iareabouns)
	{
		return new TWorldLevelBonusUnion
		{
			Type = TWorldLevelBonus.IAreaBouns,
			Value = _iareabouns
		};
	}

	public IWorldLevelTableT AsIWorldLevelTable()
	{
		return As<IWorldLevelTableT>();
	}

	public static TWorldLevelBonusUnion FromIWorldLevelTable(IWorldLevelTableT _iworldleveltable)
	{
		return new TWorldLevelBonusUnion
		{
			Type = TWorldLevelBonus.IWorldLevelTable,
			Value = _iworldleveltable
		};
	}

	public static int Pack(FlatBufferBuilder builder, TWorldLevelBonusUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TWorldLevelBonus.IAreaBouns => IAreaBouns.Pack(builder, _o.AsIAreaBouns()).Value, 
			TWorldLevelBonus.IWorldLevelTable => IWorldLevelTable.Pack(builder, _o.AsIWorldLevelTable()).Value, 
			_ => 0, 
		};
	}
}
