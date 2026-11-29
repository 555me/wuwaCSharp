using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IDartboardZoneType_UnionUnion
{
	public IDartboardZoneType_Union Type { get; set; }

	public object Value { get; set; }

	public IDartboardZoneType_UnionUnion()
	{
		Type = IDartboardZoneType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDartboardZoneTypeT AsIDartboardZoneType()
	{
		return As<IDartboardZoneTypeT>();
	}

	public static IDartboardZoneType_UnionUnion FromIDartboardZoneType(IDartboardZoneTypeT _idartboardzonetype)
	{
		return new IDartboardZoneType_UnionUnion
		{
			Type = IDartboardZoneType_Union.IDartboardZoneType,
			Value = _idartboardzonetype
		};
	}

	public ICenterBullZoneT AsICenterBullZone()
	{
		return As<ICenterBullZoneT>();
	}

	public static IDartboardZoneType_UnionUnion FromICenterBullZone(ICenterBullZoneT _icenterbullzone)
	{
		return new IDartboardZoneType_UnionUnion
		{
			Type = IDartboardZoneType_Union.ICenterBullZone,
			Value = _icenterbullzone
		};
	}

	public IOuterBullZoneT AsIOuterBullZone()
	{
		return As<IOuterBullZoneT>();
	}

	public static IDartboardZoneType_UnionUnion FromIOuterBullZone(IOuterBullZoneT _iouterbullzone)
	{
		return new IDartboardZoneType_UnionUnion
		{
			Type = IDartboardZoneType_Union.IOuterBullZone,
			Value = _iouterbullzone
		};
	}

	public ISingleScoreZoneT AsISingleScoreZone()
	{
		return As<ISingleScoreZoneT>();
	}

	public static IDartboardZoneType_UnionUnion FromISingleScoreZone(ISingleScoreZoneT _isinglescorezone)
	{
		return new IDartboardZoneType_UnionUnion
		{
			Type = IDartboardZoneType_Union.ISingleScoreZone,
			Value = _isinglescorezone
		};
	}

	public IDoubleScoreZoneT AsIDoubleScoreZone()
	{
		return As<IDoubleScoreZoneT>();
	}

	public static IDartboardZoneType_UnionUnion FromIDoubleScoreZone(IDoubleScoreZoneT _idoublescorezone)
	{
		return new IDartboardZoneType_UnionUnion
		{
			Type = IDartboardZoneType_Union.IDoubleScoreZone,
			Value = _idoublescorezone
		};
	}

	public ITripleScoreZoneT AsITripleScoreZone()
	{
		return As<ITripleScoreZoneT>();
	}

	public static IDartboardZoneType_UnionUnion FromITripleScoreZone(ITripleScoreZoneT _itriplescorezone)
	{
		return new IDartboardZoneType_UnionUnion
		{
			Type = IDartboardZoneType_Union.ITripleScoreZone,
			Value = _itriplescorezone
		};
	}

	public static int Pack(FlatBufferBuilder builder, IDartboardZoneType_UnionUnion _o)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IDartboardZoneType_Union.IDartboardZoneType => IDartboardZoneType.Pack(builder, _o.AsIDartboardZoneType()).Value, 
			IDartboardZoneType_Union.ICenterBullZone => ICenterBullZone.Pack(builder, _o.AsICenterBullZone()).Value, 
			IDartboardZoneType_Union.IOuterBullZone => IOuterBullZone.Pack(builder, _o.AsIOuterBullZone()).Value, 
			IDartboardZoneType_Union.ISingleScoreZone => ISingleScoreZone.Pack(builder, _o.AsISingleScoreZone()).Value, 
			IDartboardZoneType_Union.IDoubleScoreZone => IDoubleScoreZone.Pack(builder, _o.AsIDoubleScoreZone()).Value, 
			IDartboardZoneType_Union.ITripleScoreZone => ITripleScoreZone.Pack(builder, _o.AsITripleScoreZone()).Value, 
			_ => 0, 
		};
	}
}
