using System;
using CSharpScript.Game.Module.BattleUi.BattleViewDynamicUI;
using UnrealEngine;

public class CodeAbilityBattleDynamicUi : CodeAbilityBase
{
	private EBattleViewDynamicUIType UiType;

	private bool HasCreatedDynamicUi;

	public CodeAbilityBattleDynamicUi(CharacterSpecialSkillComponent specialSkillComponent, string abilityName)
		: base(specialSkillComponent, abilityName)
	{
	}

	protected override bool OnInit(FKuroCodeFunctionPayload payload)
	{
		string[] array = AbilityName.Split('.', 2);
		if (array.Length < 2 || string.IsNullOrEmpty(array[1]))
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)18, "[CodeAbilityBattleDynamicUi] abilityName 缺少 UiType 后缀, 应为 BattleDynamicUi.<EBattleViewDynamicUIType>", new ReadOnlySpan<(string, object)>(("AbilityName", (object)AbilityName)));
			return false;
		}
		if (!Enum.TryParse<EBattleViewDynamicUIType>(array[1], out var result))
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)18, "[CodeAbilityBattleDynamicUi] 无法解析 EBattleViewDynamicUIType 枚举", new ReadOnlySpan<(string, object)>(("AbilityName", (object)AbilityName)));
			return false;
		}
		if (!BattleViewDynamicUIDefine.BattleViewDynamicUIConfigMap.ContainsKey(result))
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)18, "[CodeAbilityBattleDynamicUi] 该 uiType 未在 BattleViewDynamicUIDefine 中注册", new ReadOnlySpan<(string, object)>(("AbilityName", (object)AbilityName)));
			return false;
		}
		UiType = result;
		return true;
	}

	protected override bool OnBegin()
	{
		BattleViewDynamicUIController instance = BattleViewDynamicUIController.Instance;
		if (instance.IsDynamicUiShow(UiType))
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)18, "[CodeAbilityBattleDynamicUi] 同类型 BattleViewDynamicUI 已激活或正在加载, 停止当前CodeAbility", new ReadOnlySpan<(string, object)>(("AbilityName", (object)AbilityName)));
			return false;
		}
		instance.TryCreateDynamicUI(UiType);
		HasCreatedDynamicUi = true;
		return true;
	}

	protected override void OnEnd(string reason)
	{
		if (HasCreatedDynamicUi)
		{
			HasCreatedDynamicUi = false;
			BattleViewDynamicUIController.Instance.TryDestroyDynamicUI(UiType);
		}
	}
}
