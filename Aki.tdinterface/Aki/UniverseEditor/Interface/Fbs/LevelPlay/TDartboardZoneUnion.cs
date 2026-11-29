using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class TDartboardZoneUnion
{
	public TDartboardZone Type { get; set; }

	public object Value { get; set; }

	public TDartboardZoneUnion()
	{
		Type = TDartboardZone.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICenterBullZoneT AsICenterBullZone()
	{
		return As<ICenterBullZoneT>();
	}

	public static TDartboardZoneUnion FromICenterBullZone(ICenterBullZoneT _icenterbullzone)
	{
		return new TDartboardZoneUnion
		{
			Type = TDartboardZone.ICenterBullZone,
			Value = _icenterbullzone
		};
	}

	public IDoubleScoreZoneT AsIDoubleScoreZone()
	{
		return As<IDoubleScoreZoneT>();
	}

	public static TDartboardZoneUnion FromIDoubleScoreZone(IDoubleScoreZoneT _idoublescorezone)
	{
		return new TDartboardZoneUnion
		{
			Type = TDartboardZone.IDoubleScoreZone,
			Value = _idoublescorezone
		};
	}

	public IOuterBullZoneT AsIOuterBullZone()
	{
		return As<IOuterBullZoneT>();
	}

	public static TDartboardZoneUnion FromIOuterBullZone(IOuterBullZoneT _iouterbullzone)
	{
		return new TDartboardZoneUnion
		{
			Type = TDartboardZone.IOuterBullZone,
			Value = _iouterbullzone
		};
	}

	public ISingleScoreZoneT AsISingleScoreZone()
	{
		return As<ISingleScoreZoneT>();
	}

	public static TDartboardZoneUnion FromISingleScoreZone(ISingleScoreZoneT _isinglescorezone)
	{
		return new TDartboardZoneUnion
		{
			Type = TDartboardZone.ISingleScoreZone,
			Value = _isinglescorezone
		};
	}

	public ITripleScoreZoneT AsITripleScoreZone()
	{
		return As<ITripleScoreZoneT>();
	}

	public static TDartboardZoneUnion FromITripleScoreZone(ITripleScoreZoneT _itriplescorezone)
	{
		return new TDartboardZoneUnion
		{
			Type = TDartboardZone.ITripleScoreZone,
			Value = _itriplescorezone
		};
	}

	public static int Pack(FlatBufferBuilder builder, TDartboardZoneUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TDartboardZone.ICenterBullZone => ICenterBullZone.Pack(builder, _o.AsICenterBullZone()).Value, 
			TDartboardZone.IDoubleScoreZone => IDoubleScoreZone.Pack(builder, _o.AsIDoubleScoreZone()).Value, 
			TDartboardZone.IOuterBullZone => IOuterBullZone.Pack(builder, _o.AsIOuterBullZone()).Value, 
			TDartboardZone.ISingleScoreZone => ISingleScoreZone.Pack(builder, _o.AsISingleScoreZone()).Value, 
			TDartboardZone.ITripleScoreZone => ITripleScoreZone.Pack(builder, _o.AsITripleScoreZone()).Value, 
			_ => 0, 
		};
	}
}
