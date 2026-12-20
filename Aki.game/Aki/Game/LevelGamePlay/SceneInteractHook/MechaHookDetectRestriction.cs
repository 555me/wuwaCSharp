using System;
using System.Collections.Generic;
using Aki.Game.LevelGamePlay.SceneInteract;
using Aki.Game.LevelGamePlay.SceneInteract.Point;
using Aki.Game.NewWorld.Player.Component;
using Aki.Game.NewWorld.SceneItem.Common.Component;
using Aki.TDConfigMgr.Action;

namespace Aki.Game.LevelGamePlay.SceneInteractHook;

public class MechaHookDetectRestriction : Singleton
{
	private const int MANAGED_INTERACT_TYPE_COUNT = 3;

	private bool Disabled;

	private readonly HashSet<ESceneInteractType> DisabledInteractTypes = new HashSet<ESceneInteractType>();

	private static MechaHookDetectRestriction? _instance;

	public static MechaHookDetectRestriction Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new MechaHookDetectRestriction();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public bool SetDisabled(bool disabled, string reason)
	{
		if (Disabled == disabled)
		{
			return false;
		}
		Disabled = disabled;
		if (disabled)
		{
			ClearDisabledSelectedPoint(reason);
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("Disabled", disabled);
		buffer[1] = ("Reason", reason);
		instance.Info((ELogModule)76, (ELogAuthor)80, "[MechaHookDetectRestriction] 设置机甲钩锁探测全局禁用状态", (ReadOnlySpan<(string, object)>)buffer);
		return true;
	}

	public bool IsDisabled()
	{
		if (!Disabled)
		{
			return DisabledInteractTypes.Count >= 3;
		}
		return true;
	}

	public bool IsMechaFixedHookStrategyDisabled()
	{
		if (!Disabled)
		{
			if (DisabledInteractTypes.Contains(ESceneInteractType.MechaFixedHook))
			{
				return DisabledInteractTypes.Contains(ESceneInteractType.MechaBurrowHook);
			}
			return false;
		}
		return true;
	}

	public bool SetDisabledByInteractType(ESceneInteractType interactType, bool disabled, string reason)
	{
		if (!IsManagedInteractType(interactType))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("InteractType", interactType);
			buffer[1] = ("Disabled", disabled);
			buffer[2] = ("Reason", reason);
			instance.Warn((ELogModule)76, (ELogAuthor)80, "[MechaHookDetectRestriction] 设置机甲钩锁探测禁用状态失败, 交互类型不受管", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (!(disabled ? DisabledInteractTypes.Add(interactType) : DisabledInteractTypes.Remove(interactType)))
		{
			return false;
		}
		if (disabled)
		{
			ClearDisabledSelectedPoint(reason);
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
		buffer2[0] = ("InteractType", interactType);
		buffer2[1] = ("Disabled", disabled);
		buffer2[2] = ("AllDisabled", IsDisabled());
		buffer2[3] = ("Reason", reason);
		instance2.Info((ELogModule)76, (ELogAuthor)80, "[MechaHookDetectRestriction] 设置交互类型机甲钩锁探测禁用状态", (ReadOnlySpan<(string, object)>)buffer2);
		return true;
	}

	public bool ClearInteractTypeRestrictions(string reason)
	{
		if (DisabledInteractTypes.Count == 0)
		{
			return false;
		}
		DisabledInteractTypes.Clear();
		Log.Instance.Info((ELogModule)76, (ELogAuthor)80, "[MechaHookDetectRestriction] 清空局部机甲钩锁探测屏蔽", new ReadOnlySpan<(string, object)>(("Reason", (object)reason)));
		return true;
	}

	public bool CanHandleExploreSkillType(EExploreSkillType skillType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		ESceneInteractType interactType;
		return TryMapExploreSkillTypeToInteractType(skillType, out interactType);
	}

	public bool SetDisabledByExploreSkillType(EExploreSkillType skillType, bool disabled, string reason)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (!TryMapExploreSkillTypeToInteractType(skillType, out var interactType))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("SkillType", skillType);
			buffer[1] = ("Disabled", disabled);
			buffer[2] = ("Reason", reason);
			instance.Warn((ELogModule)76, (ELogAuthor)80, "[MechaHookDetectRestriction] 设置机甲钩锁探测禁用状态失败, 探索技能类型未映射交互类型", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		return SetDisabledByInteractType(interactType, disabled, reason);
	}

	public bool IsInteractTypeDisabled(ESceneInteractType interactType)
	{
		if (!IsManagedInteractType(interactType))
		{
			return false;
		}
		if (!Disabled)
		{
			return DisabledInteractTypes.Contains(interactType);
		}
		return true;
	}

	public bool IsPointDisabled(ISceneInteractPoint point)
	{
		ESceneInteractType interactType = point.GetInteractType();
		if (IsManagedInteractType(interactType))
		{
			if (!Disabled)
			{
				return DisabledInteractTypes.Contains(interactType);
			}
			return true;
		}
		if (interactType == ESceneInteractType.MechaPreInteractTransform)
		{
			if (Disabled)
			{
				return true;
			}
			ESceneInteractType? eSceneInteractType = TryResolveMechaInteractType(point);
			if (eSceneInteractType.HasValue)
			{
				return IsInteractTypeDisabled(eSceneInteractType.Value);
			}
			return IsMechaFixedHookStrategyDisabled();
		}
		return false;
	}

	public void Clear()
	{
		Disabled = false;
		DisabledInteractTypes.Clear();
	}

	private static bool TryMapExploreSkillTypeToInteractType(EExploreSkillType skillType, out ESceneInteractType interactType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		if ((int)skillType != 71014501)
		{
			if ((int)skillType != 71014502)
			{
				if ((int)skillType == 71014601)
				{
					interactType = ESceneInteractType.MechaRangedCollect;
					return true;
				}
				interactType = ESceneInteractType.None;
				return false;
			}
			interactType = ESceneInteractType.MechaBurrowHook;
			return true;
		}
		interactType = ESceneInteractType.MechaFixedHook;
		return true;
	}

	private static bool IsManagedInteractType(ESceneInteractType interactType)
	{
		if ((uint)(interactType - 10) <= 2u)
		{
			return true;
		}
		return false;
	}

	private static ESceneInteractType? TryResolveMechaInteractType(ISceneInteractPoint point)
	{
		if (!(point is IEntitySceneInteractPoint entitySceneInteractPoint))
		{
			return null;
		}
		WorldEntity? entity = entitySceneInteractPoint.GetEntityHandle().Entity;
		return ((entity != null) ? ((Entity)entity).GetComponent<SceneInteractHookComponent>() : null)?.GetMechaInteractType();
	}

	private void ClearDisabledSelectedPoint(string reason)
	{
		PlayerSceneInteractComponent playerSceneInteractComponent = GetPlayerSceneInteractComponent();
		ISceneInteractPoint sceneInteractPoint = playerSceneInteractComponent?.GetFocusedInteractPoint();
		if (sceneInteractPoint != null && IsPointDisabled(sceneInteractPoint))
		{
			playerSceneInteractComponent.SetDetectedInteractPoint(null, detectedLegal: false);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("InteractType", sceneInteractPoint.GetInteractType());
			buffer[1] = ("Reason", reason);
			instance.Info((ELogModule)76, (ELogAuthor)80, "[MechaHookDetectRestriction] 清除当前选中交互点", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private static PlayerSceneInteractComponent? GetPlayerSceneInteractComponent()
	{
		int? id = PlayerInfoModel.Instance.GetId();
		if (!id.HasValue)
		{
			return null;
		}
		WorldEntity? playerEntity = FormationDataController.Instance.GetPlayerEntity(id.Value);
		if (playerEntity == null)
		{
			return null;
		}
		return ((Entity)playerEntity).GetComponent<PlayerSceneInteractComponent>();
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		MechaHookDetectRestriction? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static MechaHookDetectRestriction()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
