using System.Collections.Generic;
using CSharpScript.Launcher.Ui.HotFix;

namespace CSharpScript.Game.Module.Launcher.Action;

public interface ISubPackageDownLoadMobileClearData : IHotFixLayoutData
{
	int TitleId { get; set; }

	List<int>? SceneIdList { get; set; }

	bool? HaveVideoCanClear { get; set; }

	List<string>? VoiceLanguageCodeList { get; set; }
}
