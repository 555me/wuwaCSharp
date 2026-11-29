using CSharpScript.Core.Common;

namespace CSharpScript.Game.Module.Skin;

[EnumExtensions]
public enum ESkinSpinePreviewParam
{
	[EnumStringMember("SkinSpinePreviewReboundTime")]
	ReboundTime,
	[EnumStringMember("SkinSpinePreviewElasticDistance")]
	ElasticDistance,
	[EnumStringMember("SkinSpinePreviewDragRatio")]
	DragRatio,
	[EnumStringMember("SkinSpinePreviewGamepadDragSpeed")]
	GamepadDragSpeed
}
