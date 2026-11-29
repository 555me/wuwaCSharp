using System.Runtime.Serialization;
using CSharpScript.Core.Common;

namespace CSharpScript.Game.Module.PhoneMessage;

[EnumExtensions]
public enum EAttachmentType
{
	[EnumMember(Value = "Image")]
	Image,
	[EnumMember(Value = "Spine")]
	Spine,
	[EnumMember(Value = "Mp4")]
	Mp4
}
