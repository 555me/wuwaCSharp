using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroHotPatch.EKuroDownloadState")]
public enum EKuroDownloadState : byte
{
	None,
	HttpError,
	FileRenameError,
	ValidateError,
	OpenToWriteError,
	NotEnoughSpace,
	DownloadCanceled,
	DownloadSuccess,
	ChangeToCell,
	EKuroDownloadState_MAX
}
