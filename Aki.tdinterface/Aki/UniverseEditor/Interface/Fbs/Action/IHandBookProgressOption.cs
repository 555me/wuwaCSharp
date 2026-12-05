using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IHandBookProgressOption : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EHandBookProgressType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EHandBookProgressType.GrantEmoji;
			}
			return (EHandBookProgressType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IHandBookProgressOption GetRootAsIHandBookProgressOption(ByteBuffer _bb)
	{
		return GetRootAsIHandBookProgressOption(_bb, default);
	}

	public static IHandBookProgressOption GetRootAsIHandBookProgressOption(ByteBuffer _bb, IHandBookProgressOption obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHandBookProgressOption __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHandBookProgressOption> CreateIHandBookProgressOption(FlatBufferBuilder builder, EHandBookProgressType Type = EHandBookProgressType.GrantEmoji)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIHandBookProgressOption(builder);
	}

	public static void StartIHandBookProgressOption(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EHandBookProgressType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IHandBookProgressOption> EndIHandBookProgressOption(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHandBookProgressOption>(builder.EndTable());
	}

	public IHandBookProgressOptionT UnPack()
	{
		IHandBookProgressOptionT handBookProgressOptionT = new IHandBookProgressOptionT();
		UnPackTo(handBookProgressOptionT);
		return handBookProgressOptionT;
	}

	public void UnPackTo(IHandBookProgressOptionT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IHandBookProgressOption> Pack(FlatBufferBuilder builder, IHandBookProgressOptionT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIHandBookProgressOption(builder, _o.Type);
	}
}
