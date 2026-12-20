using System;
using CSharpScript.Game.Module.Map.MapDefine;

public interface ITrackData
{
	ETrackSource TrackSource { get; set; }

	EMarkType? MarkType { get; set; }

	int Id { get; set; }

	[Obsolete("已迁移到 TrackMarkViewConfig_Common.IconPath，请通过 trackData.MarkViewConfig 访问")]
	string IconPath { get; set; }

	TTrackTarget? TrackTarget { get; set; }

	int? TrackInstanceId { get; set; }

	bool? TrackHudEnable { get; set; }

	[Obsolete("已迁移到 TrackMarkViewConfig.TrackAutoCancelDistance，请通过 trackData.MarkViewConfig 访问")]
	float? TrackAutoCancelDistance { get; set; }

	[Obsolete("已迁移到 TrackMarkViewConfig.IsSubTrack，请通过 trackData.MarkViewConfig 访问")]
	bool? IsSubTrack { get; set; }

	float? TrackHideDis { get; set; }

	int? ShowGroupId { get; set; }

	[Obsolete("已迁移到 TrackMarkViewConfig.TrackType，请通过 trackData.MarkViewConfig 访问")]
	ETrackType? TrackType { get; set; }

	[Obsolete("已迁移到 TrackMarkViewConfig.AutoHideTrack，请通过 trackData.MarkViewConfig 访问")]
	bool? AutoHideTrack { get; set; }

	TrackMarkViewConfig MarkViewConfig { get; set; }

	[Obsolete("已迁移到 TrackMarkViewConfig.Offset，请通过 trackData.MarkViewConfig 访问")]
	Vector? Offset { get; set; }

	[Obsolete("已迁移到 TrackMarkViewConfig.IsInTrackRange，请通过 trackData.MarkViewConfig 访问")]
	bool? IsInTrackRange { get; set; }

	int? AreaId { get; set; }

	int? MultiMapId { get; set; }
}
