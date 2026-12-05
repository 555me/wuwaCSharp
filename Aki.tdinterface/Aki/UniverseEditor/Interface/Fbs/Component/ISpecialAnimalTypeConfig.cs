using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISpecialAnimalTypeConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESpecialAnimalType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESpecialAnimalType.CollectAnimal;
			}
			return (ESpecialAnimalType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISpecialAnimalTypeConfig GetRootAsISpecialAnimalTypeConfig(ByteBuffer _bb)
	{
		return GetRootAsISpecialAnimalTypeConfig(_bb, default);
	}

	public static ISpecialAnimalTypeConfig GetRootAsISpecialAnimalTypeConfig(ByteBuffer _bb, ISpecialAnimalTypeConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISpecialAnimalTypeConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISpecialAnimalTypeConfig> CreateISpecialAnimalTypeConfig(FlatBufferBuilder builder, ESpecialAnimalType Type = ESpecialAnimalType.CollectAnimal)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISpecialAnimalTypeConfig(builder);
	}

	public static void StartISpecialAnimalTypeConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESpecialAnimalType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISpecialAnimalTypeConfig> EndISpecialAnimalTypeConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISpecialAnimalTypeConfig>(builder.EndTable());
	}

	public ISpecialAnimalTypeConfigT UnPack()
	{
		ISpecialAnimalTypeConfigT specialAnimalTypeConfigT = new ISpecialAnimalTypeConfigT();
		UnPackTo(specialAnimalTypeConfigT);
		return specialAnimalTypeConfigT;
	}

	public void UnPackTo(ISpecialAnimalTypeConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISpecialAnimalTypeConfig> Pack(FlatBufferBuilder builder, ISpecialAnimalTypeConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISpecialAnimalTypeConfig(builder, _o.Type);
	}
}
