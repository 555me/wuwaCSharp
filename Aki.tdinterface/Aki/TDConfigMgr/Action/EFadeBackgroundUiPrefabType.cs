using System.Text.Json.Serialization;
using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(EFadeBackgroundUiPrefabTypeJsonConverter))]
[EnumExtensions]
public enum EFadeBackgroundUiPrefabType
{
	BlackScreenWhiteText
}
