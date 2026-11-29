using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILongPressInteractStyleConfig : IFlatbufferObject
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

	public static ILongPressInteractStyleConfig GetRootAsILongPressInteractStyleConfig(ByteBuffer _bb)
	{
		return GetRootAsILongPressInteractStyleConfig(_bb, default);
	}

	public static ILongPressInteractStyleConfig GetRootAsILongPressInteractStyleConfig(ByteBuffer _bb, ILongPressInteractStyleConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILongPressInteractStyleConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILongPressInteractStyleConfig> CreateILongPressInteractStyleConfig(FlatBufferBuilder builder, ELongPressInteractStyle Type = ELongPressInteractStyle.Default)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndILongPressInteractStyleConfig(builder);
	}

	public static void StartILongPressInteractStyleConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ELongPressInteractStyle type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ILongPressInteractStyleConfig> EndILongPressInteractStyleConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILongPressInteractStyleConfig>(builder.EndTable());
	}

	public ILongPressInteractStyleConfigT UnPack()
	{
		ILongPressInteractStyleConfigT longPressInteractStyleConfigT = new ILongPressInteractStyleConfigT();
		UnPackTo(longPressInteractStyleConfigT);
		return longPressInteractStyleConfigT;
	}

	public void UnPackTo(ILongPressInteractStyleConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ILongPressInteractStyleConfig> Pack(FlatBufferBuilder builder, ILongPressInteractStyleConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILongPressInteractStyleConfig(builder, _o.Type);
	}
}
