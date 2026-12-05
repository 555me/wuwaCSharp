using System.Runtime.CompilerServices;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Season;

public class SeasonSwitchJob : ISeasonSwitchJob
{
	public required ESeason TargetSeason
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public required double TargetValue { get; set; }

	public required double Speed { get; set; }

	public required double RemainDistance { get; set; }

	public TSeasonSwitchCallback? OnComplete { get; set; }
}
