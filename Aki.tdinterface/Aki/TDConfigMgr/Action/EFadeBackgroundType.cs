using System.Text.Json.Serialization;
using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(EFadeBackgroundTypeJsonConverter))]
[EnumExtensions]
public enum EFadeBackgroundType
{
	Spine,
	BackgroundImage,
	UiPrefab
}
