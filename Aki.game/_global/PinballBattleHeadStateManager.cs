using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class PinballBattleHeadStateManager
{
	private readonly Dictionary<int, PinballBattleHeadStateUiBase> HeadStateMap = new Dictionary<int, PinballBattleHeadStateUiBase>();

	private UCurveFloat? HeadStateScaleCurve;

	public void Init()
	{
		string stringConfig = ConfigCommonParamById.GetStringConfig("HeadStateScaleCurvePath");
		HeadStateScaleCurve = ResourceSystem.Instance.Load<UCurveFloat>(stringConfig, "js_undefined");
	}

	public void Clear()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		foreach (PinballBattleHeadStateUiBase value in HeadStateMap.Values)
		{
			UniTaskExtensions.Forget<bool>(value.DestroyAsync());
		}
		HeadStateMap.Clear();
	}

	public void UpdateHeadState(FKSC_HeadHpContext headContext)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		EKSC_HeadHpContextType actionType = headContext.ActionType;
		if ((int)actionType > 1)
		{
			if ((int)actionType == 2)
			{
				HandleRemove(headContext);
			}
		}
		else
		{
			HandleAddOrUpdate(headContext);
		}
	}

	private void HandleAddOrUpdate(FKSC_HeadHpContext headContext)
	{
		if (!HeadStateMap.TryGetValue(headContext.EntityId, out PinballBattleHeadStateUiBase value))
		{
			value = CreateHeadUiItem(headContext);
			if (value == null)
			{
				return;
			}
			HeadStateMap[headContext.EntityId] = value;
		}
		value.UpdateByHeadInfo(headContext);
	}

	private void HandleRemove(FKSC_HeadHpContext headContext)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (HeadStateMap.TryGetValue(headContext.EntityId, out PinballBattleHeadStateUiBase value))
		{
			UniTaskExtensions.Forget<bool>(value.DestroyAsync());
			HeadStateMap.Remove(headContext.EntityId);
		}
	}

	private PinballBattleHeadStateUiBase? CreateHeadUiItem(FKSC_HeadHpContext headContext)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		PinballBattleHeadStateUiBase pinballBattleHeadStateUiBase = null;
		string text = null;
		if ((int)headContext.HeadUiType == 6)
		{
			pinballBattleHeadStateUiBase = new PinballBattlePlayerHpBar();
			text = "UiItem_FlipperHP";
		}
		if (pinballBattleHeadStateUiBase == null || text == null)
		{
			Log.Instance.Error((ELogModule)335, (ELogAuthor)91, $"未注册的头部状态UI类型！EntityId: {headContext.EntityId} HeadUiType: {headContext.HeadUiType}", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		pinballBattleHeadStateUiBase.InitScaleCurve(HeadStateScaleCurve);
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(text);
		UniTaskExtensions.Forget(pinballBattleHeadStateUiBase.CreateThenShowByPathAsync(resourcePath, UiLayer.Instance.WorldSpaceUiRootItem, usePool: true));
		return pinballBattleHeadStateUiBase;
	}
}
