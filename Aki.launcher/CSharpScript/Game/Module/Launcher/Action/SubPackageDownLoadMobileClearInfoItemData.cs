using CSharpScript.Launcher.Ui.HotFix;

namespace CSharpScript.Game.Module.Launcher.Action;

public class SubPackageDownLoadMobileClearInfoItemData : ISubPackageDownLoadMobileClearInfoItemData, IHotFixLayoutData
{
	public int? Index { get; set; }

	public ESubPackageDownLoadPackageType Type { get; set; }

	public int? SceneId { get; set; }

	public bool? HaveVideoCanClear { get; set; }

	public string? VoiceLanguageCode { get; set; }
}
