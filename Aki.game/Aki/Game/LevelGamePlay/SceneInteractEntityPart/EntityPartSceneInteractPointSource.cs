using System;
using System.Collections.Generic;
using Aki.Game.LevelGamePlay.SceneInteract;
using Aki.Game.LevelGamePlay.SceneInteract.Point;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.NewWorld.Pawn.Controllers;

namespace Aki.Game.LevelGamePlay.SceneInteractEntityPart;

public class EntityPartSceneInteractPointSource : ISceneInteractPointSource
{
	private readonly List<ISceneInteractPoint> InteractPoints = new List<ISceneInteractPoint>();

	private readonly HashSet<string> BindNames = new HashSet<string>();

	public static EntityPartSceneInteractPointSource? Create(EntityHandle entityHandle, PawnInteractNewComponent interactComponent, PawnInteractController interactController, IInteractStyleEntityPart style)
	{
		EntityPartSceneInteractPointSource entityPartSceneInteractPointSource = new EntityPartSceneInteractPointSource();
		if (!entityPartSceneInteractPointSource.CreatePoints(entityHandle, interactComponent, interactController, style))
		{
			return null;
		}
		return entityPartSceneInteractPointSource;
	}

	public IReadOnlyList<ISceneInteractPoint> GetInteractPoints()
	{
		return InteractPoints;
	}

	private bool CreatePoints(EntityHandle entityHandle, PawnInteractNewComponent interactComponent, PawnInteractController interactController, IInteractStyleEntityPart style)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (style.TriggerAngle < 0f || style.ShowAngle < style.TriggerAngle || style.ShowAngle > 180f)
		{
			LogConfigError(entityHandle, -1, (style.Bind == null) ? "None" : EInteractEntityPartBindTypeExtensions.ToEnumString(style.Bind.Type), "", $"角度配置非法: TriggerAngle={style.TriggerAngle}, ShowAngle={style.ShowAngle}");
			return false;
		}
		IInteractEntityPartBindBase bind = style.Bind;
		IInteractEntityPartPrefabBind val = (IInteractEntityPartPrefabBind)(object)((bind is IInteractEntityPartPrefabBind) ? bind : null);
		if (val == null)
		{
			IInteractEntityPartModelBind val2 = (IInteractEntityPartModelBind)(object)((bind is IInteractEntityPartModelBind) ? bind : null);
			if (val2 != null)
			{
				return CreateModelPoints(entityHandle, interactComponent, interactController, style, val2);
			}
			return LogUnsupportedBind(entityHandle);
		}
		return CreatePrefabPoints(entityHandle, interactComponent, interactController, style, val);
	}

	private bool CreatePrefabPoints(EntityHandle entityHandle, PawnInteractNewComponent interactComponent, PawnInteractController interactController, IInteractStyleEntityPart style, IInteractEntityPartPrefabBind bind)
	{
		List<IInteractEntityPartPrefabOptionPoint> optionPoints = bind.OptionPoints;
		IReadOnlyList<CommonInteractOption> normalOptions = interactController.GetNormalOptions();
		if (!ValidateCount(entityHandle, normalOptions.Count, optionPoints?.Count ?? 0, "Prefab"))
		{
			return false;
		}
		for (int i = 0; i < optionPoints.Count; i++)
		{
			IInteractEntityPartPrefabOptionPoint val = optionPoints[i];
			TryAddPoint(entityHandle, interactComponent, normalOptions[i], style, i, val.UiStyle, val.BindName, isPrefabBind: true);
		}
		return InteractPoints.Count > 0;
	}

	private bool CreateModelPoints(EntityHandle entityHandle, PawnInteractNewComponent interactComponent, PawnInteractController interactController, IInteractStyleEntityPart style, IInteractEntityPartModelBind bind)
	{
		List<IInteractEntityPartModelOptionPoint> optionPoints = bind.OptionPoints;
		IReadOnlyList<CommonInteractOption> normalOptions = interactController.GetNormalOptions();
		if (!ValidateCount(entityHandle, normalOptions.Count, optionPoints?.Count ?? 0, "Model"))
		{
			return false;
		}
		for (int i = 0; i < optionPoints.Count; i++)
		{
			IInteractEntityPartModelOptionPoint val = optionPoints[i];
			TryAddPoint(entityHandle, interactComponent, normalOptions[i], style, i, val.UiStyle, val.BindName, isPrefabBind: false);
		}
		return InteractPoints.Count > 0;
	}

	private static bool ValidateCount(EntityHandle entityHandle, int optionCount, int pointCount, string bindType)
	{
		if (pointCount == optionCount)
		{
			return true;
		}
		LogConfigError(entityHandle, -1, bindType, "", $"OptionPoints数量({pointCount})与Options数量({optionCount})不一致");
		return false;
	}

	private void TryAddPoint(EntityHandle entityHandle, PawnInteractNewComponent interactComponent, CommonInteractOption option, IInteractStyleEntityPart style, int optionIndex, string? uiStyle, string? bindName, bool isPrefabBind)
	{
		string bindType = (isPrefabBind ? "Prefab" : "Model");
		if (option.OptionType != EOptionType.Normal)
		{
			LogConfigError(entityHandle, optionIndex, bindType, bindName ?? "", "找不到对应的基础交互选项");
		}
		else if (((IInteractOption)option).LongPressInteractConfig != null)
		{
			LogConfigError(entityHandle, optionIndex, bindType, bindName ?? "", "EntityPart不支持长按交互，已跳过该选项");
		}
		else if (string.IsNullOrEmpty(uiStyle) || string.IsNullOrEmpty(bindName))
		{
			LogConfigError(entityHandle, optionIndex, bindType, bindName ?? "", "UiStyle或BindName为空");
		}
		else if (!UiResourceConfig.Instance.GetResourceConfig(uiStyle).HasValue)
		{
			LogConfigError(entityHandle, optionIndex, bindType, bindName, "UiStyle资源不存在: " + uiStyle);
		}
		else if (!BindNames.Add(bindName))
		{
			LogConfigError(entityHandle, optionIndex, bindType, bindName, "同一实体内BindName重复");
		}
		else
		{
			InteractPoints.Add(new EntityPartSceneInteractPoint(entityHandle, interactComponent, optionIndex, option.InstanceId, uiStyle, bindName, style.ShowAngle, style.TriggerAngle, isPrefabBind));
		}
	}

	private static bool LogUnsupportedBind(EntityHandle entityHandle)
	{
		LogConfigError(entityHandle, -1, "None", "", "绑定类型为空或不支持");
		return false;
	}

	private static void LogConfigError(EntityHandle entityHandle, int optionIndex, string bindType, string bindName, string reason)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("EntityId", entityHandle.Id);
		buffer[1] = ("OptionIndex", optionIndex);
		buffer[2] = ("BindType", bindType);
		buffer[3] = ("BindName", bindName);
		buffer[4] = ("Reason", reason);
		instance.Error((ELogModule)133, (ELogAuthor)27, "EntityPart交互点配置错误", (ReadOnlySpan<(string, object)>)buffer);
	}
}
