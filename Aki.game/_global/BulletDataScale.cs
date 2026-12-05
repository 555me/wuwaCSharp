using AkiClient.Game.Aki.Core.Fight;
using UnrealEngine;

public class BulletDataScale
{
	private readonly SReBulletDataScale Data;

	private Vector? SizeScaleInternal;

	private UCurveVector? ScaleCurveInternal;

	private bool ScaleCurveInit;

	private bool? ShapeSwitchInternal;

	public Vector SizeScale
	{
		get
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			if (SizeScaleInternal == null)
			{
				SizeScaleInternal = Vector.Create((IVector)(object)Data.缩放倍率);
			}
			return SizeScaleInternal;
		}
	}

	public UCurveVector? ScaleCurve
	{
		get
		{
			if (!ScaleCurveInit)
			{
				ScaleCurveInit = true;
				ScaleCurveInternal = Data.缩放倍率曲线;
			}
			return ScaleCurveInternal;
		}
	}

	public bool ShapeSwitch
	{
		get
		{
			if (!ShapeSwitchInternal.HasValue)
			{
				ShapeSwitchInternal = Data.特定形状开关;
			}
			return ShapeSwitchInternal.Value;
		}
	}

	public BulletDataScale(SReBulletDataScale data)
	{
		Data = data;
	}

	public bool Preload()
	{
		_ = SizeScale;
		_ = ScaleCurve;
		return true;
	}
}
