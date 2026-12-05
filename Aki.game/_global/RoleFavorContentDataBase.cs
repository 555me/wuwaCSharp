using System;
using Aki.Config;

public abstract class RoleFavorContentDataBase : IStaticVariableResetter
{
	public int RoleId;

	private readonly int InstanceIdInternal;

	private static int IdCounter;

	public abstract int ConfigId { get; }

	public abstract int ConfigConGroupId { get; }

	public abstract string TitleTextId { get; }

	public abstract string ContentTextId { get; }

	public int InstanceId => InstanceIdInternal;

	public string Title
	{
		get
		{
			if (TitleTextId == "")
			{
				return "";
			}
			return ConfigMultiTextLang.GetLocalTextNew(TitleTextId, (string)null) ?? "";
		}
	}

	public string Content
	{
		get
		{
			if (ContentTextId == "")
			{
				return "";
			}
			return ConfigMultiTextLang.GetLocalTextNew(ContentTextId, (string)null) ?? "";
		}
	}

	public EFavorContentType FavorContentType => GetFavorContentType();

	static RoleFavorContentDataBase()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public RoleFavorContentDataBase(int roleId)
	{
		RoleId = roleId;
		InstanceIdInternal = IdCounter++;
	}

	protected abstract EFavorContentType GetFavorContentType();

	public static void CreateStaticDefaultValue()
	{
		IdCounter = 0;
	}

	public static void ResetStaticDefaultValue()
	{
		IdCounter = 0;
	}
}
