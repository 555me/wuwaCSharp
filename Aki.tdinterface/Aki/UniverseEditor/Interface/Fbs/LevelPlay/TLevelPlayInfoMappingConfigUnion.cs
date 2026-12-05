using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class TLevelPlayInfoMappingConfigUnion
{
	public TLevelPlayInfoMappingConfig Type { get; set; }

	public object Value { get; set; }

	public TLevelPlayInfoMappingConfigUnion()
	{
		Type = TLevelPlayInfoMappingConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ILevelPlayInfoMappingNightmareSpawnPointT AsILevelPlayInfoMappingNightmareSpawnPoint()
	{
		return As<ILevelPlayInfoMappingNightmareSpawnPointT>();
	}

	public static TLevelPlayInfoMappingConfigUnion FromILevelPlayInfoMappingNightmareSpawnPoint(ILevelPlayInfoMappingNightmareSpawnPointT _ilevelplayinfomappingnightmarespawnpoint)
	{
		return new TLevelPlayInfoMappingConfigUnion
		{
			Type = TLevelPlayInfoMappingConfig.ILevelPlayInfoMappingNightmareSpawnPoint,
			Value = _ilevelplayinfomappingnightmarespawnpoint
		};
	}

	public ILevelPlayInfoMappingPunishReportT AsILevelPlayInfoMappingPunishReport()
	{
		return As<ILevelPlayInfoMappingPunishReportT>();
	}

	public static TLevelPlayInfoMappingConfigUnion FromILevelPlayInfoMappingPunishReport(ILevelPlayInfoMappingPunishReportT _ilevelplayinfomappingpunishreport)
	{
		return new TLevelPlayInfoMappingConfigUnion
		{
			Type = TLevelPlayInfoMappingConfig.ILevelPlayInfoMappingPunishReport,
			Value = _ilevelplayinfomappingpunishreport
		};
	}

	public ILevelPlayInfoMappingSoaringChallengeT AsILevelPlayInfoMappingSoaringChallenge()
	{
		return As<ILevelPlayInfoMappingSoaringChallengeT>();
	}

	public static TLevelPlayInfoMappingConfigUnion FromILevelPlayInfoMappingSoaringChallenge(ILevelPlayInfoMappingSoaringChallengeT _ilevelplayinfomappingsoaringchallenge)
	{
		return new TLevelPlayInfoMappingConfigUnion
		{
			Type = TLevelPlayInfoMappingConfig.ILevelPlayInfoMappingSoaringChallenge,
			Value = _ilevelplayinfomappingsoaringchallenge
		};
	}

	public static int Pack(FlatBufferBuilder builder, TLevelPlayInfoMappingConfigUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TLevelPlayInfoMappingConfig.ILevelPlayInfoMappingNightmareSpawnPoint => ILevelPlayInfoMappingNightmareSpawnPoint.Pack(builder, _o.AsILevelPlayInfoMappingNightmareSpawnPoint()).Value, 
			TLevelPlayInfoMappingConfig.ILevelPlayInfoMappingPunishReport => ILevelPlayInfoMappingPunishReport.Pack(builder, _o.AsILevelPlayInfoMappingPunishReport()).Value, 
			TLevelPlayInfoMappingConfig.ILevelPlayInfoMappingSoaringChallenge => ILevelPlayInfoMappingSoaringChallenge.Pack(builder, _o.AsILevelPlayInfoMappingSoaringChallenge()).Value, 
			_ => 0, 
		};
	}
}
