using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IConnectorPathAdvanceInitiator : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string ActiveState
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int PathsLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int TargetEntity
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public float AdvanceSpeed
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public EConnectorPathAdvanceVisualType VisualType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return EConnectorPathAdvanceVisualType.VasePlant;
			}
			return (EConnectorPathAdvanceVisualType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConnectorPathAdvanceVasePlantVisual? VisualConfig
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IConnectorPathAdvanceVasePlantVisual).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int KeepConditionsLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IConnectorPathAdvanceInitiator GetRootAsIConnectorPathAdvanceInitiator(ByteBuffer _bb)
	{
		return GetRootAsIConnectorPathAdvanceInitiator(_bb, default);
	}

	public static IConnectorPathAdvanceInitiator GetRootAsIConnectorPathAdvanceInitiator(ByteBuffer _bb, IConnectorPathAdvanceInitiator obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IConnectorPathAdvanceInitiator __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int Paths(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public IDynamicEntityMatch? KeepConditions(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(IDynamicEntityMatch).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
