using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITeleportTransitionWithFadeInScreen : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETeleportTransitionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETeleportTransitionType.PlayMp4;
			}
			return (ETeleportTransitionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EFadeInScreenShowType ScreenType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EFadeInScreenShowType.White;
			}
			return (EFadeInScreenShowType)__p.bb.Get(num + __p.bb_pos);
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

	public static ITeleportTransitionWithFadeInScreen GetRootAsITeleportTransitionWithFadeInScreen(ByteBuffer _bb)
	{
		return GetRootAsITeleportTransitionWithFadeInScreen(_bb, default);
	}

	public static ITeleportTransitionWithFadeInScreen GetRootAsITeleportTransitionWithFadeInScreen(ByteBuffer _bb, ITeleportTransitionWithFadeInScreen obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITeleportTransitionWithFadeInScreen __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITeleportTransitionWithFadeInScreen> CreateITeleportTransitionWithFadeInScreen(FlatBufferBuilder builder, ETeleportTransitionType Type = ETeleportTransitionType.PlayMp4, EFadeInScreenShowType ScreenType = EFadeInScreenShowType.White, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddNullMask(builder, NullMask);
		AddScreenType(builder, ScreenType);
		AddType(builder, Type);
		return EndITeleportTransitionWithFadeInScreen(builder);
	}

	public static void StartITeleportTransitionWithFadeInScreen(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ETeleportTransitionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddScreenType(FlatBufferBuilder builder, EFadeInScreenShowType screenType)
	{
		builder.AddByte(1, (byte)screenType, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<ITeleportTransitionWithFadeInScreen> EndITeleportTransitionWithFadeInScreen(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITeleportTransitionWithFadeInScreen>(builder.EndTable());
	}

	public ITeleportTransitionWithFadeInScreenT UnPack()
	{
		ITeleportTransitionWithFadeInScreenT teleportTransitionWithFadeInScreenT = new ITeleportTransitionWithFadeInScreenT();
		UnPackTo(teleportTransitionWithFadeInScreenT);
		return teleportTransitionWithFadeInScreenT;
	}

	public void UnPackTo(ITeleportTransitionWithFadeInScreenT _o)
	{
		_o.Type = Type;
		_o.ScreenType = ScreenType;
		_o.NullMask = NullMask;
	}

	public static Offset<ITeleportTransitionWithFadeInScreen> Pack(FlatBufferBuilder builder, ITeleportTransitionWithFadeInScreenT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITeleportTransitionWithFadeInScreen(builder, _o.Type, _o.ScreenType, _o.NullMask);
	}
}
