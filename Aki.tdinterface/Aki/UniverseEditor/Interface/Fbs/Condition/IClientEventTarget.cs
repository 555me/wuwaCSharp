using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IClientEventTarget : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EClientEventTarget Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EClientEventTarget.Self;
			}
			return (EClientEventTarget)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IClientEventTarget GetRootAsIClientEventTarget(ByteBuffer _bb)
	{
		return GetRootAsIClientEventTarget(_bb, default);
	}

	public static IClientEventTarget GetRootAsIClientEventTarget(ByteBuffer _bb, IClientEventTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClientEventTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IClientEventTarget> CreateIClientEventTarget(FlatBufferBuilder builder, EClientEventTarget Type = EClientEventTarget.Self)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIClientEventTarget(builder);
	}

	public static void StartIClientEventTarget(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EClientEventTarget type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IClientEventTarget> EndIClientEventTarget(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IClientEventTarget>(builder.EndTable());
	}

	public IClientEventTargetT UnPack()
	{
		IClientEventTargetT clientEventTargetT = new IClientEventTargetT();
		UnPackTo(clientEventTargetT);
		return clientEventTargetT;
	}

	public void UnPackTo(IClientEventTargetT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IClientEventTarget> Pack(FlatBufferBuilder builder, IClientEventTargetT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIClientEventTarget(builder, _o.Type);
	}
}
