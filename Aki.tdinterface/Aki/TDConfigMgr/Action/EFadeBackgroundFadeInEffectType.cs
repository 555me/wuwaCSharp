using System.Text.Json.Serialization;
using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(EFadeBackgroundFadeInEffectTypeJsonConverter))]
[EnumExtensions]
public enum EFadeBackgroundFadeInEffectType
{
	Black,
	ScreenEffect
}
