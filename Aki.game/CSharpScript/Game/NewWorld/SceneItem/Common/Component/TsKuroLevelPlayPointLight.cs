using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.Common.Component;

internal class TsKuroLevelPlayPointLight : IKuroLevelPlayPointLight
{
	public float Radius { get; set; }

	public bool IsLit { get; set; }

	public Vector Position { get; set; } = Vector.Create();

	public TsKuroLevelPlayPointLight(float radius, bool isLit, Vector position)
	{
		Radius = radius;
		IsLit = isLit;
		Position.FromUeVector(position);
	}

	public bool Equals(IKuroLevelPlayPointLight b)
	{
		if (Radius == b.Radius && IsLit == b.IsLit)
		{
			return Position.Equals(b.Position, 0.10000000149011612);
		}
		return false;
	}

	public FKuroLevelPlayPointLight ToUe()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		return new FKuroLevelPlayPointLight
		{
			Radius = Radius,
			bLit = IsLit,
			Position = Position.ToUeVector(false)
		};
	}
}
