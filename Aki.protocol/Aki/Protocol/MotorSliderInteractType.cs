using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum MotorSliderInteractType
{
	[OriginalName("MotorSliderInteractType_Enter")]
	Enter,
	[OriginalName("MotorSliderInteractType_NormalExit")]
	NormalExit
}
