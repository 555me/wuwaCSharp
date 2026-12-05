using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/PythonScriptPlugin.EPythonCommandExecutionMode")]
public enum EPythonCommandExecutionMode : byte
{
	ExecuteFile,
	ExecuteStatement,
	EvaluateStatement,
	EPythonCommandExecutionMode_MAX
}
