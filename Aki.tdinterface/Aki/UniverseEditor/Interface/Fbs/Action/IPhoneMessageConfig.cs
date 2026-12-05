using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPhoneMessageConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsJumpToFirstOption
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPhoneMessageConfig GetRootAsIPhoneMessageConfig(ByteBuffer _bb)
	{
		return GetRootAsIPhoneMessageConfig(_bb, default);
	}

	public static IPhoneMessageConfig GetRootAsIPhoneMessageConfig(ByteBuffer _bb, IPhoneMessageConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPhoneMessageConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPhoneMessageConfig> CreateIPhoneMessageConfig(FlatBufferBuilder builder, bool IsJumpToFirstOption = false, byte NullMask = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddNullMask(builder, NullMask);
		AddIsJumpToFirstOption(builder, IsJumpToFirstOption);
		return EndIPhoneMessageConfig(builder);
	}

	public static void StartIPhoneMessageConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddIsJumpToFirstOption(FlatBufferBuilder builder, bool isJumpToFirstOption)
	{
		builder.AddBool(0, isJumpToFirstOption, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(1, nullMask, (byte)0);
	}

	public static Offset<IPhoneMessageConfig> EndIPhoneMessageConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPhoneMessageConfig>(builder.EndTable());
	}

	public IPhoneMessageConfigT UnPack()
	{
		IPhoneMessageConfigT phoneMessageConfigT = new IPhoneMessageConfigT();
		UnPackTo(phoneMessageConfigT);
		return phoneMessageConfigT;
	}

	public void UnPackTo(IPhoneMessageConfigT _o)
	{
		_o.IsJumpToFirstOption = IsJumpToFirstOption;
		_o.NullMask = NullMask;
	}

	public static Offset<IPhoneMessageConfig> Pack(FlatBufferBuilder builder, IPhoneMessageConfigT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPhoneMessageConfig(builder, _o.IsJumpToFirstOption, _o.NullMask);
	}
}
