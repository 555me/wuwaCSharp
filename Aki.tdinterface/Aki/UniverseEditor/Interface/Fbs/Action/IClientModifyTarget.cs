using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClientModifyTarget : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EClientModifyTargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EClientModifyTargetType.Self;
			}
			return (EClientModifyTargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IClientModifyTarget GetRootAsIClientModifyTarget(ByteBuffer _bb)
	{
		return GetRootAsIClientModifyTarget(_bb, default);
	}

	public static IClientModifyTarget GetRootAsIClientModifyTarget(ByteBuffer _bb, IClientModifyTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClientModifyTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IClientModifyTarget> CreateIClientModifyTarget(FlatBufferBuilder builder, EClientModifyTargetType Type = EClientModifyTargetType.Self)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIClientModifyTarget(builder);
	}

	public static void StartIClientModifyTarget(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EClientModifyTargetType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IClientModifyTarget> EndIClientModifyTarget(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IClientModifyTarget>(builder.EndTable());
	}

	public IClientModifyTargetT UnPack()
	{
		IClientModifyTargetT clientModifyTargetT = new IClientModifyTargetT();
		UnPackTo(clientModifyTargetT);
		return clientModifyTargetT;
	}

	public void UnPackTo(IClientModifyTargetT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IClientModifyTarget> Pack(FlatBufferBuilder builder, IClientModifyTargetT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIClientModifyTarget(builder, _o.Type);
	}
}
