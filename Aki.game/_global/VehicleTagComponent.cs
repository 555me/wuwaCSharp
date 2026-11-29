using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

public class VehicleTagComponent : BaseTagComponent
{
	protected BaseActorComponent? BaseActorComp;

	protected VehicleActorComponent? VehicleActorComp;

	protected BaseVehiclePerformComponent? PerformComp;

	protected VehicleBuffComponent? VehicleBuffComp;

	protected Dictionary<Entity, HashSet<int>> PassengerTagMap = new Dictionary<Entity, HashSet<int>>();

	protected HashSet<int> ListenedTags = new HashSet<int>();

	protected HashSet<int> DriverListenTags = new HashSet<int>();

	protected long DriverListenLoopLock = -1L;

	protected Dictionary<int, int[]> VehicleToDriverTagIdMap => PerformComp.Config.VehicleToDriverTagMap;

	protected Dictionary<int, int[]> DriverToVehicleTagIdMap => PerformComp.Config.DriverToVehicleTagMap;

	protected Dictionary<int, long[]> VehicleToDriverBuffIdMap => PerformComp.Config.VehicleToDriverBuffMap;

	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	protected void VehicleTagChanged(int tagId, bool tagExist)
	{
		if (!(PerformComp?.Driver))
		{
			return;
		}
		BaseVehiclePerformComponent? performComp = PerformComp;
		if (performComp != null && performComp.PassengerInfoMap.GetValueOrDefault(((ObjectBase)PerformComp.Driver).Id)?.IsLeaving == true)
		{
			return;
		}
		int[] valueOrDefault = VehicleToDriverTagIdMap.GetValueOrDefault(tagId);
		if (valueOrDefault != null)
		{
			if (tagExist)
			{
				int[] array = valueOrDefault;
				foreach (int value in array)
				{
					PerformComp.Driver.GetComponent<BaseTagComponent>()?.AddTag(value);
				}
			}
			else
			{
				int[] array = valueOrDefault;
				foreach (int value2 in array)
				{
					PerformComp.Driver.GetComponent<BaseTagComponent>()?.RemoveTag(value2);
				}
			}
		}
		long[] valueOrDefault2 = VehicleToDriverBuffIdMap.GetValueOrDefault(tagId);
		if (valueOrDefault2 == null)
		{
			return;
		}
		if (tagExist)
		{
			long[] array2 = valueOrDefault2;
			foreach (long buffId in array2)
			{
				PerformComp.Driver.GetComponent<BaseBuffComponent>()?.AddBuff(buffId, new AddBuffParam
				{
					InstigatorId = BaseActorComp.CreatureData.GetCreatureDataId(),
					PreMessageId = VehicleBuffComp?.MotorContextId,
					Reason = "MotorTag.Buff"
				});
			}
		}
		else
		{
			long[] array2 = valueOrDefault2;
			foreach (long buffId2 in array2)
			{
				PerformComp.Driver.GetComponent<BaseBuffComponent>()?.RemoveBuff(buffId2, -1, "MotorTag.Buff");
			}
		}
	}

	protected override bool OnStart()
	{
		base.OnStart();
		BaseActorComp = ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>();
		VehicleActorComp = ((EntityComponent)this).Entity.GetComponent<VehicleActorComponent>();
		PerformComp = ((EntityComponent)this).Entity.GetComponent<BaseVehiclePerformComponent>();
		VehicleBuffComp = ((EntityComponent)this).Entity.GetComponent<VehicleBuffComponent>();
		EventSystem.Instance.AddWithTarget<VehiclePassengerInfo, bool>(((EntityComponent)this).Entity, EEventName.OnVehicleBeenEntered, OnEnterVehicle);
		EventSystem.Instance.AddWithTarget<VehiclePassengerInfo, bool>(((EntityComponent)this).Entity, EEventName.OnVehicleBeenLeaved, OnLeaveVehicle);
		return true;
	}

	protected override void OnActivate()
	{
		((EntityComponent)this).OnActivate();
		Dictionary<int, int[]> dictionary = PerformComp?.Config?.VehicleToDriverTagMap;
		int key;
		if (dictionary != null)
		{
			foreach (KeyValuePair<int, int[]> item in dictionary)
			{
				item.Deconstruct(out key, out var _);
				int num = key;
				if (!ListenedTags.Contains(num))
				{
					AddTagAddOrRemoveListener(num, VehicleTagChanged);
					ListenedTags.Add(num);
				}
			}
		}
		Dictionary<int, long[]> dictionary2 = PerformComp?.Config?.VehicleToDriverBuffMap;
		if (dictionary2 != null)
		{
			foreach (KeyValuePair<int, long[]> item2 in dictionary2)
			{
				item2.Deconstruct(out key, out var _);
				int num2 = key;
				if (!ListenedTags.Contains(num2))
				{
					AddTagAddOrRemoveListener(num2, VehicleTagChanged);
					ListenedTags.Add(num2);
				}
			}
		}
		foreach (int listenedTag in ListenedTags)
		{
			if (HasTag(listenedTag))
			{
				VehicleTagChanged(listenedTag, tagExist: true);
			}
		}
	}

	protected override bool OnEnd()
	{
		foreach (int listenedTag in ListenedTags)
		{
			RemoveTagAddOrRemoveListener(listenedTag, VehicleTagChanged);
		}
		ListenedTags.Clear();
		BaseVehiclePerformComponent? performComp = PerformComp;
		object obj;
		if (performComp == null)
		{
			obj = null;
		}
		else
		{
			Entity? driver = performComp.Driver;
			obj = ((driver != null) ? driver.GetComponent<BaseTagComponent>() : null);
		}
		BaseTagComponent baseTagComponent = (BaseTagComponent)obj;
		if (baseTagComponent != null)
		{
			foreach (int driverListenTag in DriverListenTags)
			{
				baseTagComponent.RemoveTagAddOrRemoveListener(driverListenTag, DriverTagChanged);
			}
		}
		DriverListenTags.Clear();
		foreach (Entity key in PassengerTagMap.Keys)
		{
			RemoveAllTagsForPassenger(key);
		}
		base.OnEnd();
		EventSystem.Instance.RemoveWithTarget<VehiclePassengerInfo, bool>(((EntityComponent)this).Entity, EEventName.OnVehicleBeenEntered, OnEnterVehicle);
		EventSystem.Instance.RemoveWithTarget<VehiclePassengerInfo, bool>(((EntityComponent)this).Entity, EEventName.OnVehicleBeenLeaved, OnLeaveVehicle);
		return true;
	}

	protected override bool OnClear()
	{
		((EntityComponent)this).OnClear();
		return true;
	}

	protected void OnEnterVehicle(VehiclePassengerInfo info, bool byChangeRole)
	{
		if (info.PassengerEntity == null)
		{
			return;
		}
		ListenDriverTagChange(info);
		if (PassengerTagMap.ContainsKey(info.PassengerEntity))
		{
			int? num = info.PassengerEntity.GetComponent<CreatureDataComponent>()?.GetPbDataId();
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("VehiclePbDataId", BaseActorComp?.CreatureData.GetPbDataId());
			buffer[1] = ("PassengerId", num);
			buffer[2] = ("Tags", PassengerTagMap[info.PassengerEntity]);
			instance.Error((ELogModule)246, (ELogAuthor)51, "上次离开载具时Tag未清理", (ReadOnlySpan<(string, object)>)buffer);
			RemoveAllTagsForPassenger(info.PassengerEntity);
			return;
		}
		if (PassengerTagMap.Count == 0)
		{
			AddEnterVehicleTagsForVehicle();
		}
		PassengerTagMap[info.PassengerEntity] = new HashSet<int>();
		AddEnterVehicleTagsForPassenger(info.PassengerEntity);
		if (info.Seat != PerformComp?.DriverSeat)
		{
			return;
		}
		BaseTagComponent component = info.PassengerEntity.GetComponent<BaseTagComponent>();
		int i;
		if (component != null)
		{
			foreach (KeyValuePair<int, int[]> item in VehicleToDriverTagIdMap)
			{
				item.Deconstruct(out i, out var value);
				int tagId = i;
				int[] array = value;
				if (HasTag(tagId))
				{
					value = array;
					for (i = 0; i < value.Length; i++)
					{
						int value2 = value[i];
						component.AddTag(value2);
					}
				}
				else
				{
					value = array;
					for (i = 0; i < value.Length; i++)
					{
						int value3 = value[i];
						component.RemoveTag(value3);
					}
				}
			}
		}
		BaseBuffComponent component2 = info.PassengerEntity.GetComponent<BaseBuffComponent>();
		if (component2 == null)
		{
			return;
		}
		foreach (KeyValuePair<int, long[]> item2 in VehicleToDriverBuffIdMap)
		{
			item2.Deconstruct(out i, out var value4);
			int tagId2 = i;
			long[] array2 = value4;
			if (HasTag(tagId2))
			{
				value4 = array2;
				for (i = 0; i < value4.Length; i++)
				{
					long buffId = value4[i];
					component2.AddBuff(buffId, new AddBuffParam
					{
						InstigatorId = BaseActorComp.CreatureData.GetCreatureDataId(),
						PreMessageId = VehicleBuffComp?.MotorContextId,
						Reason = "MotorTag.Buff"
					});
				}
			}
			else
			{
				value4 = array2;
				for (i = 0; i < value4.Length; i++)
				{
					long buffId2 = value4[i];
					component2.RemoveBuff(buffId2, -1, "MotorTag.Buff");
				}
			}
		}
	}

	protected void OnLeaveVehicle(VehiclePassengerInfo info, bool byChangeRole)
	{
		if (info.PassengerEntity == null)
		{
			return;
		}
		RemoveListenDriverTagChange(info);
		if (info.Seat == PerformComp?.DriverSeat)
		{
			BaseTagComponent component = info.PassengerEntity.GetComponent<BaseTagComponent>();
			int i;
			if (component != null)
			{
				foreach (KeyValuePair<int, int[]> item in VehicleToDriverTagIdMap)
				{
					item.Deconstruct(out i, out var value);
					value = value;
					for (i = 0; i < value.Length; i++)
					{
						int value2 = value[i];
						component.RemoveTag(value2);
					}
				}
			}
			BaseBuffComponent component2 = info.PassengerEntity.GetComponent<BaseBuffComponent>();
			if (component2 != null)
			{
				foreach (KeyValuePair<int, long[]> item2 in VehicleToDriverBuffIdMap)
				{
					item2.Deconstruct(out i, out var value3);
					value3 = value3;
					for (i = 0; i < value3.Length; i++)
					{
						long buffId = value3[i];
						component2.RemoveBuff(buffId, -1, "MotorTag.Buff");
					}
				}
			}
		}
		RemoveAllTagsForPassenger(info.PassengerEntity);
		if (PassengerTagMap.Count == 0)
		{
			RemoveEnterVehicleTagsForVehicle();
		}
	}

	protected void AddEnterVehicleTagsForPassenger(Entity passengerEntity)
	{
		if (PerformComp?.Config == null)
		{
			return;
		}
		foreach (int passengerEnterTag in PerformComp.Config.PassengerEnterTags)
		{
			AddTagForPassenger(passengerEntity, ETagChannel.Common, passengerEnterTag);
		}
	}

	protected void AddEnterVehicleTagsForVehicle()
	{
		if (PerformComp?.Config == null || PerformComp.PassengerInfoMap.Count != 1)
		{
			return;
		}
		foreach (int vehicleEnterTag in PerformComp.Config.VehicleEnterTags)
		{
			AddTag(vehicleEnterTag);
		}
	}

	protected void RemoveEnterVehicleTagsForVehicle()
	{
		if (PerformComp?.Config == null || PerformComp.PassengerInfoMap.Count != 1)
		{
			return;
		}
		foreach (int vehicleEnterTag in PerformComp.Config.VehicleEnterTags)
		{
			RemoveTag(vehicleEnterTag);
		}
	}

	public void AddTagForPassenger(Entity passengerEntity, ETagChannel tagChannel, int tagId)
	{
		if (!(!passengerEntity) && PassengerTagMap.ContainsKey(passengerEntity))
		{
			passengerEntity.GetComponent<BaseTagComponent>()?.TagContainer.AddExactTag(tagChannel, tagId);
			PassengerTagMap[passengerEntity].Add(tagId);
		}
	}

	public void RemoveTagForPassenger(Entity passengerEntity, ETagChannel tagChannel, int tagId)
	{
		if (!(!passengerEntity))
		{
			HashSet<int> valueOrDefault = PassengerTagMap.GetValueOrDefault(passengerEntity);
			if (valueOrDefault != null && valueOrDefault.Contains(tagId))
			{
				passengerEntity.GetComponent<BaseTagComponent>()?.TagContainer.RemoveExactTag(tagChannel, tagId);
				PassengerTagMap[passengerEntity].Remove(tagId);
			}
		}
	}

	protected void RemoveAllTagsForPassenger(Entity passengerEntity)
	{
		if (!passengerEntity)
		{
			PassengerTagMap.Remove(passengerEntity);
			return;
		}
		BaseTagComponent component = passengerEntity.GetComponent<BaseTagComponent>();
		HashSet<int> valueOrDefault = PassengerTagMap.GetValueOrDefault(passengerEntity);
		if (valueOrDefault == null || component == null)
		{
			return;
		}
		foreach (int item in valueOrDefault)
		{
			component.RemoveTag(item);
		}
		PassengerTagMap.Remove(passengerEntity);
	}

	protected void ListenDriverTagChange(VehiclePassengerInfo info)
	{
		if (!info.IsDriver || info.PassengerEntity == null)
		{
			return;
		}
		BaseTagComponent component = info.PassengerEntity.GetComponent<BaseTagComponent>();
		if (component == null)
		{
			return;
		}
		Dictionary<int, int[]> dictionary = PerformComp?.Config?.DriverToVehicleTagMap;
		if (dictionary == null)
		{
			return;
		}
		foreach (KeyValuePair<int, int[]> item in dictionary)
		{
			item.Deconstruct(out var i, out var value);
			int num = i;
			int[] array = value;
			if (!DriverListenTags.Contains(num))
			{
				component.AddTagAddOrRemoveListener(num, DriverTagChanged);
				DriverListenTags.Add(num);
			}
			if (component.HasTag(num))
			{
				value = array;
				for (i = 0; i < value.Length; i++)
				{
					int value2 = value[i];
					AddTag(value2);
				}
			}
		}
	}

	protected void RemoveListenDriverTagChange(VehiclePassengerInfo info)
	{
		if (!info.IsDriver || info.PassengerEntity == null)
		{
			return;
		}
		BaseTagComponent component = info.PassengerEntity.GetComponent<BaseTagComponent>();
		if (component == null)
		{
			return;
		}
		Dictionary<int, int[]> dictionary = PerformComp?.Config?.DriverToVehicleTagMap;
		if (dictionary == null)
		{
			return;
		}
		foreach (KeyValuePair<int, int[]> item in dictionary)
		{
			item.Deconstruct(out var i, out var value);
			int num = i;
			int[] array = value;
			if (DriverListenTags.Contains(num))
			{
				component.RemoveTagAddOrRemoveListener(num, DriverTagChanged);
				DriverListenTags.Remove(num);
			}
			value = array;
			for (i = 0; i < value.Length; i++)
			{
				int value2 = value[i];
				RemoveTag(value2);
			}
		}
	}

	protected void DriverTagChanged(int tagId, bool tagExist)
	{
		if (PerformComp?.Driver == null)
		{
			return;
		}
		if (DriverListenLoopLock == Time.Instance.Frame)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("tagId", tagId);
			buffer[1] = ("tagExist", tagExist);
			instance.Error((ELogModule)246, (ELogAuthor)86, "在驾驶员传递Tag到载具tag循环", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		DriverListenLoopLock = Time.Instance.Frame;
		int[] valueOrDefault = DriverToVehicleTagIdMap.GetValueOrDefault(tagId);
		if (valueOrDefault != null)
		{
			if (tagExist)
			{
				int[] array = valueOrDefault;
				foreach (int value in array)
				{
					AddTag(value);
				}
			}
			else
			{
				int[] array = valueOrDefault;
				foreach (int value2 in array)
				{
					RemoveTag(value2);
				}
			}
		}
		DriverListenLoopLock = -1L;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		VehicleTagComponent vehicleTagComponent = (VehicleTagComponent)(object)componentTemplate;
		if (vehicleTagComponent.BaseActorComp == null)
		{
			BaseActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BaseActorComp), "BaseActorComp"))
		{
			return false;
		}
		if (vehicleTagComponent.VehicleActorComp == null)
		{
			VehicleActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)VehicleActorComp), "VehicleActorComp"))
		{
			return false;
		}
		if (vehicleTagComponent.PerformComp == null)
		{
			PerformComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PerformComp), "PerformComp"))
		{
			return false;
		}
		if (vehicleTagComponent.VehicleBuffComp == null)
		{
			VehicleBuffComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)VehicleBuffComp), "VehicleBuffComp"))
		{
			return false;
		}
		if (vehicleTagComponent.PassengerTagMap == null)
		{
			PassengerTagMap = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PassengerTagMap), "PassengerTagMap"))
		{
			return false;
		}
		if (vehicleTagComponent.ListenedTags == null)
		{
			ListenedTags = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<int>(ListenedTags), "ListenedTags"))
		{
			return false;
		}
		if (vehicleTagComponent.DriverListenTags == null)
		{
			DriverListenTags = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<int>(DriverListenTags), "DriverListenTags"))
		{
			return false;
		}
		DriverListenLoopLock = vehicleTagComponent.DriverListenLoopLock;
		return true;
	}
}
