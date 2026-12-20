using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAnimalModel : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EModelType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EModelType.LevelPrefab;
			}
			return (EModelType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string BlueprintPath
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IMeshAnimalModel? AnimalModel
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IMeshAnimalModel).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string Abp
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static IAnimalModel GetRootAsIAnimalModel(ByteBuffer _bb)
	{
		return GetRootAsIAnimalModel(_bb, default);
	}

	public static IAnimalModel GetRootAsIAnimalModel(ByteBuffer _bb, IAnimalModel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAnimalModel __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
