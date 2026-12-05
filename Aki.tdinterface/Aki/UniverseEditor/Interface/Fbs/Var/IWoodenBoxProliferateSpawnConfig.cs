using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IWoodenBoxProliferateSpawnConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EWoodenBoxProliferateSpawnType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EWoodenBoxProliferateSpawnType.RandomInRange;
			}
			return (EWoodenBoxProliferateSpawnType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IWoodenBoxProliferateSpawnConfig GetRootAsIWoodenBoxProliferateSpawnConfig(ByteBuffer _bb)
	{
		return GetRootAsIWoodenBoxProliferateSpawnConfig(_bb, default);
	}

	public static IWoodenBoxProliferateSpawnConfig GetRootAsIWoodenBoxProliferateSpawnConfig(ByteBuffer _bb, IWoodenBoxProliferateSpawnConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWoodenBoxProliferateSpawnConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IWoodenBoxProliferateSpawnConfig> CreateIWoodenBoxProliferateSpawnConfig(FlatBufferBuilder builder, EWoodenBoxProliferateSpawnType Type = EWoodenBoxProliferateSpawnType.RandomInRange)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIWoodenBoxProliferateSpawnConfig(builder);
	}

	public static void StartIWoodenBoxProliferateSpawnConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EWoodenBoxProliferateSpawnType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IWoodenBoxProliferateSpawnConfig> EndIWoodenBoxProliferateSpawnConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWoodenBoxProliferateSpawnConfig>(builder.EndTable());
	}

	public IWoodenBoxProliferateSpawnConfigT UnPack()
	{
		IWoodenBoxProliferateSpawnConfigT woodenBoxProliferateSpawnConfigT = new IWoodenBoxProliferateSpawnConfigT();
		UnPackTo(woodenBoxProliferateSpawnConfigT);
		return woodenBoxProliferateSpawnConfigT;
	}

	public void UnPackTo(IWoodenBoxProliferateSpawnConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IWoodenBoxProliferateSpawnConfig> Pack(FlatBufferBuilder builder, IWoodenBoxProliferateSpawnConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIWoodenBoxProliferateSpawnConfig(builder, _o.Type);
	}
}
