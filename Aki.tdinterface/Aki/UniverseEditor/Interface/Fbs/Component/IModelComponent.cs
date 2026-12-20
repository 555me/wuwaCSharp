using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IModelComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public TModelType ModelTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TModelType.NONE;
			}
			return (TModelType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int HalfHeight
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int TrackHeight
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int PerformanceTagsLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool AoiFadeOut
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string PerformanceFaceSkeletalMeshPath
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool IsUseSeqFace
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public EAbpAnimScheme AbpAnimScheme
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return EAbpAnimScheme.Default;
			}
			return (EAbpAnimScheme)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ICollisionChannelConfig? CollisionChannelConfig
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return default(ICollisionChannelConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int DefaultDecorationIdsLength
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IModelComponent GetRootAsIModelComponent(ByteBuffer _bb)
	{
		return GetRootAsIModelComponent(_bb, default);
	}

	public static IModelComponent GetRootAsIModelComponent(ByteBuffer _bb, IModelComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IModelComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ModelType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAnimalModel ModelTypeAsIAnimalModel()
	{
		return this.ModelType<IAnimalModel>().Value;
	}

	public ILevelPrefab ModelTypeAsILevelPrefab()
	{
		return this.ModelType<ILevelPrefab>().Value;
	}

	public IModelId ModelTypeAsIModelId()
	{
		return this.ModelType<IModelId>().Value;
	}

	public INpcModel ModelTypeAsINpcModel()
	{
		return this.ModelType<INpcModel>().Value;
	}

	public int PerformanceTags(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public string DefaultDecorationIds(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}
}
