using Aki.Config;

public class RoleFavorVoiceContentData : RoleFavorContentDataBase
{
	public EFavorVoiceType FavorVoiceParamType = EFavorVoiceType.FavorNatureVoice;

	public FavorWord ConfigData;

	public override int ConfigId => ConfigData.Id;

	public override int ConfigConGroupId => ConfigData.CondGroupId;

	public override string TitleTextId => ConfigData.Title;

	public override string ContentTextId => ConfigData.Content;

	public RoleFavorVoiceContentData(int roleId, EFavorVoiceType favorVoiceParamType, FavorWord configData)
		: base(roleId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		FavorVoiceParamType = favorVoiceParamType;
		ConfigData = configData;
	}

	protected override EFavorContentType GetFavorContentType()
	{
		return EFavorContentType.Voice;
	}
}
