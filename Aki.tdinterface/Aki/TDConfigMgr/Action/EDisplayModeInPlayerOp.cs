using System.Text.Json.Serialization;
using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(EDisplayModeInPlayerOpJsonConverter))]
[EnumExtensions]
public enum EDisplayModeInPlayerOp
{
	ShowUi,
	HideUi
}
