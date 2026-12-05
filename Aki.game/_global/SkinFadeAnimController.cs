using System;
using System.Collections.Generic;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Module.Skin;

public class SkinFadeAnimController : IStaticVariableResetter
{
	private static Dictionary<EModelStateInSkinView, Dictionary<EModelStateInSkinView, (EModelFadeType, ERoleFadeCurveDefine)>>? fadeCurveMap;

	public TsUiSceneRoleActor? TsUiSceneRoleActor;

	private EModelStateInSkinView? ModelState = EModelStateInSkinView.ShowRole;

	static SkinFadeAnimController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		fadeCurveMap = new Dictionary<EModelStateInSkinView, Dictionary<EModelStateInSkinView, (EModelFadeType, ERoleFadeCurveDefine)>>
		{
			[EModelStateInSkinView.ShowRole] = new Dictionary<EModelStateInSkinView, (EModelFadeType, ERoleFadeCurveDefine)>
			{
				[EModelStateInSkinView.ShowWeapon] = (EModelFadeType.FadeIn, ERoleFadeCurveDefine.WeaponSkinRoleFadeInCurve),
				[EModelStateInSkinView.ShowGlider] = (EModelFadeType.FadeIn, ERoleFadeCurveDefine.FlySkinRoleFadeInCurve),
				[EModelStateInSkinView.ShowCalabash] = (EModelFadeType.FadeIn, ERoleFadeCurveDefine.TerminalSkinRoleFadeInCurve)
			},
			[EModelStateInSkinView.ShowWeapon] = new Dictionary<EModelStateInSkinView, (EModelFadeType, ERoleFadeCurveDefine)> { [EModelStateInSkinView.ShowRole] = (EModelFadeType.FadeOut, ERoleFadeCurveDefine.WeaponSkinRoleFadeOutCurve) },
			[EModelStateInSkinView.ShowGlider] = new Dictionary<EModelStateInSkinView, (EModelFadeType, ERoleFadeCurveDefine)> { [EModelStateInSkinView.ShowRole] = (EModelFadeType.FadeOut, ERoleFadeCurveDefine.FlySkinRoleFadeOutCurve) },
			[EModelStateInSkinView.ShowCalabash] = new Dictionary<EModelStateInSkinView, (EModelFadeType, ERoleFadeCurveDefine)> { [EModelStateInSkinView.ShowRole] = (EModelFadeType.FadeOut, ERoleFadeCurveDefine.TerminalSkinRoleFadeOutCurve) }
		};
	}

	public static void ResetStaticDefaultValue()
	{
		fadeCurveMap = null;
	}

	public void ChangeModelState(EModelStateInSkinView? state)
	{
		if (ModelState == state)
		{
			return;
		}
		EModelStateInSkinView? modelState = ModelState;
		ModelState = state;
		EModelStateInSkinView? eModelStateInSkinView = state;
		UiModelBase uiModelBase = TsUiSceneRoleActor?.Model;
		if (uiModelBase == null)
		{
			return;
		}
		Dictionary<EModelStateInSkinView, (EModelFadeType, ERoleFadeCurveDefine)> dictionary = (modelState.HasValue ? fadeCurveMap.GetValueOrDefault(modelState.Value) : null);
		if (dictionary == null || !eModelStateInSkinView.HasValue)
		{
			return;
		}
		(EModelFadeType, ERoleFadeCurveDefine)? valueOrNull = DictionaryExtension.GetValueOrNull<EModelStateInSkinView, (EModelFadeType, ERoleFadeCurveDefine)>((IReadOnlyDictionary<EModelStateInSkinView, (EModelFadeType, ERoleFadeCurveDefine)>)dictionary, eModelStateInSkinView.Value);
		(EModelFadeType, ERoleFadeCurveDefine)? tuple = valueOrNull;
		if (tuple.HasValue)
		{
			if (valueOrNull.Value.Item1 == EModelFadeType.FadeIn)
			{
				UiModelUtil.Instance.ModelFadeIn(uiModelBase, valueOrNull.Value.Item2);
			}
			else
			{
				UiModelUtil.Instance.ModelFadeOut(uiModelBase, valueOrNull.Value.Item2);
			}
		}
	}
}
