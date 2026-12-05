using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum SceneStepStatus
{
	[OriginalName("Accepted")]
	Accepted,
	[OriginalName("Finished")]
	Finished,
	[OriginalName("Failed")]
	Failed
}
