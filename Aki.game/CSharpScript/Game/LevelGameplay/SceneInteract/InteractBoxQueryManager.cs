using System;
using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.SceneInteract;

public class InteractBoxQueryManager : Singleton
{
	private int NextId = 1;

	private readonly Dictionary<int, SolidBox> Boxes = new Dictionary<int, SolidBox>();

	private readonly Vector TempVector1 = Vector.Create();

	private readonly Vector TempVector2 = Vector.Create();

	private readonly Vector TempVector3 = Vector.Create();

	private static InteractBoxQueryManager? _instance;

	public static InteractBoxQueryManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new InteractBoxQueryManager();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public List<int> RegisterSnapshot(Vector baseLocation, Quat baseRotation, IEnumerable<IBoxDesc> boxes)
	{
		List<int> list = new List<int>();
		foreach (IBoxDesc box in boxes)
		{
			SolidBox solidBox = new SolidBox();
			RefreshBox(solidBox, baseLocation, baseRotation, box);
			solidBox.RefCount = 1;
			int num = NextId++;
			Boxes[num] = solidBox;
			list.Add(num);
		}
		return list;
	}

	public void AddRef(int id)
	{
		if (Boxes.TryGetValue(id, out SolidBox value) && value != null)
		{
			value.RefCount++;
		}
	}

	public void Release(int id)
	{
		if (Boxes.TryGetValue(id, out SolidBox value) && value != null)
		{
			value.RefCount--;
			if (value.RefCount <= 0)
			{
				Boxes.Remove(id);
			}
		}
	}

	public void QueryAll(Vector point, HashSet<int> outResult)
	{
		foreach (var (item, box) in Boxes)
		{
			if (ContainsInBox(box, point))
			{
				outResult.Add(item);
			}
		}
	}

	public IBoxSnapshot? GetBoxSnapshot(int id)
	{
		return Boxes.GetValueOrDefault(id);
	}

	public void Clear()
	{
		Boxes.Clear();
		NextId = 1;
	}

	private void RefreshBox(SolidBox box, Vector baseLocation, Quat baseRotation, IBoxDesc desc)
	{
		box.Position.DeepCopy(baseLocation);
		box.Rotation.DeepCopy(baseRotation);
		box.LocationOffset.DeepCopy(desc.LocationOffset);
		box.HalfExtent.DeepCopy(desc.HalfExtent);
		Vector tempVector = TempVector1;
		box.Rotation.RotateVector(box.LocationOffset, tempVector);
		box.Position.Addition(tempVector, box.WorldPosition);
		Vector tempVector2 = TempVector1;
		Vector tempVector3 = TempVector2;
		Vector tempVector4 = TempVector3;
		box.Rotation.GetAxisX(tempVector2);
		box.Rotation.GetAxisY(tempVector3);
		box.Rotation.GetAxisZ(tempVector4);
		Vector val = tempVector3;
		Vector val2 = tempVector4;
		Vector halfExtent = box.HalfExtent;
		double num = Math.Abs(tempVector2.X) * halfExtent.X + Math.Abs(val.X) * halfExtent.Y + Math.Abs(val2.X) * halfExtent.Z;
		double num2 = Math.Abs(tempVector2.Y) * halfExtent.X + Math.Abs(val.Y) * halfExtent.Y + Math.Abs(val2.Y) * halfExtent.Z;
		double num3 = Math.Abs(tempVector2.Z) * halfExtent.X + Math.Abs(val.Z) * halfExtent.Y + Math.Abs(val2.Z) * halfExtent.Z;
		Vector worldPosition = box.WorldPosition;
		Vector worldAabbMin = box.WorldAabbMin;
		Vector worldAabbMax = box.WorldAabbMax;
		worldAabbMin.X = worldPosition.X - num;
		worldAabbMin.Y = worldPosition.Y - num2;
		worldAabbMin.Z = worldPosition.Z - num3;
		worldAabbMax.X = worldPosition.X + num;
		worldAabbMax.Y = worldPosition.Y + num2;
		worldAabbMax.Z = worldPosition.Z + num3;
	}

	private bool ContainsInBox(SolidBox box, Vector point)
	{
		Vector worldAabbMin = box.WorldAabbMin;
		Vector worldAabbMax = box.WorldAabbMax;
		if (point.X < worldAabbMin.X || point.X > worldAabbMax.X || point.Y < worldAabbMin.Y || point.Y > worldAabbMax.Y || point.Z < worldAabbMin.Z || point.Z > worldAabbMax.Z)
		{
			return false;
		}
		Vector tempVector = TempVector1;
		point.Subtraction(box.WorldPosition, tempVector);
		Vector tempVector2 = TempVector2;
		box.Rotation.UnRotateVector(tempVector, tempVector2);
		double num = Math.Abs(tempVector2.X);
		double num2 = Math.Abs(tempVector2.Y);
		double num3 = Math.Abs(tempVector2.Z);
		Vector halfExtent = box.HalfExtent;
		if (num <= halfExtent.X && num2 <= halfExtent.Y)
		{
			return num3 <= halfExtent.Z;
		}
		return false;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		InteractBoxQueryManager? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static InteractBoxQueryManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
