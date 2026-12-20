using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INpcModel : IFlatbufferObject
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

	public TNpcModelType NpcModelType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TNpcModelType.NONE;
			}
			return (TNpcModelType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Abp
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int BattleSocketsLength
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

	public int NormalSocketsLength
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public float LookingUpAngle
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public EBodyType BodyType
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return EBodyType.None;
			}
			return (EBodyType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float NameZaxisOffset
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static INpcModel GetRootAsINpcModel(ByteBuffer _bb)
	{
		return GetRootAsINpcModel(_bb, default);
	}

	public static INpcModel GetRootAsINpcModel(ByteBuffer _bb, INpcModel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcModel __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? NpcModel<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICombineDaNpcModel NpcModelAsICombineDaNpcModel()
	{
		return this.NpcModel<ICombineDaNpcModel>().Value;
	}

	public IDaNpcModel NpcModelAsIDaNpcModel()
	{
		return this.NpcModel<IDaNpcModel>().Value;
	}

	public IMeshNpcModel NpcModelAsIMeshNpcModel()
	{
		return this.NpcModel<IMeshNpcModel>().Value;
	}

	public string BattleSockets(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string NormalSockets(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}
}
