using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Render;

public class VelocityHistoryCache
{
	protected List<Vector> VelocityHistory = new List<Vector>();

	protected int VelocityHistoryArrayPtr;

	public void Initialize(int size)
	{
		VelocityHistory.Clear();
		for (int i = 0; i < size; i++)
		{
			VelocityHistory.Add(Vector.Create(0.0, 0.0, 0.0));
		}
	}

	public void AddVelocity(Vector velocity)
	{
		VelocityHistory[VelocityHistoryArrayPtr].Set(velocity.X, velocity.Y, velocity.Z);
		VelocityHistoryArrayPtr = (VelocityHistoryArrayPtr + 1) % VelocityHistory.Count;
	}

	public double GetMaxVelocityDirection(Vector direction)
	{
		double num = 0.0;
		foreach (Vector item in VelocityHistory)
		{
			num = Math.Max(num, item.DotProduct(direction));
		}
		return num;
	}

	public double GetMaxVelocity()
	{
		double num = 0.0;
		foreach (Vector item in VelocityHistory)
		{
			num = Math.Max(num, item.Size());
		}
		return num;
	}
}
