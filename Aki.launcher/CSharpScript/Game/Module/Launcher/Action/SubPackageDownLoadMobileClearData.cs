using System.Collections.Generic;
using CSharpScript.Launcher.Ui.HotFix;

namespace CSharpScript.Game.Module.Launcher.Action;

public class SubPackageDownLoadMobileClearData : ISubPackageDownLoadMobileClearData, IHotFixLayoutData
{
	public int? Index { get; set; }

	public int TitleId { get; set; }

	public List<int>? SceneIdList { get; set; }

	public bool? HaveVideoCanClear { get; set; }

	public List<string>? VoiceLanguageCodeList { get; set; }
}
