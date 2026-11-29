using CSharpScript.Launcher.Ui.HotFix;

namespace CSharpScript.Game.Module.Launcher.Action;

public interface ISubPackageDownLoadMobileClearInfoItemData : IHotFixLayoutData
{
	ESubPackageDownLoadPackageType Type { get; set; }

	int? SceneId { get; set; }

	bool? HaveVideoCanClear { get; set; }

	string? VoiceLanguageCode { get; set; }
}
