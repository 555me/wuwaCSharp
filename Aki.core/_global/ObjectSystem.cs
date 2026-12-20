using System;
using System.Collections.Generic;

public class ObjectSystem : Singleton
{
	private readonly Dictionary<Type, Stat> StatWeakMap = new Dictionary<Type, Stat>();

	private const int Digit = 32;

	private const int IndexDigit = 16;

	public const int VersionDigit = 16;

	private const int MaxIndex = 32767;

	private const int MaxVersion = 65535;

	public readonly List<ObjectBase?> Objects = new List<ObjectBase>();

	private readonly List<int> Versions = new List<int>();

	private readonly List<int> Indexes = new List<int>();

	private static ObjectSystem? _instance;

	public static ObjectSystem Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new ObjectSystem();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public bool Initialize()
	{
		Objects.Clear();
		Versions.Clear();
		Indexes.Clear();
		return true;
	}

	public bool IsValid(ObjectBase? obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (obj.Index < 0 || obj.Index > 32767 || obj.Id < 0)
		{
			return false;
		}
		ObjectBase objectBase = Objects[obj.Index];
		if (objectBase == null)
		{
			return false;
		}
		return objectBase.Id == obj.Id;
	}

	public ObjectBase? Create(Type type)
	{
		Stat stat = null;
		int num;
		ObjectBase objectBase;
		int num2;
		if (Objects.Count <= 32767)
		{
			num = Objects.Count;
			objectBase = (ObjectBase)Activator.CreateInstance(type, 0, num);
			Objects.Add(objectBase);
			Versions.Add(1);
			num2 = 1;
		}
		else
		{
			if (Indexes.Count <= 0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("MaxIndex", 32767);
				buffer[1] = ("Effects.length", Objects.Count);
				instance.Error((ELogModule)79, (ELogAuthor)3, "无法分配Object的Id，超出设计最大数量", buffer);
				return null;
			}
			num = Indexes[Indexes.Count - 1];
			Indexes.RemoveAt(Indexes.Count - 1);
			objectBase = (ObjectBase)Activator.CreateInstance(type, 0, num);
			Objects[num] = objectBase;
			num2 = ++Versions[num];
			if (num2 > 65535)
			{
				num2 = 1;
				Versions[num] = num2;
			}
		}
		int id = (num << 16) | num2;
		objectBase.Id = id;
		return objectBase;
	}

	public bool CreateExternal(ObjectBase obj)
	{
		int num;
		int num2;
		if (Objects.Count < 32767)
		{
			num = Objects.Count;
			Objects.Add(obj);
			Versions.Add(1);
			num2 = 1;
		}
		else
		{
			if (Indexes.Count <= 0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("MaxIndex", 32767);
				buffer[1] = ("Effects.length", Objects.Count);
				instance.Error((ELogModule)79, (ELogAuthor)3, "无法分配Object的Id，超出设计最大数量", buffer);
				return false;
			}
			num = Indexes[Indexes.Count - 1];
			Indexes.RemoveAt(Indexes.Count - 1);
			Objects[num] = obj;
			num2 = ++Versions[num];
			if (num2 > 65535)
			{
				num2 = 1;
				Versions[num] = num2;
			}
		}
		int id = (num << 16) | num2;
		obj.Id = id;
		obj.Index = num;
		return true;
	}

	public bool Destroy(ObjectBase? obj)
	{
		if (!IsValid(obj))
		{
			Log instance = Log.Instance;
			(string, object) reference = ("class", obj?.GetType());
			instance.Error((ELogModule)19, (ELogAuthor)1, "对象重复销毁", new ReadOnlySpan<(string, object)>(in reference));
			return false;
		}
		Objects[obj.Index] = null;
		Indexes.Add(obj.Index);
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		ObjectSystem? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static ObjectSystem()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
