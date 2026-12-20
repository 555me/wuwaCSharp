using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

public class MechaScreenShapeTargetSelection(CharacterSpecialSkillComponent specialSkillComponent, string abilityName) : ScreenShapeTargetSelectionAbilityBase(specialSkillComponent, abilityName)
{
	private const int OUTPUT_LOCK_ON_COMPONENT = 0;

	private const int OUTPUT_BLACKBOARD = 1;

	private const int CONFIG_SHAPE_TYPE_CIRCLE = 0;

	private const int CONFIG_SHAPE_TYPE_RECT = 1;

	private const int CONFIG_TARGET_LIST_UPDATE_MODE_APPEND = 0;

	private const int CONFIG_TARGET_LIST_UPDATE_MODE_OVERWRITE = 1;

	private const string PAYLOAD_KEY_CONFIG_ID = "ConfigId";

	private int Output;

	private int ConfigId;

	private string TargetCountKey = "";

	private string TargetEntityIdsKey = "";

	private string TargetSocketNamesKey = "";

	private readonly List<int> TargetEntityIds = new List<int>();

	private readonly List<string> TargetSocketNames = new List<string>();

	protected sealed override bool OnInitPayload(FKuroCodeFunctionPayload payload)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		int configId = default;
		if (payload.IntValues.TryGetValue("ConfigId", ref configId))
		{
			ConfigId = configId;
		}
		if (ConfigId <= 0)
		{
			LogInvalidParam("ConfigId", ConfigId.ToString());
			return false;
		}
		Nullable config = ConfigMechaLockConfigById.GetConfig(ConfigId, true);
		if (!config.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("AbilityName", AbilityName);
			buffer[1] = ("ConfigId", ConfigId);
			instance.Error((ELogModule)35, (ELogAuthor)114, "[MechaScreenShapeTargetSelection] MechaLockConfig 配置不存在", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (!ApplyConfigSelectionParams(config.Value))
		{
			return false;
		}
		return InitOutputParams(config.Value);
	}

	protected override bool OnBegin()
	{
		if (!base.OnBegin())
		{
			return false;
		}
		if (Output == 0)
		{
			GetOwnerEntity().GetComponent<BaseLockOnComponent>()?.SetSpecialLock(active: true, "MechaScreenShapeTargetSelection begin");
		}
		return true;
	}

	protected override void OnEnd(string reason)
	{
		if (Output == 0)
		{
			GetOwnerEntity().GetComponent<BaseLockOnComponent>()?.SetSpecialLock(active: false, "MechaScreenShapeTargetSelection end");
		}
		base.OnEnd(reason);
	}

	protected override void OnDisable(string reason)
	{
		base.OnDisable(reason);
		if (Output == 0)
		{
			GetOwnerEntity().GetComponent<BaseLockOnComponent>()?.SetSpecialLock(active: false, "MechaScreenShapeTargetSelection end");
		}
	}

	protected override void OnEnable()
	{
		if (Output == 0)
		{
			GetOwnerEntity().GetComponent<BaseLockOnComponent>()?.SetSpecialLock(active: true, "MechaScreenShapeTargetSelection begin");
		}
		base.OnEnable();
	}

	protected override double CalculateScore(ScreenShapeTargetSelectionCandidate candidate, Vector targetLocation, Vector2D screenPosition, Vector ownerLocation)
	{
		if (!TryGetDistanceToShapeCenterSq(screenPosition, out var distanceToShapeCenterSq))
		{
			return double.MinValue;
		}
		return 0.0 - distanceToShapeCenterSq;
	}

	protected sealed override void ApplyTargets(IReadOnlyList<ScreenShapeTargetSelectionCandidate> targets)
	{
		if (Output == 0)
		{
			EntityHandle target = ((targets.Count > 0) ? targets[0].Handle : null);
			string socketName = ((targets.Count > 0) ? targets[0].SocketName : "");
			SetLockOnTarget(target, socketName);
		}
		else
		{
			ApplyTargetsToBlackboard(targets);
		}
	}

	protected override bool IsOutputOutOfSync(IReadOnlyList<ScreenShapeTargetSelectionCandidate> targets)
	{
		if (Output != 0)
		{
			return false;
		}
		BaseLockOnComponent component = GetOwnerEntity().GetComponent<BaseLockOnComponent>();
		if (component == null || component.HasForceLockTarget())
		{
			return false;
		}
		LockOnInfo getCurrentInfo = component.GetCurrentInfo;
		int? num = ((targets.Count > 0) ? new int?(targets[0].Handle.Id) : ((int?)null));
		string text = ((targets.Count > 0) ? targets[0].SocketName : "");
		if (!((getCurrentInfo != null) ? (getCurrentInfo.EntityHandle?.Id != num) : num.HasValue))
		{
			return (getCurrentInfo?.SocketName ?? "") != (text ?? "");
		}
		return true;
	}

	protected sealed override void ClearOutput()
	{
		if (Output == 0)
		{
			SetLockOnTarget(null, "");
		}
		else
		{
			ClearBlackboardOutput();
		}
	}

	private bool InitOutputParams(MechaLockConfig config)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		Output = config.Output;
		switch (Output)
		{
		case 0:
			SetMaxTargetCount(1);
			return true;
		case 1:
			if (!InitBlackboardKeys(config))
			{
				return false;
			}
			return true;
		default:
			LogInvalidParam("MechaLockConfig.Output", Output.ToString());
			return false;
		}
	}

	private bool ApplyConfigSelectionParams(MechaLockConfig config)
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		ScreenShapeTargetSelectionParams screenShapeTargetSelectionParams = new ScreenShapeTargetSelectionParams
		{
			SearchDistance = config.SearchDistance,
			RefreshIntervalMs = Math.Max(0f, config.RefreshIntervalMs),
			MaxTargetCount = Math.Max(1, config.MaxTargetCount),
			TargetSocketName = (config.TargetSocketName ?? ""),
			SceneItemSocketName = (config.SceneItemSocketName ?? ""),
			FilterFriend = config.FilterFriend,
			CheckBlock = config.CheckBlock,
			RequireRenderedOnScreen = config.RequireRenderedOnScreen,
			ContinueDetectWhenTargetFull = config.ContinueDetectWhenTargetFull,
			ClearInvalidTargetsWhenTargetFull = config.ClearInvalidTargetsWhenTargetFull,
			LockSceneItem = config.LockSceneItem,
			EntityTypeQuery = (EEntityTypeQuery)192,
			ShapeCenterX = config.CenterX,
			ShapeCenterY = config.CenterY
		};
		screenShapeTargetSelectionParams.TargetCountPerSelection = Math.Max(1, (config.TargetCountPerSelection > 0) ? config.TargetCountPerSelection : screenShapeTargetSelectionParams.MaxTargetCount);
		if (!TryApplyConfigTargetListUpdateMode(config.TargetListUpdateMode, screenShapeTargetSelectionParams) || !TryApplyConfigShape(config, screenShapeTargetSelectionParams))
		{
			return false;
		}
		if (screenShapeTargetSelectionParams.LockSceneItem)
		{
			screenShapeTargetSelectionParams.EntityTypeQuery = (EEntityTypeQuery)(screenShapeTargetSelectionParams.EntityTypeQuery | 0xF);
		}
		for (int i = 0; i < config.SceneItemTagLength; i++)
		{
			string text = config.SceneItemTag(i);
			if (!string.IsNullOrEmpty(text))
			{
				screenShapeTargetSelectionParams.SceneItemTags.Add(text);
			}
		}
		for (int j = 0; j < config.SceneItemInvalidTagLength; j++)
		{
			string text2 = config.SceneItemInvalidTag(j);
			if (!string.IsNullOrEmpty(text2))
			{
				screenShapeTargetSelectionParams.SceneItemInvalidTags.Add(text2);
			}
		}
		ApplySelectionParams(screenShapeTargetSelectionParams);
		return true;
	}

	private bool TryApplyConfigShape(MechaLockConfig config, ScreenShapeTargetSelectionParams parameters)
	{
		switch (config.ShapeType)
		{
		case 0:
			parameters.ShapeType = EScreenShapeTargetSelectionShape.Circle;
			parameters.CircleRadius = config.ExtentX;
			return true;
		case 1:
			parameters.ShapeType = EScreenShapeTargetSelectionShape.Rect;
			parameters.RectExtentX = config.ExtentX;
			parameters.RectExtentY = config.ExtentY;
			return true;
		default:
			LogInvalidParam("MechaLockConfig.ShapeType", config.ShapeType.ToString());
			return false;
		}
	}

	private bool TryApplyConfigTargetListUpdateMode(int configTargetListUpdateMode, ScreenShapeTargetSelectionParams parameters)
	{
		switch (configTargetListUpdateMode)
		{
		case 0:
			parameters.TargetListUpdateMode = EScreenShapeTargetSelectionTargetListUpdateMode.Append;
			return true;
		case 1:
			parameters.TargetListUpdateMode = EScreenShapeTargetSelectionTargetListUpdateMode.Overwrite;
			return true;
		default:
			LogInvalidParam("MechaLockConfig.TargetListUpdateMode", configTargetListUpdateMode.ToString());
			return false;
		}
	}

	private bool InitBlackboardKeys(MechaLockConfig config)
	{
		if (config.OutputKeyLength < 3)
		{
			LogInvalidParam("MechaLockConfig.OutputKeyLength", config.OutputKeyLength.ToString());
			return false;
		}
		TargetCountKey = config.OutputKey(0) ?? "";
		TargetEntityIdsKey = config.OutputKey(1) ?? "";
		TargetSocketNamesKey = config.OutputKey(2) ?? "";
		if (string.IsNullOrEmpty(TargetCountKey) || string.IsNullOrEmpty(TargetEntityIdsKey) || string.IsNullOrEmpty(TargetSocketNamesKey))
		{
			LogInvalidParam("MechaLockConfig.OutputKey", $"{TargetCountKey}|{TargetEntityIdsKey}|{TargetSocketNamesKey}");
			return false;
		}
		return true;
	}

	private void SetLockOnTarget(EntityHandle? target, string socketName)
	{
		BaseLockOnComponent component = GetOwnerEntity().GetComponent<BaseLockOnComponent>();
		if (component != null && component.HasForceLockTarget())
		{
			return;
		}
		LockOnInfo getCurrentInfo = component.GetCurrentInfo;
		if (getCurrentInfo?.EntityHandle?.Id == target?.Id && socketName == getCurrentInfo?.SocketName)
		{
			return;
		}
		if (target != null && target.Valid)
		{
			component?.LockOnSpecifyTarget(target, socketName);
		}
		else
		{
			component?.ClearLockOnTarget();
		}
		BaseSkillComponent skillComp = GetSkillComp();
		if (skillComp != null)
		{
			if (target == null)
			{
				skillComp.SkillTarget = null;
				skillComp.SkillTargetSocket = "";
			}
			else if (component != null)
			{
				skillComp.SkillTarget = component.GetCurrentTarget();
				skillComp.SkillTargetSocket = component.GetCurrentTargetSocketName();
			}
			else
			{
				skillComp.SkillTarget = target;
				skillComp.SkillTargetSocket = socketName;
			}
		}
	}

	private void ApplyTargetsToBlackboard(IReadOnlyList<ScreenShapeTargetSelectionCandidate> targets)
	{
		TargetEntityIds.Clear();
		TargetSocketNames.Clear();
		for (int i = 0; i < targets.Count; i++)
		{
			TargetEntityIds.Add(targets[i].Handle.Id);
			TargetSocketNames.Add(targets[i].SocketName);
		}
		int id = ((ObjectBase)GetOwnerEntity()).Id;
		BlackboardController instance = BlackboardController.Instance;
		instance.SetIntValueByEntity(id, TargetCountKey, TargetEntityIds.Count);
		if (TargetEntityIds.Count == 0)
		{
			instance.RemoveValueByEntity(id, TargetEntityIdsKey);
			instance.RemoveValueByEntity(id, TargetSocketNamesKey);
		}
		else
		{
			instance.SetIntValuesByEntity(id, TargetEntityIdsKey, TargetEntityIds);
			instance.SetStringValuesByEntity(id, TargetSocketNamesKey, TargetSocketNames);
		}
	}

	private void ClearBlackboardOutput()
	{
		int id = ((ObjectBase)GetOwnerEntity()).Id;
		BlackboardController instance = BlackboardController.Instance;
		instance.SetIntValueByEntity(id, TargetCountKey, 0);
		instance.RemoveValueByEntity(id, TargetEntityIdsKey);
		instance.RemoveValueByEntity(id, TargetSocketNamesKey);
		TargetEntityIds.Clear();
		TargetSocketNames.Clear();
	}
}
