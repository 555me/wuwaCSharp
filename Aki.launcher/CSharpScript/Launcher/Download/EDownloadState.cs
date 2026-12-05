using CSharpScript.Core.Common;

namespace CSharpScript.Launcher.Download;

[EnumExtensions]
public enum EDownloadState
{
	None,
	HttpError,
	FileRenameError,
	ValidateError,
	OpenToWriteError,
	NotEnoughSpace,
	DownloadCanceled,
	Success,
	ChangeToCell
}
