using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroUtility.EXboxPermission")]
public enum EXboxPermission : byte
{
	CommunicateUsingText,
	CommunicateUsingVoice,
	ViewTargetProfile,
	ViewTargetGameHistory,
	ViewTargetVideoHistory,
	ViewTargetMusicHistory,
	ViewTargetExerciseInfo,
	ViewTargetPresence,
	ViewTargetVideoStatus,
	ViewTargetMusicStatus,
	ViewTargetExerciseStatus,
	ViewTargetMemberList,
	ViewTargetFriendList,
	ViewTargetPinnedLists,
	ViewTargetCaptureRecord,
	ViewTargetVideoRecord,
	EXboxPermission_MAX
}
