using System;

public static class ClassifyDataFactory
{
	public static RoleFavorActionClassifyData CreateClassifyData(string titleTableId, EFavorTabType favorTabType, int roleId, EFavorActionType typeParam)
	{
		if (favorTabType == EFavorTabType.Action)
		{
			return new RoleFavorActionClassifyData(titleTableId, roleId, typeParam);
		}
		throw new Exception("不支持的好感度类型");
	}

	public static RoleFavorExperienceClassifyData CreateClassifyData(string titleTableId, EFavorTabType favorTabType, int roleId, EFavorExperienceType typeParam)
	{
		if (favorTabType == EFavorTabType.Experience)
		{
			return new RoleFavorExperienceClassifyData(titleTableId, roleId, typeParam);
		}
		throw new Exception("不支持的好感度类型");
	}

	public static RoleFavorPreciousItemClassifyData CreateClassifyData(string titleTableId, EFavorTabType favorTabType, int roleId)
	{
		if (favorTabType == EFavorTabType.PreciousItem)
		{
			return new RoleFavorPreciousItemClassifyData(titleTableId, roleId);
		}
		throw new Exception("不支持的好感度类型");
	}

	public static RoleFavorVoiceClassifyData CreateClassifyData(string titleTableId, EFavorTabType favorTabType, int roleId, EFavorVoiceType typeParam)
	{
		if (favorTabType == EFavorTabType.Voice)
		{
			return new RoleFavorVoiceClassifyData(titleTableId, roleId, typeParam);
		}
		throw new Exception("不支持的好感度类型");
	}

	public static RoleFavorClassifyDataBase CreateClassifyData(string titleTableId, EFavorTabType favorTabType, int roleId, object? typeParam = null)
	{
		switch (favorTabType)
		{
		case EFavorTabType.Action:
			return new RoleFavorActionClassifyData(titleTableId, roleId, (EFavorActionType)typeParam);
		case EFavorTabType.Experience:
			return new RoleFavorExperienceClassifyData(titleTableId, roleId, (EFavorExperienceType)typeParam);
		case EFavorTabType.PreciousItem:
			return new RoleFavorPreciousItemClassifyData(titleTableId, roleId);
		case EFavorTabType.Voice:
			return new RoleFavorVoiceClassifyData(titleTableId, roleId, (EFavorVoiceType)typeParam);
		default:
			Log.Instance.Error((ELogModule)65, (ELogAuthor)79, "不支持的好感度类型", new ReadOnlySpan<(string, object)>(("favorTabType", (object)favorTabType)));
			throw new Exception("不支持的好感度类型");
		}
	}
}
