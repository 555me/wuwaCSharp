using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IHardBattleModeSetting : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool CanOpenHardBattleMode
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

	public static IHardBattleModeSetting GetRootAsIHardBattleModeSetting(ByteBuffer _bb)
	{
		return GetRootAsIHardBattleModeSetting(_bb, default);
	}

	public static IHardBattleModeSetting GetRootAsIHardBattleModeSetting(ByteBuffer _bb, IHardBattleModeSetting obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHardBattleModeSetting __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHardBattleModeSetting> CreateIHardBattleModeSetting(FlatBufferBuilder builder, bool CanOpenHardBattleMode = false, byte NullMask = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddNullMask(builder, NullMask);
		AddCanOpenHardBattleMode(builder, CanOpenHardBattleMode);
		return EndIHardBattleModeSetting(builder);
	}

	public static void StartIHardBattleModeSetting(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddCanOpenHardBattleMode(FlatBufferBuilder builder, bool canOpenHardBattleMode)
	{
		builder.AddBool(0, canOpenHardBattleMode, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(1, nullMask, (byte)0);
	}

	public static Offset<IHardBattleModeSetting> EndIHardBattleModeSetting(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHardBattleModeSetting>(builder.EndTable());
	}

	public IHardBattleModeSettingT UnPack()
	{
		IHardBattleModeSettingT hardBattleModeSettingT = new IHardBattleModeSettingT();
		UnPackTo(hardBattleModeSettingT);
		return hardBattleModeSettingT;
	}

	public void UnPackTo(IHardBattleModeSettingT _o)
	{
		_o.CanOpenHardBattleMode = CanOpenHardBattleMode;
		_o.NullMask = NullMask;
	}

	public static Offset<IHardBattleModeSetting> Pack(FlatBufferBuilder builder, IHardBattleModeSettingT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIHardBattleModeSetting(builder, _o.CanOpenHardBattleMode, _o.NullMask);
	}
}
