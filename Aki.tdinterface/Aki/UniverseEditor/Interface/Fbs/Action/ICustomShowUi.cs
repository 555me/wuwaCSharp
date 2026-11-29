using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICustomShowUi : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ICustomScreenTextSetting? TextSetting
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(ICustomScreenTextSetting).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool IsHideCircle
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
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

	public static ICustomShowUi GetRootAsICustomShowUi(ByteBuffer _bb)
	{
		return GetRootAsICustomShowUi(_bb, default);
	}

	public static ICustomShowUi GetRootAsICustomShowUi(ByteBuffer _bb, ICustomShowUi obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICustomShowUi __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICustomShowUi> CreateICustomShowUi(FlatBufferBuilder builder, Offset<ICustomScreenTextSetting> TextSettingOffset = default(Offset<ICustomScreenTextSetting>), bool IsHideCircle = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddTextSetting(builder, TextSettingOffset);
		AddNullMask(builder, NullMask);
		AddIsHideCircle(builder, IsHideCircle);
		return EndICustomShowUi(builder);
	}

	public static void StartICustomShowUi(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddTextSetting(FlatBufferBuilder builder, Offset<ICustomScreenTextSetting> textSettingOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, textSettingOffset.Value, 0);
	}

	public static void AddIsHideCircle(FlatBufferBuilder builder, bool isHideCircle)
	{
		builder.AddBool(1, isHideCircle, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<ICustomShowUi> EndICustomShowUi(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICustomShowUi>(builder.EndTable());
	}

	public ICustomShowUiT UnPack()
	{
		ICustomShowUiT customShowUiT = new ICustomShowUiT();
		UnPackTo(customShowUiT);
		return customShowUiT;
	}

	public void UnPackTo(ICustomShowUiT _o)
	{
		_o.TextSetting = (TextSetting.HasValue ? TextSetting.Value.UnPack() : null);
		_o.IsHideCircle = IsHideCircle;
		_o.NullMask = NullMask;
	}

	public static Offset<ICustomShowUi> Pack(FlatBufferBuilder builder, ICustomShowUiT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ICustomScreenTextSetting> textSettingOffset = ((_o.TextSetting == null) ? default(Offset<ICustomScreenTextSetting>) : ICustomScreenTextSetting.Pack(builder, _o.TextSetting));
		return CreateICustomShowUi(builder, textSettingOffset, _o.IsHideCircle, _o.NullMask);
	}
}
