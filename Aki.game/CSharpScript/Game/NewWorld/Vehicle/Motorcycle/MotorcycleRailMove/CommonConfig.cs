using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Gameplay.MotorRailMove.Struct;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Vehicle.Motorcycle.MotorcycleRailMove;

public class CommonConfig
{
	public readonly Dictionary<int, bool> ModifyVehicleTagsOnEnter = new Dictionary<int, bool>();

	public readonly Dictionary<int, bool> ModifyVehicleTagsOnExit = new Dictionary<int, bool>();

	public bool EnableBlockingCheck;

	public float MaxBlockingTimeOut;

	public void UpdateFromUeData(SMotorRailMove_CommonConfig data)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		ModifyVehicleTagsOnEnter.Clear();
		Enumerator<FGameplayTag, bool> enumerator = data.ModifyVehicleTagsOnEnter.GetEnumerator();
		FGameplayTag key;
		bool value;
		try
		{
			while (enumerator.MoveNext())
			{
				enumerator.Current.Deconstruct(out key, out value);
				FGameplayTag val = key;
				bool value2 = value;
				ModifyVehicleTagsOnEnter[GameplayTagExtensions.TagId(val)] = value2;
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		ModifyVehicleTagsOnExit.Clear();
		enumerator = data.ModifyVehicleTagsOnExit.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				enumerator.Current.Deconstruct(out key, out value);
				FGameplayTag val2 = key;
				bool value3 = value;
				ModifyVehicleTagsOnExit[GameplayTagExtensions.TagId(val2)] = value3;
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		EnableBlockingCheck = data.EnableBlockingCheck;
		MaxBlockingTimeOut = data.MaxBlockingTimeOut;
	}

	public void DeepCopy(CommonConfig other)
	{
		ModifyVehicleTagsOnEnter.Clear();
		int key;
		bool value;
		foreach (KeyValuePair<int, bool> item in other.ModifyVehicleTagsOnEnter)
		{
			item.Deconstruct(out key, out value);
			int key2 = key;
			bool value2 = value;
			ModifyVehicleTagsOnEnter[key2] = value2;
		}
		ModifyVehicleTagsOnExit.Clear();
		foreach (KeyValuePair<int, bool> item2 in other.ModifyVehicleTagsOnExit)
		{
			item2.Deconstruct(out key, out value);
			int key3 = key;
			bool value3 = value;
			ModifyVehicleTagsOnExit[key3] = value3;
		}
		EnableBlockingCheck = other.EnableBlockingCheck;
		MaxBlockingTimeOut = other.MaxBlockingTimeOut;
	}
}
