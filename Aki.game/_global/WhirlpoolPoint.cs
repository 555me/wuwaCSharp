using System;
using UnrealEngine;

public class WhirlpoolPoint : IClear, IStaticVariableResetter
{
	private int Id;

	public readonly Vector ToLocation = Vector.Create();

	public readonly Vector BeginLocation = Vector.Create();

	private bool Enable;

	private float MoveTime;

	private static int GlobalId;

	private float ElapsedTime;

	private float Duration = -1f;

	private EVelocityCurveType CurveType;

	private UCurveFloat? VelocityCurveAsset;

	private bool HasVelocityCurve;

	private float ArcHeight;

	private bool CancelByHit;

	private int NeedTagId;

	static WhirlpoolPoint()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static int GenId()
	{
		return GlobalId++;
	}

	public bool GetEnable()
	{
		return Enable;
	}

	public bool GetCancelByHit()
	{
		return CancelByHit;
	}

	public float GetMoveTime()
	{
		return MoveTime;
	}

	public int GetId()
	{
		return Id;
	}

	public void Begin(int id, float moveTime, Vector location, Vector beginLocation, float duration = -1f, EVelocityCurveType curveType = EVelocityCurveType.None, bool cancelByHit = true, int needTagId = 0, UCurveFloat? curveAsset = null, float arcHeight = 0f)
	{
		Id = id;
		MoveTime = moveTime;
		ToLocation.FromUeVector(location);
		BeginLocation.FromUeVector(beginLocation);
		Enable = true;
		ElapsedTime = 0f;
		Duration = duration;
		CurveType = curveType;
		CancelByHit = cancelByHit;
		NeedTagId = needTagId;
		VelocityCurveAsset = curveAsset;
		HasVelocityCurve = curveAsset != null && ((UnrealObject)curveAsset).IsValid();
		ArcHeight = arcHeight;
	}

	public void UpdateLocation(Vector location)
	{
		ToLocation.FromUeVector(location);
	}

	public bool OnTick(float delta)
	{
		ElapsedTime += delta;
		if (Duration > 0f && Duration <= ElapsedTime)
		{
			ElapsedTime = Duration;
			return false;
		}
		return true;
	}

	public void OnEnd()
	{
		Enable = false;
	}

	public bool ClearObject()
	{
		Id = 0;
		MoveTime = 0f;
		Enable = false;
		ElapsedTime = 0f;
		Duration = 0f;
		VelocityCurveAsset = null;
		HasVelocityCurve = false;
		ArcHeight = 0f;
		return true;
	}

	public float GetAlpha()
	{
		float num = ElapsedTime / MoveTime;
		if (HasVelocityCurve)
		{
			return VelocityCurveAsset.GetFloatValue(num);
		}
		return CurveType switch
		{
			EVelocityCurveType.Convex => 1f + MathF.Pow(num - 1f, 3f), 
			EVelocityCurveType.Concave => MathF.Pow(num, 3f), 
			EVelocityCurveType.LinearityDown => 1f - num, 
			_ => num, 
		};
	}

	public static void CreateStaticDefaultValue()
	{
		GlobalId = 0;
	}

	public static void ResetStaticDefaultValue()
	{
		GlobalId = 0;
	}

	public int GetNeedTagId()
	{
		return NeedTagId;
	}

	public float GetArcHeight()
	{
		return ArcHeight;
	}
}
