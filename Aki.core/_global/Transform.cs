using System;
using Aki.Common.Common;
using UnrealEngine;
using UnrealEngine.Bulitin.Utils;
using UnrealEngine.Extension;

[Obsolete("手写数学库已废弃，请改用 UnrealEngine.FTransformDouble")]
public class Transform : ITransform, IClearable, ILogFormattedPrint
{
	private Vector? Translation;

	private Quat? Rotation;

	private Vector? Scale3D;

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVec = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Quat TmpQuat = Quat.Create();

	[Obsolete("迁移期隐式转换：请确认不在每帧热点路径上")]
	public static implicit operator FTransformDouble(Transform v)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		return v?.ToUeTransform() ?? default(FTransformDouble);
	}

	[Obsolete("迁移期隐式转换：请确认不在每帧热点路径上")]
	public static implicit operator Transform(FTransformDouble v)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Create((ITransform?)(object)v);
	}

	private Transform()
	{
	}

	public override string ToString()
	{
		return $"Translation={Translation}, Rotation={Rotation}, Scale3D={Scale3D}";
	}

	public string ToFormattedString()
	{
		return ToString();
	}

	public void ToFormattedString(UnsafeStringBuilder sb)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		AppendInterpolatedStringHandler val = new AppendInterpolatedStringHandler(33, 3, sb);
		val.AppendLiteral("Translation=");
		val.AppendFormatted<Vector>(Translation);
		val.AppendLiteral(", Rotation=");
		val.AppendFormatted<Quat>(Rotation);
		val.AppendLiteral(", Scale3D=");
		val.AppendFormatted<Vector>(Scale3D);
		sb.Append(ref val);
	}

	public static Transform Create(ITransform? inT)
	{
		Transform transform = new Transform();
		if (inT != null)
		{
			transform.Rotation = Quat.Create(inT.GetRotation());
			transform.Translation = Vector.Create(inT.GetLocation());
			transform.Scale3D = Vector.Create(inT.GetScale3D());
		}
		else
		{
			transform.Rotation = Quat.Create();
			transform.Translation = Vector.Create();
			transform.Scale3D = Vector.Create(1.0, 1.0, 1.0);
		}
		return transform;
	}

	public static Transform Create(IQuat inR, IVector inT, IVector inS)
	{
		return new Transform
		{
			Rotation = Quat.Create(inR),
			Translation = Vector.Create(inT),
			Scale3D = Vector.Create(inS)
		};
	}

	public static Transform Create()
	{
		return new Transform
		{
			Rotation = Quat.Create(),
			Translation = Vector.Create(),
			Scale3D = Vector.Create(1.0, 1.0, 1.0)
		};
	}

	public void FromUeTransform(in FTransform inT)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		Rotation.FromUeQuat(inT.GetRotation());
		Translation.FromUeVector(inT.GetTranslation());
		Scale3D.FromUeVector(inT.GetScale3D());
	}

	public void FromUeTransform(in FTransformDouble inT)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		Rotation.FromUeQuat(inT.GetRotation());
		Translation.FromUeVector(inT.GetTranslation());
		Scale3D.FromUeVector(inT.GetScale3D());
	}

	public FTransform ToUeTransformOld()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		FQuat val = Rotation.ToUeQuat();
		FVector val2 = Translation.ToUeVectorOld();
		FVector val3 = Scale3D.ToUeVectorOld();
		return new FTransform(ref val, ref val2, ref val3);
	}

	public FTransformDouble ToUeTransform()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		FQuat val = Rotation.ToUeQuat();
		FVectorDouble val2 = Translation.ToUeVector();
		FVectorDouble val3 = Scale3D.ToUeVector();
		FVector val4 = FVectorDouble.op_Implicit(ref val3);
		return new FTransformDouble(ref val, ref val2, ref val4);
	}

	public void Set(IVector location, IQuat rotation, IVector scale)
	{
		Translation.Set(((IVector2D)location).X, ((IVector2D)location).Y, location.Z);
		Rotation.Set(rotation.X, rotation.Y, rotation.Z, rotation.W);
		Scale3D.Set(((IVector2D)scale).X, ((IVector2D)scale).Y, scale.Z);
	}

	public void SetLocation(IVector origin)
	{
		Translation.Set(((IVector2D)origin).X, ((IVector2D)origin).Y, origin.Z);
	}

	void ITransform.SetLocation(IVector value)
	{
		Translation.Set(((IVector2D)value).X, ((IVector2D)value).Y, value.Z);
	}

	public Vector GetLocation()
	{
		return Translation;
	}

	IVector ITransform.GetLocation()
	{
		return (IVector)(object)Translation;
	}

	public void SetRotation(IQuat origin)
	{
		Rotation.Set(origin.X, origin.Y, origin.Z, origin.W);
	}

	void ITransform.SetRotation(IQuat origin)
	{
		Rotation.Set(origin.X, origin.Y, origin.Z, origin.W);
	}

	public Quat GetRotation()
	{
		return Rotation;
	}

	IQuat ITransform.GetRotation()
	{
		return (IQuat)(object)Rotation;
	}

	public void SetScale3D(IVector origin)
	{
		Scale3D.Set(((IVector2D)origin).X, ((IVector2D)origin).Y, origin.Z);
	}

	void ITransform.SetScale3D(IVector origin)
	{
		Scale3D.Set(((IVector2D)origin).X, ((IVector2D)origin).Y, origin.Z);
	}

	public Vector GetScale3D()
	{
		return Scale3D;
	}

	IVector ITransform.GetScale3D()
	{
		return (IVector)(object)Scale3D;
	}

	public void TransformPosition(Vector v, Vector @out)
	{
		Scale3D.Multiply(v, @out);
		Rotation.RotateVector(@out, @out);
		Translation.Addition(@out, @out);
	}

	public void TransformVector(Vector v, Vector @out)
	{
		Scale3D.Multiply(v, @out);
		Rotation.RotateVector(@out, @out);
	}

	public void TransformPositionNoScale(Vector v, Vector @out)
	{
		Rotation.RotateVector(v, @out);
		Translation.Addition(@out, @out);
	}

	public void InverseTransformVector(Vector v, Vector @out)
	{
		Rotation.Inverse(TmpQuat);
		TmpQuat.RotateVector(v, @out);
		Scale3D.Reciprocal(TmpVec);
		TmpVec.Multiply(@out, @out);
	}

	public void InverseTransformPosition(Vector v, Vector @out)
	{
		v.Subtraction(Translation, @out);
		Rotation.Inverse(TmpQuat);
		TmpQuat.RotateVector(@out, @out);
		Scale3D.Reciprocal(TmpVec);
		TmpVec.Multiply(@out, @out);
	}

	public void InverseTransformPositionNoScale(Vector v, Vector @out)
	{
		v.Subtraction(Translation, @out);
		Rotation.Inverse(TmpQuat);
		TmpQuat.RotateVector(@out, @out);
	}

	public void InverseTransformRotation(Quat q, Quat @out)
	{
		Rotation.Inverse(@out);
		@out.Multiply(q, @out);
	}

	public void TransformRotation(Rotator r, Quat @out)
	{
		Quat? rotation = Rotation;
		Quat inQ = r.Quaternion();
		rotation.Multiply(inQ, @out);
	}

	public void TransformRotation(Rotator r, Rotator @out)
	{
		Quat? rotation = Rotation;
		Quat inQ = r.Quaternion();
		rotation.Multiply(inQ, TmpQuat);
		@out.FromUeRotator(TmpQuat.Rotator());
	}

	public void ComposeTransforms(Transform target, Transform @out)
	{
		Translation.Multiply(target.Scale3D, @out.Translation);
		target.Rotation.RotateVector(@out.Translation, @out.Translation);
		target.Translation.Addition(@out.Translation, @out.Translation);
		Scale3D.Multiply(target.Scale3D, @out.Scale3D);
		target.Rotation.Multiply(Rotation, @out.Rotation);
	}

	public void UnComposeTransform(Transform target, Transform @out)
	{
		target.Rotation.Inverse(@out.Rotation);
		@out.Rotation.Multiply(Rotation, @out.Rotation);
		Scale3D.Division(target.Scale3D, @out.Scale3D);
		Translation.Subtraction(target.Translation, @out.Translation);
		target.Rotation.UnRotateVector(@out.Translation, @out.Translation);
		@out.Translation.DivisionEqual(target.Scale3D);
	}

	public void Reset()
	{
		Translation.Reset();
		Scale3D.Reset();
		Rotation.Reset();
	}

	public void Clear()
	{
		Reset();
	}
}
