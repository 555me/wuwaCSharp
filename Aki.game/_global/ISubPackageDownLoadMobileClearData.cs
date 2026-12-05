using System.Collections.Generic;

public interface ISubPackageDownLoadMobileClearData
{
	int TitleId { get; set; }

	List<int>? SceneIdList { get; set; }

	bool? HaveVideoCanClear { get; set; }

	List<string>? VoiceLanguageCodeList { get; set; }
}
