using System;
using System.Collections.Generic;
using CSharpScript.Game.LevelGamePlay;

public class MoveToPointConfig : IMoveToPointConfig, IStaticVariableResetter
{
	public static float DefaultDistance;

	public static float DefaultTurnSpeed;

	private Vector? PositionInternal;

	public Vector Position
	{
		get
		{
			return PositionInternal;
		}
		set
		{
			PositionInternal = value;
		}
	}

	public Func<Vector>? ReferencePosition { get; set; }

	public bool? IsFly { get; set; }

	public bool? IsForward { get; set; }

	public float? ReturnTimeoutFailed { get; set; }

	public double? Distance { get; set; } = DefaultDistance;

	public float? TurnSpeed { get; set; } = DefaultTurnSpeed;

	public ECharMoveState? MoveState { get; set; }

	public bool? UseNearestDirection { get; set; }

	public float? MoveSpeed { get; set; }

	public Queue<Vector>? NextMovePointConfig { get; set; }

	public Vector? FaceToPosition { get; set; }

	public Func<bool>? ResetCondition { get; set; }

	public List<Action<ELevelEventState>>? CallbackList { get; set; }

	public bool? ForceResetOnLargeDelta { get; set; } = false;

	public int? LargeDeltaResetMinMove { get; set; } = 120;

	static MoveToPointConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public bool UpdateTargetPosition()
	{
		if (ReferencePosition != null && !HasNextPoint())
		{
			PositionInternal.DeepCopy(ReferencePosition());
			return true;
		}
		return false;
	}

	public MoveToPointConfig(IMoveToPointConfig config, Vector? cacheVector = null)
	{
		if (cacheVector != null)
		{
			PositionInternal = cacheVector;
		}
		else
		{
			PositionInternal = Vector.Create();
		}
		PositionInternal.DeepCopy(config.Position);
		NextMovePointConfig = config.NextMovePointConfig ?? null;
		Distance = ((config.Distance.GetValueOrDefault() != 0.0) ? config.Distance : new double?(DefaultDistance));
		TurnSpeed = ((config.TurnSpeed.GetValueOrDefault() != 0f) ? config.TurnSpeed : new float?(DefaultTurnSpeed));
		MoveState = config.MoveState ?? ((ECharMoveState?)null);
		IsFly = config.IsFly;
		IsForward = config.IsForward;
		ReturnTimeoutFailed = ((config.ReturnTimeoutFailed.GetValueOrDefault() != 0f) ? config.ReturnTimeoutFailed : new float?(0f));
		UseNearestDirection = config.UseNearestDirection;
		MoveSpeed = config.MoveSpeed ?? ((float?)null);
		FaceToPosition = config.FaceToPosition ?? null;
		CallbackList = new List<Action<ELevelEventState>>();
		if (config.CallbackList != null && config.CallbackList.Count > 0)
		{
			CallbackList.AddRange(config.CallbackList);
		}
		if (config.ResetCondition != null)
		{
			ResetCondition = config.ResetCondition;
		}
		if (config.ReferencePosition != null)
		{
			ReferencePosition = config.ReferencePosition;
		}
		ForceResetOnLargeDelta = config.ForceResetOnLargeDelta == true;
		LargeDeltaResetMinMove = config.LargeDeltaResetMinMove ?? 120;
	}

	public void DeepCopy(IMoveToPointConfig config)
	{
		PositionInternal.DeepCopy(config.Position);
		Distance = ((config.Distance.GetValueOrDefault() != 0.0) ? config.Distance : new double?(DefaultDistance));
		TurnSpeed = ((config.TurnSpeed.GetValueOrDefault() != 0f) ? config.TurnSpeed : new float?(DefaultTurnSpeed));
		MoveState = config.MoveState ?? ((ECharMoveState?)null);
		IsFly = config.IsFly;
		IsForward = config.IsForward;
		ReturnTimeoutFailed = ((config.ReturnTimeoutFailed.GetValueOrDefault() != 0f) ? config.ReturnTimeoutFailed : new float?(0f));
		UseNearestDirection = config.UseNearestDirection;
		MoveSpeed = config.MoveSpeed;
		FaceToPosition = config.FaceToPosition;
		CallbackList = config.CallbackList;
		ResetCondition = config.ResetCondition;
		ReferencePosition = config.ReferencePosition;
		ForceResetOnLargeDelta = config.ForceResetOnLargeDelta == true;
		LargeDeltaResetMinMove = config.LargeDeltaResetMinMove ?? 120;
		NextMovePointConfig = config.NextMovePointConfig;
	}

	public void RunCallbackList(ELevelEventState result)
	{
		if (CallbackList == null || CallbackList.Count == 0)
		{
			return;
		}
		foreach (Action<ELevelEventState> callback in CallbackList)
		{
			callback?.Invoke(result);
		}
	}

	public void Clear()
	{
		if (CallbackList != null)
		{
			CallbackList.Clear();
		}
		ResetCondition = null;
		NextMovePointConfig = null;
	}

	public bool UpdateNextPoint()
	{
		if (NextMovePointConfig != null && !NextMovePointConfig.Empty)
		{
			Vector val = NextMovePointConfig.Pop();
			PositionInternal.DeepCopy(val);
			return true;
		}
		return false;
	}

	public bool HasNextPoint()
	{
		if (NextMovePointConfig != null)
		{
			return !NextMovePointConfig.Empty;
		}
		return false;
	}

	public static void CreateStaticDefaultValue()
	{
		DefaultDistance = 30f;
		DefaultTurnSpeed = 360f;
	}

	public static void ResetStaticDefaultValue()
	{
		DefaultDistance = 0f;
		DefaultTurnSpeed = 0f;
	}
}
