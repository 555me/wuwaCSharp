using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILongPressInteractStyleSwordRider : IFlatbufferObject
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

	public static ILongPressInteractStyleSwordRider GetRootAsILongPressInteractStyleSwordRider(ByteBuffer _bb)
	{
		return GetRootAsILongPressInteractStyleSwordRider(_bb, default);
	}

	public static ILongPressInteractStyleSwordRider GetRootAsILongPressInteractStyleSwordRider(ByteBuffer _bb, ILongPressInteractStyleSwordRider obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILongPressInteractStyleSwordRider __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILongPressInteractStyleSwordRider> CreateILongPressInteractStyleSwordRider(FlatBufferBuilder builder, ELongPressInteractStyle Type = ELongPressInteractStyle.Default)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndILongPressInteractStyleSwordRider(builder);
	}

	public static void StartILongPressInteractStyleSwordRider(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ELongPressInteractStyle type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ILongPressInteractStyleSwordRider> EndILongPressInteractStyleSwordRider(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILongPressInteractStyleSwordRider>(builder.EndTable());
	}

	public ILongPressInteractStyleSwordRiderT UnPack()
	{
		ILongPressInteractStyleSwordRiderT longPressInteractStyleSwordRiderT = new ILongPressInteractStyleSwordRiderT();
		UnPackTo(longPressInteractStyleSwordRiderT);
		return longPressInteractStyleSwordRiderT;
	}

	public void UnPackTo(ILongPressInteractStyleSwordRiderT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ILongPressInteractStyleSwordRider> Pack(FlatBufferBuilder builder, ILongPressInteractStyleSwordRiderT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILongPressInteractStyleSwordRider(builder, _o.Type);
	}
}
