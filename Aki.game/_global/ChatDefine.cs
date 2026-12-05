using System;
using UnrealEngine;

public class ChatDefine : IStaticVariableResetter
{
	public const int CHAT_CONTENT_QUEUE_SIZE = 10;

	public const string CHAT_CONTENT_RESOURCE_ID = "UiItem_ChatLeft_Prefab";

	public const string OWN_CHAT_CONTENT_RESOURCE_ID = "UiItem_ChatRight_Prefab";

	public const string TEAM_CONTENT_RESOURCE_ID = "UiItem_Zudui";

	public const int CHAT_SCROLL_DELAY = 200;

	public const int FIRST_CHAT_SCROLL_DELAY = 500;

	public const int REFRESH_PLAYER_INFO_TIME_DOWN = 10000;

	public const int CHAT_PANEL_DELAY = 500;

	public static FColor playerMarkNameColor;

	public static FColor playerRealNameColor;

	public const int READ_HISTORY_COUNT = 10;

	public const int DELAY_PRIVATE_CHAT_DATA_REQUEST_TIME = 60000;

	static ChatDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		playerMarkNameColor = FColor.FromHex("81540E");
		playerRealNameColor = FColor.FromHex("#000000FF");
	}

	public static void ResetStaticDefaultValue()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		playerMarkNameColor = default;
		playerRealNameColor = default;
	}
}
