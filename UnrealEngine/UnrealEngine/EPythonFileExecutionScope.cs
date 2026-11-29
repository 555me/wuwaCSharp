using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/PythonScriptPlugin.EPythonFileExecutionScope")]
public enum EPythonFileExecutionScope : byte
{
	Private,
	Public,
	EPythonFileExecutionScope_MAX
}
