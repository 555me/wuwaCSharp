using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Game.LevelGamePlay.SceneInteract.Point;
using Aki.Game.LevelGamePlay.SceneInteract.SearchStrategy;
using CSharpScript.Game;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.SceneInteractHook;

public abstract class SceneInteractHookSearchStrategyBase : SceneInteractSearchStrategy, ISceneInteractSelectionStrategy, IStaticVariableResetter
{
	protected sealed class CommitSearchParams(EntityHandle currentRole, Vector currentRoleLocation) : ISceneInteractSearchParams
	{
		public Vector CameraLocation { get; set; } = Vector.Create();

		public Vector CameraForward { get; set; } = Vector.Create();

		public Vector CurrentRoleLocation { get; set; } = currentRoleLocation;

		public EntityHandle? CurrentRoleEntityHandle { get; set; } = currentRole;

		public Func<ISceneInteractPoint, bool> IsInteractingPoint { get; set; } = (ISceneInteractPoint _) => false;
	}

	protected const int HookSearchPriority = 70;

	[StaticVariableRuleIgnore]
	private static readonly HashSet<ESceneInteractHookDiagnosticType> EnabledSelectionDiagnostics;

	[CompilerGenerated]
	private static bool EnableRecentlyRenderedCheck__BackingField;

	public override int Priority => 70;

	public static bool EnableRecentlyRenderedCheck
	{
		[CompilerGenerated]
		get
		{
			return EnableRecentlyRenderedCheck__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EnableRecentlyRenderedCheck__BackingField = value;
		}
	}

	protected abstract ESceneInteractHookDiagnosticType DiagnosticType { get; }

	protected bool EnableSelectionDiagnostics => EnabledSelectionDiagnostics.Contains(DiagnosticType);

	private string DiagnosticName => DiagnosticType switch
	{
		ESceneInteractHookDiagnosticType.FixedHook => "机甲定点钩锁", 
		ESceneInteractHookDiagnosticType.MechaRangedCollect => "机甲远程采集", 
		_ => DiagnosticType.ToString(), 
	};

	static SceneInteractHookSearchStrategyBase()
	{
		EnabledSelectionDiagnostics = new HashSet<ESceneInteractHookDiagnosticType>();
		EnableRecentlyRenderedCheck__BackingField = true;
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public SceneInteractSelectionResult SelectWithState(IReadOnlyList<ISceneInteractPoint> points, ISceneInteractSearchParams searchParams)
	{
		if (!CanSearch(searchParams))
		{
			return default;
		}
		_ = EnableSelectionDiagnostics;
		ISceneInteractHookSelectable point = null;
		bool isLegal = false;
		double num = double.NegativeInfinity;
		foreach (ISceneInteractPoint point2 in points)
		{
			if (!TryMatch(point2, out ISceneInteractHookSelectable hook) || hook == null)
			{
				continue;
			}
			if (!IsSelectable(hook, searchParams, out string rejectReason))
			{
				LogSelectionRejected(hook, rejectReason);
				continue;
			}
			Vector location = hook.GetLocation();
			if (location == null || !TryGetNormalizedScreenCenterScore(location, out var score))
			{
				LogSelectionRejected(hook, "屏幕中心评分失败");
				continue;
			}
			if (score <= num)
			{
				LogSelectionRejected(hook, "屏幕中心评分低于当前候选");
				continue;
			}
			if (!PassesExtraCheck(hook, searchParams))
			{
				LogSelectionRejected(hook, "附加条件不满足");
				continue;
			}
			bool flag = IsBlocked(hook, location, searchParams);
			if (flag)
			{
				LogSelectionRejected(hook, "射线检测被阻挡");
			}
			point = hook;
			isLegal = !flag;
			num = score;
		}
		_ = EnableSelectionDiagnostics;
		return new SceneInteractSelectionResult(point, isLegal);
	}

	public static void CreateStaticDefaultValue()
	{
		EnabledSelectionDiagnostics.Clear();
		EnableRecentlyRenderedCheck = true;
	}

	public static void ResetStaticDefaultValue()
	{
		EnabledSelectionDiagnostics.Clear();
		EnableRecentlyRenderedCheck = true;
	}

	public static void SetRecentlyRenderedCheckEnabled(bool enabled)
	{
		EnableRecentlyRenderedCheck = enabled;
	}

	public static bool PassesRecentlyRenderedCheck(ISceneInteractHookSelectable point)
	{
		if (EnableRecentlyRenderedCheck)
		{
			return point.WasRecentlyRenderedOnScreen();
		}
		return true;
	}

	public static void SetSelectionDiagnostics(ESceneInteractHookDiagnosticType diagnosticType, bool enabled)
	{
		if (enabled)
		{
			EnabledSelectionDiagnostics.Add(diagnosticType);
		}
		else
		{
			EnabledSelectionDiagnostics.Remove(diagnosticType);
		}
	}

	public static void SetAllSelectionDiagnostics(bool enabled)
	{
		EnabledSelectionDiagnostics.Clear();
		if (enabled)
		{
			ESceneInteractHookDiagnosticType[] values = Enum.GetValues<ESceneInteractHookDiagnosticType>();
			foreach (ESceneInteractHookDiagnosticType item in values)
			{
				EnabledSelectionDiagnostics.Add(item);
			}
		}
	}

	public override ISceneInteractPoint? SelectBest(IReadOnlyList<ISceneInteractPoint> points, ISceneInteractSearchParams searchParams)
	{
		SceneInteractSelectionResult sceneInteractSelectionResult = SelectWithState(points, searchParams);
		if (!sceneInteractSelectionResult.IsLegal)
		{
			return null;
		}
		return sceneInteractSelectionResult.Point;
	}

	protected virtual bool CanSearch(ISceneInteractSearchParams searchParams)
	{
		return true;
	}

	protected abstract bool TryMatch(ISceneInteractPoint point, out ISceneInteractHookSelectable? hook);

	protected abstract bool IsBlocked(ISceneInteractHookSelectable point, Vector location, ISceneInteractSearchParams searchParams);

	protected virtual bool PassesExtraCheck(ISceneInteractHookSelectable point, ISceneInteractSearchParams searchParams)
	{
		return true;
	}

	protected bool IsTraceClearCore(ISceneInteractHookSelectable point, EntityHandle currentRole, Vector currentRoleLocation)
	{
		Vector location = point.GetLocation();
		return !IsBlocked(point, location, new CommitSearchParams(currentRole, currentRoleLocation));
	}

	private static bool IsSelectable(ISceneInteractHookSelectable point, ISceneInteractSearchParams searchParams, out string rejectReason)
	{
		WorldEntity entity = point.GetEntityHandle().Entity;
		if (!point.GetEntityHandle().Valid || entity == null || !((ObjectBase)entity).Valid)
		{
			rejectReason = "实体无效";
			return false;
		}
		CreatureDataComponent component = ((Entity)entity).GetComponent<CreatureDataComponent>();
		if (component != null && component.GetRemoveState())
		{
			rejectReason = "实体正在移除";
			return false;
		}
		if (point.IsDisabled())
		{
			rejectReason = "服务端禁用";
			return false;
		}
		if (MechaHookDetectRestriction.Instance.IsPointDisabled(point))
		{
			rejectReason = "机甲钩锁探测已屏蔽";
			return false;
		}
		if (point.IsInCooldown())
		{
			rejectReason = "交互点冷却中";
			return false;
		}
		if (point.IsInInvalidSceneItemState())
		{
			rejectReason = "场景物状态不可交互";
			return false;
		}
		if (searchParams.IsInteractingPoint(point))
		{
			rejectReason = "交互进行中";
			return false;
		}
		if (!point.CheckCondition())
		{
			rejectReason = "配置条件不满足";
			return false;
		}
		EntityHandle currentRoleEntityHandle = searchParams.CurrentRoleEntityHandle;
		if (currentRoleEntityHandle == null || !point.CheckRoleMatch(currentRoleEntityHandle))
		{
			rejectReason = "当前角色不是机甲或角色不匹配";
			return false;
		}
		if (!PassesRecentlyRenderedCheck(point))
		{
			rejectReason = "目标最近未渲染";
			return false;
		}
		if (!SceneInteractScreenCheckUtils.IsLocationInScreen(point.GetLocation()))
		{
			rejectReason = "目标不在屏幕内";
			return false;
		}
		if (!point.IsInRange(searchParams.CurrentRoleLocation))
		{
			rejectReason = "目标不在交互距离内";
			return false;
		}
		if (!point.IsInSectorAngle(searchParams.CurrentRoleLocation))
		{
			rejectReason = "目标不在交互角度内";
			return false;
		}
		rejectReason = string.Empty;
		return true;
	}

	private void LogSelectionRejected(ISceneInteractHookSelectable point, string reason)
	{
		_ = EnableSelectionDiagnostics;
	}

	private static bool TryGetNormalizedScreenCenterScore(Vector location, out double score)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		score = 0.0;
		APlayerController playerController = Global.PlayerController;
		if (playerController == null)
		{
			return false;
		}
		FVector2D val = default;
		FVectorDouble val2 = location.ToUeVector(false);
		if (!UGameplayStatics.D_ProjectWorldToScreen(playerController, ref val2, ref val, false))
		{
			return false;
		}
		int num = 0;
		int num2 = 0;
		playerController.GetViewportSize(ref num, ref num2);
		if (num <= 0 || num2 <= 0)
		{
			return false;
		}
		double num3 = (double)num * 0.5;
		double num4 = (double)num2 * 0.5;
		double num5 = (double)val.X - num3;
		double num6 = (double)val.Y - num4;
		double num7 = Math.Sqrt(num3 * num3 + num4 * num4);
		double num8 = Math.Sqrt(num5 * num5 + num6 * num6);
		score = Math.Clamp(1.0 - num8 / num7, 0.0, 1.0);
		return true;
	}
}
