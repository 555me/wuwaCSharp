using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITimeLimitOptionGroupBaseStyle : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETimeLimitOptionGroupStyle Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETimeLimitOptionGroupStyle.Default;
			}
			return (ETimeLimitOptionGroupStyle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITimeLimitOptionGroupBaseStyle GetRootAsITimeLimitOptionGroupBaseStyle(ByteBuffer _bb)
	{
		return GetRootAsITimeLimitOptionGroupBaseStyle(_bb, default);
	}

	public static ITimeLimitOptionGroupBaseStyle GetRootAsITimeLimitOptionGroupBaseStyle(ByteBuffer _bb, ITimeLimitOptionGroupBaseStyle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITimeLimitOptionGroupBaseStyle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITimeLimitOptionGroupBaseStyle> CreateITimeLimitOptionGroupBaseStyle(FlatBufferBuilder builder, ETimeLimitOptionGroupStyle Type = ETimeLimitOptionGroupStyle.Default)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITimeLimitOptionGroupBaseStyle(builder);
	}

	public static void StartITimeLimitOptionGroupBaseStyle(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETimeLimitOptionGroupStyle type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITimeLimitOptionGroupBaseStyle> EndITimeLimitOptionGroupBaseStyle(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITimeLimitOptionGroupBaseStyle>(builder.EndTable());
	}

	public ITimeLimitOptionGroupBaseStyleT UnPack()
	{
		ITimeLimitOptionGroupBaseStyleT timeLimitOptionGroupBaseStyleT = new ITimeLimitOptionGroupBaseStyleT();
		UnPackTo(timeLimitOptionGroupBaseStyleT);
		return timeLimitOptionGroupBaseStyleT;
	}

	public void UnPackTo(ITimeLimitOptionGroupBaseStyleT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITimeLimitOptionGroupBaseStyle> Pack(FlatBufferBuilder builder, ITimeLimitOptionGroupBaseStyleT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITimeLimitOptionGroupBaseStyle(builder, _o.Type);
	}
}
