using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class ILevelPlayInfoMappingBase_UnionUnion
{
	public ILevelPlayInfoMappingBase_Union Type { get; set; }

	public object Value { get; set; }

	public ILevelPlayInfoMappingBase_UnionUnion()
	{
		Type = ILevelPlayInfoMappingBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ILevelPlayInfoMappingBaseT AsILevelPlayInfoMappingBase()
	{
		return As<ILevelPlayInfoMappingBaseT>();
	}

	public static ILevelPlayInfoMappingBase_UnionUnion FromILevelPlayInfoMappingBase(ILevelPlayInfoMappingBaseT _ilevelplayinfomappingbase)
	{
		return new ILevelPlayInfoMappingBase_UnionUnion
		{
			Type = ILevelPlayInfoMappingBase_Union.ILevelPlayInfoMappingBase,
			Value = _ilevelplayinfomappingbase
		};
	}

	public ILevelPlayInfoMappingPunishReportT AsILevelPlayInfoMappingPunishReport()
	{
		return As<ILevelPlayInfoMappingPunishReportT>();
	}

	public static ILevelPlayInfoMappingBase_UnionUnion FromILevelPlayInfoMappingPunishReport(ILevelPlayInfoMappingPunishReportT _ilevelplayinfomappingpunishreport)
	{
		return new ILevelPlayInfoMappingBase_UnionUnion
		{
			Type = ILevelPlayInfoMappingBase_Union.ILevelPlayInfoMappingPunishReport,
			Value = _ilevelplayinfomappingpunishreport
		};
	}

	public ILevelPlayInfoMappingSoaringChallengeT AsILevelPlayInfoMappingSoaringChallenge()
	{
		return As<ILevelPlayInfoMappingSoaringChallengeT>();
	}

	public static ILevelPlayInfoMappingBase_UnionUnion FromILevelPlayInfoMappingSoaringChallenge(ILevelPlayInfoMappingSoaringChallengeT _ilevelplayinfomappingsoaringchallenge)
	{
		return new ILevelPlayInfoMappingBase_UnionUnion
		{
			Type = ILevelPlayInfoMappingBase_Union.ILevelPlayInfoMappingSoaringChallenge,
			Value = _ilevelplayinfomappingsoaringchallenge
		};
	}

	public ILevelPlayInfoMappingNightmareSpawnPointT AsILevelPlayInfoMappingNightmareSpawnPoint()
	{
		return As<ILevelPlayInfoMappingNightmareSpawnPointT>();
	}

	public static ILevelPlayInfoMappingBase_UnionUnion FromILevelPlayInfoMappingNightmareSpawnPoint(ILevelPlayInfoMappingNightmareSpawnPointT _ilevelplayinfomappingnightmarespawnpoint)
	{
		return new ILevelPlayInfoMappingBase_UnionUnion
		{
			Type = ILevelPlayInfoMappingBase_Union.ILevelPlayInfoMappingNightmareSpawnPoint,
			Value = _ilevelplayinfomappingnightmarespawnpoint
		};
	}

	public static int Pack(FlatBufferBuilder builder, ILevelPlayInfoMappingBase_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ILevelPlayInfoMappingBase_Union.ILevelPlayInfoMappingBase => ILevelPlayInfoMappingBase.Pack(builder, _o.AsILevelPlayInfoMappingBase()).Value, 
			ILevelPlayInfoMappingBase_Union.ILevelPlayInfoMappingPunishReport => ILevelPlayInfoMappingPunishReport.Pack(builder, _o.AsILevelPlayInfoMappingPunishReport()).Value, 
			ILevelPlayInfoMappingBase_Union.ILevelPlayInfoMappingSoaringChallenge => ILevelPlayInfoMappingSoaringChallenge.Pack(builder, _o.AsILevelPlayInfoMappingSoaringChallenge()).Value, 
			ILevelPlayInfoMappingBase_Union.ILevelPlayInfoMappingNightmareSpawnPoint => ILevelPlayInfoMappingNightmareSpawnPoint.Pack(builder, _o.AsILevelPlayInfoMappingNightmareSpawnPoint()).Value, 
			_ => 0, 
		};
	}
}
