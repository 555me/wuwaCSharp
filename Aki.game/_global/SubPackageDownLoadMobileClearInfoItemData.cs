public class SubPackageDownLoadMobileClearInfoItemData : ISubPackageDownLoadMobileClearInfoItemData
{
	public ESubPackageDownLoadPackageType Type { get; set; }

	public int? SceneId { get; set; } = 0;

	public bool? HaveVideoCanClear { get; set; }

	public string? VoiceLanguageCode { get; set; }
}
