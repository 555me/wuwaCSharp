using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IHeadStyleWeakSignal : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EHeadStyle Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EHeadStyle.Normal;
			}
			return (EHeadStyle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IHeadStyleWeakSignal GetRootAsIHeadStyleWeakSignal(ByteBuffer _bb)
	{
		return GetRootAsIHeadStyleWeakSignal(_bb, default);
	}

	public static IHeadStyleWeakSignal GetRootAsIHeadStyleWeakSignal(ByteBuffer _bb, IHeadStyleWeakSignal obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHeadStyleWeakSignal __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHeadStyleWeakSignal> CreateIHeadStyleWeakSignal(FlatBufferBuilder builder, EHeadStyle Type = EHeadStyle.Normal)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIHeadStyleWeakSignal(builder);
	}

	public static void StartIHeadStyleWeakSignal(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EHeadStyle type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IHeadStyleWeakSignal> EndIHeadStyleWeakSignal(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHeadStyleWeakSignal>(builder.EndTable());
	}

	public IHeadStyleWeakSignalT UnPack()
	{
		IHeadStyleWeakSignalT headStyleWeakSignalT = new IHeadStyleWeakSignalT();
		UnPackTo(headStyleWeakSignalT);
		return headStyleWeakSignalT;
	}

	public void UnPackTo(IHeadStyleWeakSignalT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IHeadStyleWeakSignal> Pack(FlatBufferBuilder builder, IHeadStyleWeakSignalT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIHeadStyleWeakSignal(builder, _o.Type);
	}
}
