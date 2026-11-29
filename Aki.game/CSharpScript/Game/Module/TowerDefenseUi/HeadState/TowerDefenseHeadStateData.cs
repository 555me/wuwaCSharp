using UnrealEngine;

namespace CSharpScript.Game.Module.TowerDefenseUi.HeadState;

public class TowerDefenseHeadStateData
{
	private const float HP_BUFFER_SPEED = 0.001f;

	public int EntityId;

	public Vector Position = Vector.Create(0.0, 0.0, 0.0);

	public int MaxHp;

	public int Hp;

	public int Shield;

	public double DistanceSquared;

	public UCurveFloat? ScaleCurve;

	public bool Visible;

	public float HpPercent;

	public float HpBufferPercent;

	public float ShieldPercent;

	public readonly Vector ActorScale = Vector.Create();

	public bool UpdateHp(int hp, int maxHp, int shield)
	{
		if (Hp == hp && MaxHp == maxHp && Shield == shield)
		{
			return false;
		}
		Hp = hp;
		MaxHp = maxHp;
		Shield = shield;
		return true;
	}

	public void UpdatePosition(Vector position)
	{
		Position.FromUeVector(position);
	}

	public void RefreshDistance(Vector cameraLocation)
	{
		DistanceSquared = Vector.DistSquared(Position, cameraLocation);
	}

	public void Destroy()
	{
	}

	public void SetVisible(bool visible)
	{
		Visible = visible;
	}

	public void RefreshHpAndShield()
	{
		if (MaxHp <= 0)
		{
			HpPercent = 0f;
			ShieldPercent = 0f;
		}
		else
		{
			HpPercent = (float)Hp / (float)MaxHp;
			ShieldPercent = (float)Shield / (float)MaxHp;
		}
	}

	public void Tick(float delta)
	{
		RefreshHpBuffer(delta);
		RefreshScale();
	}

	private void RefreshScale()
	{
		float floatValue = ScaleCurve.GetFloatValue((float)DistanceSquared);
		ActorScale.X = floatValue;
		ActorScale.Y = floatValue;
		ActorScale.Z = floatValue;
	}

	private void RefreshHpBuffer(float delta)
	{
		if (HpBufferPercent == HpPercent)
		{
			return;
		}
		if (HpBufferPercent < HpPercent)
		{
			HpBufferPercent = HpPercent;
			return;
		}
		HpBufferPercent -= 0.001f * delta;
		if (HpBufferPercent < HpPercent)
		{
			HpBufferPercent = HpPercent;
		}
	}
}
