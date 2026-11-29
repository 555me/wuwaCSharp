using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Gameplay.MotorRailMove.Struct;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Vehicle.Motorcycle.MotorcycleRailMove;

public class RailMoveEventHandler
{
	public Dictionary<int, bool> ModifyCues = new Dictionary<int, bool>();

	public void UpdateFromUeData(SMotorRailMove_EventHandler data)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		ModifyCues.Clear();
		Enumerator<int, bool> enumerator = data.ModifyCues.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				var (key, value) = enumerator.Current;
				ModifyCues[key] = value;
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	public void DeepCopy(RailMoveEventHandler other)
	{
		ModifyCues.Clear();
		foreach (var (key, value) in other.ModifyCues)
		{
			ModifyCues[key] = value;
		}
	}
}
