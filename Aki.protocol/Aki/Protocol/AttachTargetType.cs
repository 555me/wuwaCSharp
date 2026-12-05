using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum AttachTargetType
{
	[OriginalName("AttachTargetNone")]
	AttachTargetNone,
	[OriginalName("AttachTargetEntity")]
	AttachTargetEntity,
	[OriginalName("AttachTargetActorPath")]
	AttachTargetActorPath
}
