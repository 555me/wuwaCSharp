using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct IBuffDurationBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBuffDurationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBuffDurationType.Instant;
			}
			return (EBuffDurationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBuffDurationBase GetRootAsIBuffDurationBase(ByteBuffer _bb)
	{
		return GetRootAsIBuffDurationBase(_bb, default);
	}

	public static IBuffDurationBase GetRootAsIBuffDurationBase(ByteBuffer _bb, IBuffDurationBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBuffDurationBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBuffDurationBase> CreateIBuffDurationBase(FlatBufferBuilder builder, EBuffDurationType Type = EBuffDurationType.Instant)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIBuffDurationBase(builder);
	}

	public static void StartIBuffDurationBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EBuffDurationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IBuffDurationBase> EndIBuffDurationBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBuffDurationBase>(builder.EndTable());
	}

	public IBuffDurationBaseT UnPack()
	{
		IBuffDurationBaseT buffDurationBaseT = new IBuffDurationBaseT();
		UnPackTo(buffDurationBaseT);
		return buffDurationBaseT;
	}

	public void UnPackTo(IBuffDurationBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IBuffDurationBase> Pack(FlatBufferBuilder builder, IBuffDurationBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBuffDurationBase(builder, _o.Type);
	}
}
