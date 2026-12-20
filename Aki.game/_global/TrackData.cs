using System;
using CSharpScript.Game.Module.Map.MapDefine;

public class TrackData : ITrackData
{
	public ETrackSource TrackSource { get; set; }

	public EMarkType? MarkType { get; set; }

	public int Id { get; set; }

	[Obsolete("已迁移到 TrackMarkViewConfig_Common.IconPath，请通过 trackData.MarkViewConfig 访问")]
	public string IconPath
	{
		get
		{
			return (MarkViewConfig as TrackMarkViewConfig_Common)?.IconPath ?? string.Empty;
		}
		set
		{
			if (MarkViewConfig is TrackMarkViewConfig_Common trackMarkViewConfig_Common)
			{
				trackMarkViewConfig_Common.IconPath = value;
			}
		}
	}

	public TTrackTarget? TrackTarget { get; set; }

	public int? TrackInstanceId { get; set; }

	public bool? TrackHudEnable { get; set; }

	[Obsolete("已迁移到 TrackMarkViewConfig.TrackAutoCancelDistance，请通过 trackData.MarkViewConfig 访问")]
	public float? TrackAutoCancelDistance
	{
		get
		{
			return MarkViewConfig.TrackAutoCancelDistance;
		}
		set
		{
			MarkViewConfig.TrackAutoCancelDistance = value;
		}
	}

	[Obsolete("已迁移到 TrackMarkViewConfig.IsSubTrack，请通过 trackData.MarkViewConfig 访问")]
	public bool? IsSubTrack
	{
		get
		{
			return MarkViewConfig.IsSubTrack;
		}
		set
		{
			MarkViewConfig.IsSubTrack = value;
		}
	}

	public float? TrackHideDis { get; set; }

	public int? ShowGroupId { get; set; }

	[Obsolete("已迁移到 TrackMarkViewConfig.TrackType，请通过 trackData.MarkViewConfig 访问")]
	public ETrackType? TrackType
	{
		get
		{
			return MarkViewConfig.TrackType;
		}
		set
		{
			MarkViewConfig.TrackType = value;
		}
	}

	[Obsolete("已迁移到 TrackMarkViewConfig.AutoHideTrack，请通过 trackData.MarkViewConfig 访问")]
	public bool? AutoHideTrack
	{
		get
		{
			return MarkViewConfig.AutoHideTrack;
		}
		set
		{
			MarkViewConfig.AutoHideTrack = value;
		}
	}

	public TrackMarkViewConfig MarkViewConfig { get; set; } = new TrackMarkViewConfig_Common();

	[Obsolete("已迁移到 TrackMarkViewConfig.Offset，请通过 trackData.MarkViewConfig 访问")]
	public Vector? Offset
	{
		get
		{
			return MarkViewConfig.Offset;
		}
		set
		{
			MarkViewConfig.Offset = value;
		}
	}

	[Obsolete("已迁移到 TrackMarkViewConfig.IsInTrackRange，请通过 trackData.MarkViewConfig 访问")]
	public bool? IsInTrackRange
	{
		get
		{
			return MarkViewConfig.IsInTrackRange;
		}
		set
		{
			MarkViewConfig.IsInTrackRange = value;
		}
	}

	public int? AreaId { get; set; }

	public int? MultiMapId { get; set; }
}
