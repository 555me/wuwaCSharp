using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISpringComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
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

	public bool IsNormalSpring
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

	public bool IsHitNormalSpring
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

	public ISettingSpringDir? SettingDir
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(ISettingSpringDir).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int SpringPow
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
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

	public static ISpringComponent GetRootAsISpringComponent(ByteBuffer _bb)
	{
		return GetRootAsISpringComponent(_bb, default);
	}

	public static ISpringComponent GetRootAsISpringComponent(ByteBuffer _bb, ISpringComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISpringComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISpringComponent> CreateISpringComponent(FlatBufferBuilder builder, bool Disabled = false, bool IsNormalSpring = false, bool IsHitNormalSpring = false, Offset<ISettingSpringDir> SettingDirOffset = default(Offset<ISettingSpringDir>), int SpringPow = 0, byte NullMask = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddSpringPow(builder, SpringPow);
		AddSettingDir(builder, SettingDirOffset);
		AddNullMask(builder, NullMask);
		AddIsHitNormalSpring(builder, IsHitNormalSpring);
		AddIsNormalSpring(builder, IsNormalSpring);
		AddDisabled(builder, Disabled);
		return EndISpringComponent(builder);
	}

	public static void StartISpringComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddIsNormalSpring(FlatBufferBuilder builder, bool isNormalSpring)
	{
		builder.AddBool(1, isNormalSpring, false);
	}

	public static void AddIsHitNormalSpring(FlatBufferBuilder builder, bool isHitNormalSpring)
	{
		builder.AddBool(2, isHitNormalSpring, false);
	}

	public static void AddSettingDir(FlatBufferBuilder builder, Offset<ISettingSpringDir> settingDirOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, settingDirOffset.Value, 0);
	}

	public static void AddSpringPow(FlatBufferBuilder builder, int springPow)
	{
		builder.AddInt(4, springPow, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<ISpringComponent> EndISpringComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISpringComponent>(builder.EndTable());
	}

	public ISpringComponentT UnPack()
	{
		ISpringComponentT springComponentT = new ISpringComponentT();
		UnPackTo(springComponentT);
		return springComponentT;
	}

	public void UnPackTo(ISpringComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.IsNormalSpring = IsNormalSpring;
		_o.IsHitNormalSpring = IsHitNormalSpring;
		_o.SettingDir = (SettingDir.HasValue ? SettingDir.Value.UnPack() : null);
		_o.SpringPow = SpringPow;
		_o.NullMask = NullMask;
	}

	public static Offset<ISpringComponent> Pack(FlatBufferBuilder builder, ISpringComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ISettingSpringDir> settingDirOffset = ((_o.SettingDir == null) ? default(Offset<ISettingSpringDir>) : ISettingSpringDir.Pack(builder, _o.SettingDir));
		return CreateISpringComponent(builder, _o.Disabled, _o.IsNormalSpring, _o.IsHitNormalSpring, settingDirOffset, _o.SpringPow, _o.NullMask);
	}
}
