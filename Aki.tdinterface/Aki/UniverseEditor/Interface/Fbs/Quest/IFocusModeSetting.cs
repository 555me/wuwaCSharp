using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IFocusModeSetting : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool CanOpenFocusMode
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

	public bool IsFocusModeInherit
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool CanAcceptInFocusMode
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsFocusModeWhiteList
	{
		get
		{
			int num = __p.__offset(10);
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
			int num = __p.__offset(12);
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

	public static IFocusModeSetting GetRootAsIFocusModeSetting(ByteBuffer _bb)
	{
		return GetRootAsIFocusModeSetting(_bb, default);
	}

	public static IFocusModeSetting GetRootAsIFocusModeSetting(ByteBuffer _bb, IFocusModeSetting obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFocusModeSetting __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFocusModeSetting> CreateIFocusModeSetting(FlatBufferBuilder builder, bool CanOpenFocusMode = false, bool IsFocusModeInherit = false, bool CanAcceptInFocusMode = false, bool IsFocusModeWhiteList = false, byte NullMask = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddNullMask(builder, NullMask);
		AddIsFocusModeWhiteList(builder, IsFocusModeWhiteList);
		AddCanAcceptInFocusMode(builder, CanAcceptInFocusMode);
		AddIsFocusModeInherit(builder, IsFocusModeInherit);
		AddCanOpenFocusMode(builder, CanOpenFocusMode);
		return EndIFocusModeSetting(builder);
	}

	public static void StartIFocusModeSetting(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddCanOpenFocusMode(FlatBufferBuilder builder, bool canOpenFocusMode)
	{
		builder.AddBool(0, canOpenFocusMode, false);
	}

	public static void AddIsFocusModeInherit(FlatBufferBuilder builder, bool isFocusModeInherit)
	{
		builder.AddBool(1, isFocusModeInherit, false);
	}

	public static void AddCanAcceptInFocusMode(FlatBufferBuilder builder, bool canAcceptInFocusMode)
	{
		builder.AddBool(2, canAcceptInFocusMode, false);
	}

	public static void AddIsFocusModeWhiteList(FlatBufferBuilder builder, bool isFocusModeWhiteList)
	{
		builder.AddBool(3, isFocusModeWhiteList, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IFocusModeSetting> EndIFocusModeSetting(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFocusModeSetting>(builder.EndTable());
	}

	public IFocusModeSettingT UnPack()
	{
		IFocusModeSettingT focusModeSettingT = new IFocusModeSettingT();
		UnPackTo(focusModeSettingT);
		return focusModeSettingT;
	}

	public void UnPackTo(IFocusModeSettingT _o)
	{
		_o.CanOpenFocusMode = CanOpenFocusMode;
		_o.IsFocusModeInherit = IsFocusModeInherit;
		_o.CanAcceptInFocusMode = CanAcceptInFocusMode;
		_o.IsFocusModeWhiteList = IsFocusModeWhiteList;
		_o.NullMask = NullMask;
	}

	public static Offset<IFocusModeSetting> Pack(FlatBufferBuilder builder, IFocusModeSettingT _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFocusModeSetting(builder, _o.CanOpenFocusMode, _o.IsFocusModeInherit, _o.CanAcceptInFocusMode, _o.IsFocusModeWhiteList, _o.NullMask);
	}
}
