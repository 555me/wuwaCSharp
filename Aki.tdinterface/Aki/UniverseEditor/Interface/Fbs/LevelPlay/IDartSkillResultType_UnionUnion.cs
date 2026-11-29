using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IDartSkillResultType_UnionUnion
{
	public IDartSkillResultType_Union Type { get; set; }

	public object Value { get; set; }

	public IDartSkillResultType_UnionUnion()
	{
		Type = IDartSkillResultType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDartSkillResultTypeT AsIDartSkillResultType()
	{
		return As<IDartSkillResultTypeT>();
	}

	public static IDartSkillResultType_UnionUnion FromIDartSkillResultType(IDartSkillResultTypeT _idartskillresulttype)
	{
		return new IDartSkillResultType_UnionUnion
		{
			Type = IDartSkillResultType_Union.IDartSkillResultType,
			Value = _idartskillresulttype
		};
	}

	public INoBustResultT AsINoBustResult()
	{
		return As<INoBustResultT>();
	}

	public static IDartSkillResultType_UnionUnion FromINoBustResult(INoBustResultT _inobustresult)
	{
		return new IDartSkillResultType_UnionUnion
		{
			Type = IDartSkillResultType_Union.INoBustResult,
			Value = _inobustresult
		};
	}

	public IHitZoneTimesResultT AsIHitZoneTimesResult()
	{
		return As<IHitZoneTimesResultT>();
	}

	public static IDartSkillResultType_UnionUnion FromIHitZoneTimesResult(IHitZoneTimesResultT _ihitzonetimesresult)
	{
		return new IDartSkillResultType_UnionUnion
		{
			Type = IDartSkillResultType_Union.IHitZoneTimesResult,
			Value = _ihitzonetimesresult
		};
	}

	public IHitRemainScoreZoneResultT AsIHitRemainScoreZoneResult()
	{
		return As<IHitRemainScoreZoneResultT>();
	}

	public static IDartSkillResultType_UnionUnion FromIHitRemainScoreZoneResult(IHitRemainScoreZoneResultT _ihitremainscorezoneresult)
	{
		return new IDartSkillResultType_UnionUnion
		{
			Type = IDartSkillResultType_Union.IHitRemainScoreZoneResult,
			Value = _ihitremainscorezoneresult
		};
	}

	public IHitNoScoreResultT AsIHitNoScoreResult()
	{
		return As<IHitNoScoreResultT>();
	}

	public static IDartSkillResultType_UnionUnion FromIHitNoScoreResult(IHitNoScoreResultT _ihitnoscoreresult)
	{
		return new IDartSkillResultType_UnionUnion
		{
			Type = IDartSkillResultType_Union.IHitNoScoreResult,
			Value = _ihitnoscoreresult
		};
	}

	public ITripleZoneHitResultT AsITripleZoneHitResult()
	{
		return As<ITripleZoneHitResultT>();
	}

	public static IDartSkillResultType_UnionUnion FromITripleZoneHitResult(ITripleZoneHitResultT _itriplezonehitresult)
	{
		return new IDartSkillResultType_UnionUnion
		{
			Type = IDartSkillResultType_Union.ITripleZoneHitResult,
			Value = _itriplezonehitresult
		};
	}

	public IHitPlayerLastZoneResultT AsIHitPlayerLastZoneResult()
	{
		return As<IHitPlayerLastZoneResultT>();
	}

	public static IDartSkillResultType_UnionUnion FromIHitPlayerLastZoneResult(IHitPlayerLastZoneResultT _ihitplayerlastzoneresult)
	{
		return new IDartSkillResultType_UnionUnion
		{
			Type = IDartSkillResultType_Union.IHitPlayerLastZoneResult,
			Value = _ihitplayerlastzoneresult
		};
	}

	public IBlockFinishRouteResultT AsIBlockFinishRouteResult()
	{
		return As<IBlockFinishRouteResultT>();
	}

	public static IDartSkillResultType_UnionUnion FromIBlockFinishRouteResult(IBlockFinishRouteResultT _iblockfinishrouteresult)
	{
		return new IDartSkillResultType_UnionUnion
		{
			Type = IDartSkillResultType_Union.IBlockFinishRouteResult,
			Value = _iblockfinishrouteresult
		};
	}

	public IHoldBreathResultT AsIHoldBreathResult()
	{
		return As<IHoldBreathResultT>();
	}

	public static IDartSkillResultType_UnionUnion FromIHoldBreathResult(IHoldBreathResultT _iholdbreathresult)
	{
		return new IDartSkillResultType_UnionUnion
		{
			Type = IDartSkillResultType_Union.IHoldBreathResult,
			Value = _iholdbreathresult
		};
	}

	public static int Pack(FlatBufferBuilder builder, IDartSkillResultType_UnionUnion _o)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IDartSkillResultType_Union.IDartSkillResultType => IDartSkillResultType.Pack(builder, _o.AsIDartSkillResultType()).Value, 
			IDartSkillResultType_Union.INoBustResult => INoBustResult.Pack(builder, _o.AsINoBustResult()).Value, 
			IDartSkillResultType_Union.IHitZoneTimesResult => IHitZoneTimesResult.Pack(builder, _o.AsIHitZoneTimesResult()).Value, 
			IDartSkillResultType_Union.IHitRemainScoreZoneResult => IHitRemainScoreZoneResult.Pack(builder, _o.AsIHitRemainScoreZoneResult()).Value, 
			IDartSkillResultType_Union.IHitNoScoreResult => IHitNoScoreResult.Pack(builder, _o.AsIHitNoScoreResult()).Value, 
			IDartSkillResultType_Union.ITripleZoneHitResult => ITripleZoneHitResult.Pack(builder, _o.AsITripleZoneHitResult()).Value, 
			IDartSkillResultType_Union.IHitPlayerLastZoneResult => IHitPlayerLastZoneResult.Pack(builder, _o.AsIHitPlayerLastZoneResult()).Value, 
			IDartSkillResultType_Union.IBlockFinishRouteResult => IBlockFinishRouteResult.Pack(builder, _o.AsIBlockFinishRouteResult()).Value, 
			IDartSkillResultType_Union.IHoldBreathResult => IHoldBreathResult.Pack(builder, _o.AsIHoldBreathResult()).Value, 
			_ => 0, 
		};
	}
}
