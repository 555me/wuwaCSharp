namespace CSharpScript.Launcher;

public enum EStartupTimingStep
{
	SdkLoginStart = 1,
	SdkLoginSuccess,
	HotPatchStart,
	HotPatchEnd,
	PatchMergeStart,
	PatchMergeEnd,
	ShaderCompileStart,
	ShaderCompileEnd,
	ServerSelectionViewShown,
	ConnectGameClicked,
	EnterGameServer,
	HotPatchSkippedEnterGame,
	EarlyShaderCompileStart,
	EarlyShaderCompileEnd
}
