using System;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move;

public class SClimbInfo
{
	public bool 攀爬移动中;

	public Vector2D 攀爬输入向量;

	public float OnWallAngle;

	public SClimbInfo(bool? 攀爬移动中 = null, Vector2D? 攀爬输入向量 = null, float? onWallAngle = null)
	{
		this.攀爬移动中 = 攀爬移动中 == true;
		this.攀爬输入向量 = Vector2D.Create((IVector2D)(object)攀爬输入向量);
		OnWallAngle = onWallAngle.GetValueOrDefault();
	}

	public bool Equals(SClimbInfo? inB)
	{
		if (inB != null && 攀爬移动中 == inB.攀爬移动中 && 攀爬输入向量.Equals(inB.攀爬输入向量, 9.999999747378752E-05))
		{
			return Math.Abs(OnWallAngle - inB.OnWallAngle) < 1E-08f;
		}
		return false;
	}

	public void DeepCopy(SClimbInfo other)
	{
		攀爬移动中 = other.攀爬移动中;
		攀爬输入向量.DeepCopy(other.攀爬输入向量);
		OnWallAngle = other.OnWallAngle;
	}

	public SClimbInfo Copy()
	{
		Vector2D val = Vector2D.Create((IVector2D)(object)攀爬输入向量);
		return new SClimbInfo(攀爬移动中, val, OnWallAngle);
	}
}
