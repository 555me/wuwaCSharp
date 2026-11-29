using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum BlackboardParamType
{
	[OriginalName("BlackboardParamType_None")]
	None,
	[OriginalName("BlackboardParamType_Int")]
	Int,
	[OriginalName("BlackboardParamType_IntArray")]
	IntArray,
	[OriginalName("BlackboardParamType_Long")]
	Long,
	[OriginalName("BlackboardParamType_LongArray")]
	LongArray,
	[OriginalName("BlackboardParamType_Boolean")]
	Boolean,
	[OriginalName("BlackboardParamType_String")]
	String,
	[OriginalName("BlackboardParamType_StringArray")]
	StringArray,
	[OriginalName("BlackboardParamType_Float")]
	Float,
	[OriginalName("BlackboardParamType_FloatArray")]
	FloatArray,
	[OriginalName("BlackboardParamType_Vector")]
	Vector,
	[OriginalName("BlackboardParamType_VectorArray")]
	VectorArray,
	[OriginalName("BlackboardParamType_Rotator")]
	Rotator,
	[OriginalName("BlackboardParamType_RotatorArray")]
	RotatorArray,
	[OriginalName("BlackboardParamType_Entity")]
	Entity,
	[OriginalName("BlackboardParamType_EntityArray")]
	EntityArray
}
