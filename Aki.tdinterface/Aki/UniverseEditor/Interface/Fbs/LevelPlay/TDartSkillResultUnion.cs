using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class TDartSkillResultUnion
{
	public TDartSkillResult Type { get; set; }

	public object Value { get; set; }

	public TDartSkillResultUnion()
	{
		Type = TDartSkillResult.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBlockFinishRouteResultT AsIBlockFinishRouteResult()
	{
		return As<IBlockFinishRouteResultT>();
	}

	public static TDartSkillResultUnion FromIBlockFinishRouteResult(IBlockFinishRouteResultT _iblockfinishrouteresult)
	{
		return new TDartSkillResultUnion
		{
			Type = TDartSkillResult.IBlockFinishRouteResult,
			Value = _iblockfinishrouteresult
		};
	}

	public IHitNoScoreResultT AsIHitNoScoreResult()
	{
		return As<IHitNoScoreResultT>();
	}

	public static TDartSkillResultUnion FromIHitNoScoreResult(IHitNoScoreResultT _ihitnoscoreresult)
	{
		return new TDartSkillResultUnion
		{
			Type = TDartSkillResult.IHitNoScoreResult,
			Value = _ihitnoscoreresult
		};
	}

	public IHitPlayerLastZoneResultT AsIHitPlayerLastZoneResult()
	{
		return As<IHitPlayerLastZoneResultT>();
	}

	public static TDartSkillResultUnion FromIHitPlayerLastZoneResult(IHitPlayerLastZoneResultT _ihitplayerlastzoneresult)
	{
		return new TDartSkillResultUnion
		{
			Type = TDartSkillResult.IHitPlayerLastZoneResult,
			Value = _ihitplayerlastzoneresult
		};
	}

	public IHitRemainScoreZoneResultT AsIHitRemainScoreZoneResult()
	{
		return As<IHitRemainScoreZoneResultT>();
	}

	public static TDartSkillResultUnion FromIHitRemainScoreZoneResult(IHitRemainScoreZoneResultT _ihitremainscorezoneresult)
	{
		return new TDartSkillResultUnion
		{
			Type = TDartSkillResult.IHitRemainScoreZoneResult,
			Value = _ihitremainscorezoneresult
		};
	}

	public IHitZoneTimesResultT AsIHitZoneTimesResult()
	{
		return As<IHitZoneTimesResultT>();
	}

	public static TDartSkillResultUnion FromIHitZoneTimesResult(IHitZoneTimesResultT _ihitzonetimesresult)
	{
		return new TDartSkillResultUnion
		{
			Type = TDartSkillResult.IHitZoneTimesResult,
			Value = _ihitzonetimesresult
		};
	}

	public IHoldBreathResultT AsIHoldBreathResult()
	{
		return As<IHoldBreathResultT>();
	}

	public static TDartSkillResultUnion FromIHoldBreathResult(IHoldBreathResultT _iholdbreathresult)
	{
		return new TDartSkillResultUnion
		{
			Type = TDartSkillResult.IHoldBreathResult,
			Value = _iholdbreathresult
		};
	}

	public INoBustResultT AsINoBustResult()
	{
		return As<INoBustResultT>();
	}

	public static TDartSkillResultUnion FromINoBustResult(INoBustResultT _inobustresult)
	{
		return new TDartSkillResultUnion
		{
			Type = TDartSkillResult.INoBustResult,
			Value = _inobustresult
		};
	}

	public ITripleZoneHitResultT AsITripleZoneHitResult()
	{
		return As<ITripleZoneHitResultT>();
	}

	public static TDartSkillResultUnion FromITripleZoneHitResult(ITripleZoneHitResultT _itriplezonehitresult)
	{
		return new TDartSkillResultUnion
		{
			Type = TDartSkillResult.ITripleZoneHitResult,
			Value = _itriplezonehitresult
		};
	}

	public static int Pack(FlatBufferBuilder builder, TDartSkillResultUnion _o)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TDartSkillResult.IBlockFinishRouteResult => IBlockFinishRouteResult.Pack(builder, _o.AsIBlockFinishRouteResult()).Value, 
			TDartSkillResult.IHitNoScoreResult => IHitNoScoreResult.Pack(builder, _o.AsIHitNoScoreResult()).Value, 
			TDartSkillResult.IHitPlayerLastZoneResult => IHitPlayerLastZoneResult.Pack(builder, _o.AsIHitPlayerLastZoneResult()).Value, 
			TDartSkillResult.IHitRemainScoreZoneResult => IHitRemainScoreZoneResult.Pack(builder, _o.AsIHitRemainScoreZoneResult()).Value, 
			TDartSkillResult.IHitZoneTimesResult => IHitZoneTimesResult.Pack(builder, _o.AsIHitZoneTimesResult()).Value, 
			TDartSkillResult.IHoldBreathResult => IHoldBreathResult.Pack(builder, _o.AsIHoldBreathResult()).Value, 
			TDartSkillResult.INoBustResult => INoBustResult.Pack(builder, _o.AsINoBustResult()).Value, 
			TDartSkillResult.ITripleZoneHitResult => ITripleZoneHitResult.Pack(builder, _o.AsITripleZoneHitResult()).Value, 
			_ => 0, 
		};
	}
}
