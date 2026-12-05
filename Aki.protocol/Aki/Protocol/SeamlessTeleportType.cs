using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum SeamlessTeleportType
{
	[OriginalName("ClientTriggerAction")]
	ClientTriggerAction,
	[OriginalName("NoRenderPortalComponent")]
	NoRenderPortalComponent,
	[OriginalName("LongPressInteractAction")]
	LongPressInteractAction
}
