using System.Collections.Generic;

public class SubPackageDownLoadMobileClearData : ISubPackageDownLoadMobileClearData
{
	public int TitleId { get; set; }

	public List<int>? SceneIdList { get; set; } = new List<int>();

	public bool? HaveVideoCanClear { get; set; }

	public List<string>? VoiceLanguageCodeList { get; set; }
}
