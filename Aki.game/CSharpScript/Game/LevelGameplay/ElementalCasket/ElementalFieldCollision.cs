using System;
using System.Collections.Generic;
using CSharpScript.Game.LevelGamePlay.ElementalCasket.ElementalField;
using UnrealEngine;
using UnrealEngine.Extension;

namespace CSharpScript.Game.LevelGamePlay.ElementalCasket;

public class ElementalFieldCollision
{
	private UKuroFastCollisionAlgorithm? Algorithm;

	private readonly Dictionary<int, FieldEntry> DetectorEntries = new Dictionary<int, FieldEntry>();

	private readonly Dictionary<UKuroFastCollisionShapeComponent, FieldEntry> DetectorShapeEntry = new Dictionary<UKuroFastCollisionShapeComponent, FieldEntry>();

	private readonly Dictionary<int, DetectableEntry> DetectableEntries = new Dictionary<int, DetectableEntry>();

	private readonly Dictionary<UObject, EntityHandle> DetectableShapeOwner = new Dictionary<UObject, EntityHandle>();

	private readonly Action<EntityHandle, List<ElementalFieldTarget>> OnEnter;

	private readonly Action<EntityHandle, List<ElementalFieldTarget>> OnLeave;

	public ElementalFieldCollision(Action<EntityHandle, List<ElementalFieldTarget>> OnEnter, Action<EntityHandle, List<ElementalFieldTarget>> OnLeave)
	{
		this.OnEnter = OnEnter;
		this.OnLeave = OnLeave;
	}

	public void RegisterDetector(EntityHandle owner, UKuroFastCollisionShapeComponent shape)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected Obj, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected Obj, but got Unknown
		if (!DetectorEntries.ContainsKey(owner.Id) && EnsureEnvironment())
		{
			Algorithm.Add((UObject)(object)shape);
			FieldEntry value = new FieldEntry
			{
				Owner = owner,
				Shape = shape,
				Overlaps = new Dictionary<EntityHandle, HashSet<UObject>>()
			};
			DetectorEntries[owner.Id] = value;
			DetectorShapeEntry[shape] = value;
			shape.OnKFCBeginOverlap.Add((FKuroFastCollisionOverlapSignature_ScriptDelegate)OnBeginOverlap);
			shape.OnKFCEndOverlap.Add((FKuroFastCollisionOverlapSignature_ScriptDelegate)OnEndOverlap);
			ElementalFieldDebugDrawController.Instance?.RegisterShape(owner.Id, new ElementalDebugDrawShapeInfo
			{
				Shape = (UObject)(object)shape,
				Role = EElementalFieldDebugShapeRole.Detector
			});
		}
	}

	public void UnregisterDetector(int ownerId)
	{
		if (DetectorEntries.TryGetValue(ownerId, out FieldEntry value))
		{
			ElementalFieldDebugDrawController.Instance?.UnregisterShape(ownerId, (UObject?)(object)value.Shape);
			RemoveDetectorDelegates(value.Shape);
			value.Overlaps.Clear();
			UKuroFastCollisionAlgorithm? algorithm = Algorithm;
			if (algorithm != null)
			{
				algorithm.Remove((UObject)(object)value.Shape);
			}
			DetectorShapeEntry.Remove(value.Shape);
			DetectorEntries.Remove(ownerId);
			TryDestroyEnvironment();
		}
	}

	public void RegisterDetectable(EntityHandle owner, List<UObject> shapes)
	{
		if (shapes.Count == 0)
		{
			return;
		}
		int id = owner.Id;
		if (DetectableEntries.ContainsKey(id))
		{
			UnregisterDetectable(id);
		}
		if (!EnsureEnvironment())
		{
			return;
		}
		foreach (UObject shape in shapes)
		{
			Algorithm.Add(shape);
			DetectableShapeOwner[shape] = owner;
			ElementalFieldDebugDrawController.Instance?.RegisterShape(id, new ElementalDebugDrawShapeInfo
			{
				Shape = shape,
				Role = EElementalFieldDebugShapeRole.Detectable
			});
		}
		DetectableEntries[owner.Id] = new DetectableEntry
		{
			Owner = owner,
			Shapes = shapes
		};
	}

	public void UnregisterDetectable(int ownerId)
	{
		if (!DetectableEntries.TryGetValue(ownerId, out DetectableEntry value))
		{
			return;
		}
		foreach (UObject shape in value.Shapes)
		{
			UKuroFastCollisionAlgorithm? algorithm = Algorithm;
			if (algorithm != null)
			{
				algorithm.Remove(shape);
			}
			DetectableShapeOwner.Remove(shape);
			ElementalFieldDebugDrawController.Instance?.UnregisterShape(ownerId, shape);
		}
		DetectableEntries.Remove(ownerId);
		foreach (FieldEntry value3 in DetectorEntries.Values)
		{
			if (value3.Overlaps.TryGetValue(value.Owner, out HashSet<UObject> value2))
			{
				value3.Overlaps.Remove(value.Owner);
				if (value3.Owner.Valid)
				{
					OnLeave(value3.Owner, new List<ElementalFieldTarget>
					{
						new ElementalFieldTarget
						{
							Detectable = value.Owner,
							Shapes = NoLinq.ToList<UObject>((IEnumerable<UObject>)value2)
						}
					});
				}
			}
		}
		TryDestroyEnvironment();
	}

	public void AddDetectableShape(EntityHandle owner, UKuroFastCollisionShapeComponent shape)
	{
		if (EnsureEnvironment())
		{
			if (!DetectableEntries.TryGetValue(owner.Id, out DetectableEntry value))
			{
				value = new DetectableEntry
				{
					Owner = owner,
					Shapes = new List<UObject>()
				};
				DetectableEntries[owner.Id] = value;
			}
			if (!value.Shapes.Contains((UObject)(object)shape))
			{
				Algorithm.Add((UObject)(object)shape);
				DetectableShapeOwner[(UObject)(object)shape] = owner;
				value.Shapes.Add((UObject)(object)shape);
				ElementalFieldDebugDrawController.Instance?.RegisterShape(owner.Id, new ElementalDebugDrawShapeInfo
				{
					Shape = (UObject)(object)shape,
					Role = EElementalFieldDebugShapeRole.Detectable
				});
			}
		}
	}

	public void RemoveDetectableShape(int ownerId, UKuroFastCollisionShapeComponent shape)
	{
		if (!DetectableEntries.TryGetValue(ownerId, out DetectableEntry value) || !value.Shapes.Remove((UObject)(object)shape))
		{
			return;
		}
		UKuroFastCollisionAlgorithm? algorithm = Algorithm;
		if (algorithm != null)
		{
			algorithm.Remove((UObject)(object)shape);
		}
		DetectableShapeOwner.Remove((UObject)(object)shape);
		ElementalFieldDebugDrawController.Instance?.UnregisterShape(ownerId, (UObject?)(object)shape);
		foreach (FieldEntry value3 in DetectorEntries.Values)
		{
			if (value3.Overlaps.TryGetValue(value.Owner, out HashSet<UObject> value2) && value2.Remove((UObject)(object)shape))
			{
				if (value2.Count == 0)
				{
					value3.Overlaps.Remove(value.Owner);
				}
				if (value3.Owner.Valid)
				{
					OnLeave(value3.Owner, new List<ElementalFieldTarget>
					{
						new ElementalFieldTarget
						{
							Detectable = value.Owner,
							Shapes = new List<UObject> { (UObject)(object)shape }
						}
					});
				}
			}
		}
		if (value.Shapes.Count == 0)
		{
			DetectableEntries.Remove(ownerId);
			TryDestroyEnvironment();
		}
	}

	public IEnumerable<ElementalFieldTarget> GetOverlappingTargetList(int detectorOwnerId)
	{
		if (!DetectorEntries.TryGetValue(detectorOwnerId, out FieldEntry value))
		{
			yield break;
		}
		foreach (var (entityHandle2, hashSet2) in value.Overlaps)
		{
			if (entityHandle2.Valid)
			{
				yield return new ElementalFieldTarget
				{
					Detectable = entityHandle2,
					Shapes = NoLinq.ToList<UObject>((IEnumerable<UObject>)hashSet2)
				};
			}
		}
	}

	public IEnumerable<(EntityHandle Detector, ElementalFieldTarget Target)> GetOverlappingFieldList(int detectableId)
	{
		foreach (FieldEntry entry in DetectorEntries.Values)
		{
			if (!entry.Owner.Valid)
			{
				continue;
			}
			foreach (var (entityHandle2, hashSet2) in entry.Overlaps)
			{
				if (entityHandle2.Id == detectableId && entityHandle2.Valid)
				{
					yield return (Detector: entry.Owner, Target: new ElementalFieldTarget
					{
						Detectable = entityHandle2,
						Shapes = NoLinq.ToList<UObject>((IEnumerable<UObject>)hashSet2)
					});
				}
			}
		}
	}

	public ElementalFieldTarget? GetDetectable(int detectableId)
	{
		if (!DetectableEntries.TryGetValue(detectableId, out DetectableEntry value))
		{
			return null;
		}
		return new ElementalFieldTarget
		{
			Detectable = value.Owner,
			Shapes = value.Shapes
		};
	}

	public void Clear()
	{
		int key;
		foreach (KeyValuePair<int, FieldEntry> detectorEntry in DetectorEntries)
		{
			detectorEntry.Deconstruct(out key, out var value);
			int ownerId = key;
			FieldEntry fieldEntry = value;
			ElementalFieldDebugDrawController.Instance?.UnregisterShape(ownerId, (UObject?)(object)fieldEntry.Shape);
			RemoveDetectorDelegates(fieldEntry.Shape);
			fieldEntry.Overlaps.Clear();
		}
		foreach (KeyValuePair<int, DetectableEntry> detectableEntry in DetectableEntries)
		{
			detectableEntry.Deconstruct(out key, out var value2);
			int ownerId2 = key;
			foreach (UObject shape in value2.Shapes)
			{
				ElementalFieldDebugDrawController.Instance?.UnregisterShape(ownerId2, shape);
			}
		}
		DetectorEntries.Clear();
		DetectorShapeEntry.Clear();
		DetectableEntries.Clear();
		DetectableShapeOwner.Clear();
		DestroyEnvironment();
	}

	private void OnBeginOverlap(UKuroFastCollisionShapeComponent? overlappedComponent, in TArray<UObject>? otherObjects)
	{
		if (overlappedComponent == null || otherObjects == null || !DetectorShapeEntry.TryGetValue(overlappedComponent, out FieldEntry value))
		{
			return;
		}
		EntityHandle owner = value.Owner;
		if (!owner.Valid)
		{
			return;
		}
		int num = otherObjects.Num();
		Dictionary<int, ElementalFieldTarget> dictionary = new Dictionary<int, ElementalFieldTarget>();
		for (int i = 0; i < num; i++)
		{
			UObject val = otherObjects.Get(i);
			if (DetectableShapeOwner.TryGetValue(val, out EntityHandle value2) && value2.Valid)
			{
				int id = value2.Id;
				if (!value.Overlaps.TryGetValue(value2, out HashSet<UObject> value3))
				{
					value3 = new HashSet<UObject>();
					value.Overlaps[value2] = value3;
				}
				value3.Add(val);
				if (!dictionary.TryGetValue(id, out var value4))
				{
					value4 = (dictionary[id] = new ElementalFieldTarget
					{
						Detectable = value2,
						Shapes = new List<UObject>()
					});
				}
				value4.Shapes.Add(val);
			}
		}
		if (dictionary.Count > 0)
		{
			OnEnter(owner, NoLinq.ToList<ElementalFieldTarget>((IEnumerable<ElementalFieldTarget>)dictionary.Values));
		}
	}

	private void OnEndOverlap(UKuroFastCollisionShapeComponent? overlappedComponent, in TArray<UObject>? otherObjects)
	{
		if (overlappedComponent == null || otherObjects == null || !DetectorShapeEntry.TryGetValue(overlappedComponent, out FieldEntry value))
		{
			return;
		}
		EntityHandle owner = value.Owner;
		int num = otherObjects.Num();
		Dictionary<int, ElementalFieldTarget> dictionary = new Dictionary<int, ElementalFieldTarget>();
		for (int i = 0; i < num; i++)
		{
			UObject val = otherObjects.Get(i);
			if (!DetectableShapeOwner.TryGetValue(val, out EntityHandle value2))
			{
				continue;
			}
			int id = value2.Id;
			if (value.Overlaps.TryGetValue(value2, out HashSet<UObject> value3) && value3.Remove(val))
			{
				if (value3.Count == 0)
				{
					value.Overlaps.Remove(value2);
				}
				if (!dictionary.TryGetValue(id, out var value4))
				{
					value4 = (dictionary[id] = new ElementalFieldTarget
					{
						Detectable = value2,
						Shapes = new List<UObject>()
					});
				}
				value4.Shapes.Add(val);
			}
		}
		if (dictionary.Count > 0 && owner.Valid)
		{
			OnLeave(owner, NoLinq.ToList<ElementalFieldTarget>((IEnumerable<ElementalFieldTarget>)dictionary.Values));
		}
	}

	private void RemoveDetectorDelegates(UKuroFastCollisionShapeComponent shape)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected Obj, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		if (((UnrealObject)shape).IsValid())
		{
			shape.OnKFCBeginOverlap.Remove((FKuroFastCollisionOverlapSignature_ScriptDelegate)OnBeginOverlap);
			shape.OnKFCEndOverlap.Remove((FKuroFastCollisionOverlapSignature_ScriptDelegate)OnEndOverlap);
		}
	}

	private bool EnsureEnvironment()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (Algorithm != null)
		{
			return true;
		}
		Algorithm = KuroFastCollisionController.Instance.CreateAlgorithm(TWeakObjectPtr<UClass>.op_Implicit(ClassExtension.ToWeakClass(UKuroFastCollisionAlgorithm_Grid.StaticClass())), tickEnabled: true);
		return Algorithm != null;
	}

	private void TryDestroyEnvironment()
	{
		if (Algorithm != null && DetectorEntries.Count <= 0 && DetectableEntries.Count <= 0)
		{
			DestroyEnvironment();
		}
	}

	private void DestroyEnvironment()
	{
		if (Algorithm != null)
		{
			KuroFastCollisionController.Instance.DestroyAlgorithm(Algorithm);
			Algorithm = null;
		}
	}
}
