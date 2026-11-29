using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Common;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITrackLevelPlayT
{
	public ETrackType Type { get; set; }

	public TGravityDirectionUnion GravityDirection { get; set; }

	public int LevelPlayId { get; set; }

	public IVectorInfoT OutOfRangeTrackPos { get; set; }

	public List<IConditionTrackPosT> ConditionTrackPosList { get; set; }

	public ELevelPlayTrackSwitchRule TrackSwitchRule { get; set; }

	public byte NullMask { get; set; }

	public ITrackLevelPlayT()
	{
		Type = ETrackType.Locations;
		GravityDirection = null;
		LevelPlayId = 0;
		OutOfRangeTrackPos = null;
		ConditionTrackPosList = null;
		TrackSwitchRule = ELevelPlayTrackSwitchRule.SwitchByLevelPlayTrack;
		NullMask = 0;
	}
}
