using System.Text.Json.Serialization;
using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(EFadeBackgroundFadeOutEffectTypeJsonConverter))]
[EnumExtensions]
public enum EFadeBackgroundFadeOutEffectType
{
	Black,
	ScreenEffect
}
