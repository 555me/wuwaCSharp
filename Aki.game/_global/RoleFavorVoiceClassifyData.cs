using System.Collections.Generic;
using Aki.Config;

public class RoleFavorVoiceClassifyData : RoleFavorClassifyDataBase
{
	public EFavorVoiceType TypeParam = EFavorVoiceType.FavorNatureVoice;

	public RoleFavorVoiceClassifyData(string titleTableId, int roleId, EFavorVoiceType typeParam)
		: base(titleTableId, roleId)
	{
		TypeParam = typeParam;
	}

	protected override EFavorTabType GetFavorTabType()
	{
		return EFavorTabType.Voice;
	}

	protected override void InitContentDataList()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		ContentDataList.Clear();
		IReadOnlyList<FavorWord> favorWordConfig = RoleFavorConfig.Instance.GetFavorWordConfig(RoleId, (int)TypeParam);
		if (favorWordConfig != null)
		{
			int count = favorWordConfig.Count;
			for (int i = 0; i < count; i++)
			{
				FavorWord config = favorWordConfig[i];
				ContentDataList.Add(CreateVoiceContentData(config));
			}
		}
	}

	private RoleFavorVoiceContentData CreateVoiceContentData(FavorWord config)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return new RoleFavorVoiceContentData(RoleId, TypeParam, config);
	}
}
