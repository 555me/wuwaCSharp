public interface ISubPackageDownLoadMobileClearInfoItemData
{
	ESubPackageDownLoadPackageType Type { get; set; }

	int? SceneId { get; set; }

	bool? HaveVideoCanClear { get; set; }

	string? VoiceLanguageCode { get; set; }
}
