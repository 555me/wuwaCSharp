using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Util;

public class DangoBrawlBattleUtil
{
	public static void ShowUiDamageText(int uiDamageConfigId, UUIItem targetUiItem, bool isSelf, int value, bool isCrit, bool isCure, Nullable offset = null)
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		UDamageUiManager ueDamageUiManager = DamageUiManager.Instance.UeDamageUiManager;
		if (ueDamageUiManager == null)
		{
			Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, "[Util.ShowUiDamageText] UeDamageUiManager 为空，跳过", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (targetUiItem == null)
		{
			Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, "[Util.ShowUiDamageText] targetUiItem 为空，跳过", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (!DamageUiManager.Instance.IsUeDamageConfigRegistered(uiDamageConfigId))
		{
			Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, "[Util.ShowUiDamageText] 飘字配置未注册进UE，跳过", new ReadOnlySpan<(string, object)>(("uiDamageConfigId", (object)uiDamageConfigId)));
			return;
		}
		FDamageInfo val = DamageUiManager.Instance.CreateDamageInfoForLgui(value, uiDamageConfigId, DamageUiManager.Instance.ConvertUiItemToLguiPosition(targetUiItem, offset), isSelf, isCrit, isCure, "");
		ueDamageUiManager.AddDamageInfo(ref val);
	}
}
