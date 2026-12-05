using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILongPressInteractStyleCoreFix : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELongPressInteractStyle Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELongPressInteractStyle.Default;
			}
			return (ELongPressInteractStyle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILongPressInteractStyleCoreFix GetRootAsILongPressInteractStyleCoreFix(ByteBuffer _bb)
	{
		return GetRootAsILongPressInteractStyleCoreFix(_bb, default);
	}

	public static ILongPressInteractStyleCoreFix GetRootAsILongPressInteractStyleCoreFix(ByteBuffer _bb, ILongPressInteractStyleCoreFix obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILongPressInteractStyleCoreFix __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILongPressInteractStyleCoreFix> CreateILongPressInteractStyleCoreFix(FlatBufferBuilder builder, ELongPressInteractStyle Type = ELongPressInteractStyle.Default)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndILongPressInteractStyleCoreFix(builder);
	}

	public static void StartILongPressInteractStyleCoreFix(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ELongPressInteractStyle type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ILongPressInteractStyleCoreFix> EndILongPressInteractStyleCoreFix(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILongPressInteractStyleCoreFix>(builder.EndTable());
	}

	public ILongPressInteractStyleCoreFixT UnPack()
	{
		ILongPressInteractStyleCoreFixT longPressInteractStyleCoreFixT = new ILongPressInteractStyleCoreFixT();
		UnPackTo(longPressInteractStyleCoreFixT);
		return longPressInteractStyleCoreFixT;
	}

	public void UnPackTo(ILongPressInteractStyleCoreFixT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ILongPressInteractStyleCoreFix> Pack(FlatBufferBuilder builder, ILongPressInteractStyleCoreFixT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILongPressInteractStyleCoreFix(builder, _o.Type);
	}
}
