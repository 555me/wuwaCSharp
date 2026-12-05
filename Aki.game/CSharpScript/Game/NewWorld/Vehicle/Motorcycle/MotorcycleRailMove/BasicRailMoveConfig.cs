using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Gameplay.MotorRailMove.Struct;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Vehicle.Motorcycle.MotorcycleRailMove;

public class BasicRailMoveConfig
{
	public float MaxDeltaTimeForMoveUpdate = 0.05f;

	public float DefaultMoveSpeed = 1500f;

	public HashSet<int> AllowUseSkillIds = new HashSet<int>();

	public float AutoEnterRailCdAfterLeaveRailMove = 0.5f;

	public float AutoEnterRailCdAfterLeaveRail;

	public readonly Dictionary<int, RailMoveEventHandler> ClientEventHandlers = new Dictionary<int, RailMoveEventHandler>();

	public readonly Dictionary<int, bool> ModifyVehicleTagsOnEnterRail = new Dictionary<int, bool>();

	public readonly Dictionary<int, bool> ModifyVehicleTagsOnLeaveRail = new Dictionary<int, bool>();

	public readonly Dictionary<long, bool> ModifyVehicleBuffsOnEnterRail = new Dictionary<long, bool>();

	public readonly Dictionary<long, bool> ModifyVehicleBuffsOnLeaveRail = new Dictionary<long, bool>();

	public readonly Dictionary<int, bool> ModifyDriverPlayerTagsOnEnterRail = new Dictionary<int, bool>();

	public readonly Dictionary<int, bool> ModifyDriverPlayerTagsOnLeaveRail = new Dictionary<int, bool>();

	public readonly Dictionary<long, bool> ModifyDriverBuffsOnEnterRail = new Dictionary<long, bool>();

	public readonly Dictionary<long, bool> ModifyDriverBuffsOnLeaveRail = new Dictionary<long, bool>();

	public void UpdateFromUeData(SMotorRailMoveConfig_Basic data)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		MaxDeltaTimeForMoveUpdate = data.MaxDeltaTimeForMoveUpdate;
		DefaultMoveSpeed = data.DefaultMoveSpeed;
		AllowUseSkillIds.Clear();
		Enumerator<int> enumerator = data.AllowUseSkillIds.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				int current = enumerator.Current;
				AllowUseSkillIds.Add(current);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		AutoEnterRailCdAfterLeaveRailMove = data.AutoEnterRailCdAfterLeaveRailMove;
		AutoEnterRailCdAfterLeaveRail = data.AutoEnterRailCdAfterLeaveRail;
		ClientEventHandlers.Clear();
		Enumerator<FGameplayTag, SMotorRailMove_EventHandler> enumerator2 = data.ClientEventHandlers.GetEnumerator();
		FGameplayTag key;
		try
		{
			while (enumerator2.MoveNext())
			{
				enumerator2.Current.Deconstruct(out key, out var value);
				FGameplayTag val = key;
				SMotorRailMove_EventHandler sMotorRailMove_EventHandler = value;
				if (!((UnrealScriptStructProxy)(object)sMotorRailMove_EventHandler == (UnrealScriptStructProxy)null))
				{
					RailMoveEventHandler railMoveEventHandler = new RailMoveEventHandler();
					railMoveEventHandler.UpdateFromUeData(sMotorRailMove_EventHandler);
					ClientEventHandlers[GameplayTagExtensions.TagId(val)] = railMoveEventHandler;
				}
			}
		}
		finally
		{
			((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
		}
		ModifyVehicleTagsOnEnterRail.Clear();
		Enumerator<FGameplayTag, bool> enumerator3 = data.ModifyVehicleTagsOnEnterRail.GetEnumerator();
		bool value2;
		try
		{
			while (enumerator3.MoveNext())
			{
				enumerator3.Current.Deconstruct(out key, out value2);
				FGameplayTag val2 = key;
				bool value3 = value2;
				ModifyVehicleTagsOnEnterRail[GameplayTagExtensions.TagId(val2)] = value3;
			}
		}
		finally
		{
			((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
		}
		ModifyVehicleTagsOnLeaveRail.Clear();
		enumerator3 = data.ModifyVehicleTagsOnLeaveRail.GetEnumerator();
		try
		{
			while (enumerator3.MoveNext())
			{
				enumerator3.Current.Deconstruct(out key, out value2);
				FGameplayTag val3 = key;
				bool value4 = value2;
				ModifyVehicleTagsOnLeaveRail[GameplayTagExtensions.TagId(val3)] = value4;
			}
		}
		finally
		{
			((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
		}
		ModifyVehicleBuffsOnEnterRail.Clear();
		Enumerator<long, bool> enumerator4 = data.ModifyVehicleBuffsOnEnterRail.GetEnumerator();
		long key2;
		try
		{
			while (enumerator4.MoveNext())
			{
				enumerator4.Current.Deconstruct(out key2, out value2);
				long key3 = key2;
				bool value5 = value2;
				ModifyVehicleBuffsOnEnterRail[key3] = value5;
			}
		}
		finally
		{
			((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
		}
		ModifyVehicleBuffsOnLeaveRail.Clear();
		enumerator4 = data.ModifyVehicleBuffsOnLeaveRail.GetEnumerator();
		try
		{
			while (enumerator4.MoveNext())
			{
				enumerator4.Current.Deconstruct(out key2, out value2);
				long key4 = key2;
				bool value6 = value2;
				ModifyVehicleBuffsOnLeaveRail[key4] = value6;
			}
		}
		finally
		{
			((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
		}
		ModifyDriverPlayerTagsOnEnterRail.Clear();
		enumerator3 = data.ModifyDriverPlayerTagsOnEnterRail.GetEnumerator();
		try
		{
			while (enumerator3.MoveNext())
			{
				enumerator3.Current.Deconstruct(out key, out value2);
				FGameplayTag val4 = key;
				bool value7 = value2;
				ModifyDriverPlayerTagsOnEnterRail[GameplayTagExtensions.TagId(val4)] = value7;
			}
		}
		finally
		{
			((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
		}
		ModifyDriverPlayerTagsOnLeaveRail.Clear();
		enumerator3 = data.ModifyDriverPlayerTagsOnLeaveRail.GetEnumerator();
		try
		{
			while (enumerator3.MoveNext())
			{
				enumerator3.Current.Deconstruct(out key, out value2);
				FGameplayTag val5 = key;
				bool value8 = value2;
				ModifyDriverPlayerTagsOnLeaveRail[GameplayTagExtensions.TagId(val5)] = value8;
			}
		}
		finally
		{
			((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
		}
		ModifyDriverBuffsOnEnterRail.Clear();
		enumerator4 = data.ModifyDriverBuffsOnEnterRail.GetEnumerator();
		try
		{
			while (enumerator4.MoveNext())
			{
				enumerator4.Current.Deconstruct(out key2, out value2);
				long key5 = key2;
				bool value9 = value2;
				ModifyDriverBuffsOnEnterRail[key5] = value9;
			}
		}
		finally
		{
			((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
		}
		ModifyDriverBuffsOnLeaveRail.Clear();
		enumerator4 = data.ModifyDriverBuffsOnLeaveRail.GetEnumerator();
		try
		{
			while (enumerator4.MoveNext())
			{
				enumerator4.Current.Deconstruct(out key2, out value2);
				long key6 = key2;
				bool value10 = value2;
				ModifyDriverBuffsOnLeaveRail[key6] = value10;
			}
		}
		finally
		{
			((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
		}
	}

	public void DeepCopy(BasicRailMoveConfig other)
	{
		MaxDeltaTimeForMoveUpdate = other.MaxDeltaTimeForMoveUpdate;
		DefaultMoveSpeed = other.DefaultMoveSpeed;
		AllowUseSkillIds.Clear();
		foreach (int allowUseSkillId in other.AllowUseSkillIds)
		{
			AllowUseSkillIds.Add(allowUseSkillId);
		}
		AutoEnterRailCdAfterLeaveRailMove = other.AutoEnterRailCdAfterLeaveRailMove;
		AutoEnterRailCdAfterLeaveRail = other.AutoEnterRailCdAfterLeaveRail;
		ClientEventHandlers.Clear();
		int key;
		foreach (KeyValuePair<int, RailMoveEventHandler> clientEventHandler in other.ClientEventHandlers)
		{
			clientEventHandler.Deconstruct(out key, out var value);
			int key2 = key;
			RailMoveEventHandler other2 = value;
			RailMoveEventHandler railMoveEventHandler = new RailMoveEventHandler();
			railMoveEventHandler.DeepCopy(other2);
			ClientEventHandlers[key2] = railMoveEventHandler;
		}
		ModifyVehicleTagsOnEnterRail.Clear();
		bool value2;
		foreach (KeyValuePair<int, bool> item in other.ModifyVehicleTagsOnEnterRail)
		{
			item.Deconstruct(out key, out value2);
			int key3 = key;
			bool value3 = value2;
			ModifyVehicleTagsOnEnterRail[key3] = value3;
		}
		ModifyVehicleTagsOnLeaveRail.Clear();
		foreach (KeyValuePair<int, bool> item2 in other.ModifyVehicleTagsOnLeaveRail)
		{
			item2.Deconstruct(out key, out value2);
			int key4 = key;
			bool value4 = value2;
			ModifyVehicleTagsOnLeaveRail[key4] = value4;
		}
		ModifyVehicleBuffsOnEnterRail.Clear();
		long key5;
		foreach (KeyValuePair<long, bool> item3 in other.ModifyVehicleBuffsOnEnterRail)
		{
			item3.Deconstruct(out key5, out value2);
			long key6 = key5;
			bool value5 = value2;
			ModifyVehicleBuffsOnEnterRail[key6] = value5;
		}
		ModifyVehicleBuffsOnLeaveRail.Clear();
		foreach (KeyValuePair<long, bool> item4 in other.ModifyVehicleBuffsOnLeaveRail)
		{
			item4.Deconstruct(out key5, out value2);
			long key7 = key5;
			bool value6 = value2;
			ModifyVehicleBuffsOnLeaveRail[key7] = value6;
		}
		ModifyDriverPlayerTagsOnEnterRail.Clear();
		foreach (KeyValuePair<int, bool> item5 in other.ModifyDriverPlayerTagsOnEnterRail)
		{
			item5.Deconstruct(out key, out value2);
			int key8 = key;
			bool value7 = value2;
			ModifyDriverPlayerTagsOnEnterRail[key8] = value7;
		}
		ModifyDriverPlayerTagsOnLeaveRail.Clear();
		foreach (KeyValuePair<int, bool> item6 in other.ModifyDriverPlayerTagsOnLeaveRail)
		{
			item6.Deconstruct(out key, out value2);
			int key9 = key;
			bool value8 = value2;
			ModifyDriverPlayerTagsOnLeaveRail[key9] = value8;
		}
		ModifyDriverBuffsOnEnterRail.Clear();
		foreach (KeyValuePair<long, bool> item7 in other.ModifyDriverBuffsOnEnterRail)
		{
			item7.Deconstruct(out key5, out value2);
			long key10 = key5;
			bool value9 = value2;
			ModifyDriverBuffsOnEnterRail[key10] = value9;
		}
		ModifyDriverBuffsOnLeaveRail.Clear();
		foreach (KeyValuePair<long, bool> item8 in other.ModifyDriverBuffsOnLeaveRail)
		{
			item8.Deconstruct(out key5, out value2);
			long key11 = key5;
			bool value10 = value2;
			ModifyDriverBuffsOnLeaveRail[key11] = value10;
		}
	}
}
