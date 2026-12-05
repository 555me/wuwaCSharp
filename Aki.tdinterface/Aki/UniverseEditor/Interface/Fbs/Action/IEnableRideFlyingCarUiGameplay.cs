using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnableRideFlyingCarUiGameplay : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EToggleRideFlyingCarUiGameplayType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EToggleRideFlyingCarUiGameplayType.Enable;
			}
			return (EToggleRideFlyingCarUiGameplayType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int FirstPersonCameraTag
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ThirdPersonCameraTag
	{
		get
		{
			int num = __p.__offset(8);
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
			int num = __p.__offset(10);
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

	public static IEnableRideFlyingCarUiGameplay GetRootAsIEnableRideFlyingCarUiGameplay(ByteBuffer _bb)
	{
		return GetRootAsIEnableRideFlyingCarUiGameplay(_bb, default);
	}

	public static IEnableRideFlyingCarUiGameplay GetRootAsIEnableRideFlyingCarUiGameplay(ByteBuffer _bb, IEnableRideFlyingCarUiGameplay obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnableRideFlyingCarUiGameplay __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEnableRideFlyingCarUiGameplay> CreateIEnableRideFlyingCarUiGameplay(FlatBufferBuilder builder, EToggleRideFlyingCarUiGameplayType Type = EToggleRideFlyingCarUiGameplayType.Enable, int FirstPersonCameraTag = 0, int ThirdPersonCameraTag = 0, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddThirdPersonCameraTag(builder, ThirdPersonCameraTag);
		AddFirstPersonCameraTag(builder, FirstPersonCameraTag);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIEnableRideFlyingCarUiGameplay(builder);
	}

	public static void StartIEnableRideFlyingCarUiGameplay(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EToggleRideFlyingCarUiGameplayType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddFirstPersonCameraTag(FlatBufferBuilder builder, int firstPersonCameraTag)
	{
		builder.AddInt(1, firstPersonCameraTag, 0);
	}

	public static void AddThirdPersonCameraTag(FlatBufferBuilder builder, int thirdPersonCameraTag)
	{
		builder.AddInt(2, thirdPersonCameraTag, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IEnableRideFlyingCarUiGameplay> EndIEnableRideFlyingCarUiGameplay(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnableRideFlyingCarUiGameplay>(builder.EndTable());
	}

	public IEnableRideFlyingCarUiGameplayT UnPack()
	{
		IEnableRideFlyingCarUiGameplayT enableRideFlyingCarUiGameplayT = new IEnableRideFlyingCarUiGameplayT();
		UnPackTo(enableRideFlyingCarUiGameplayT);
		return enableRideFlyingCarUiGameplayT;
	}

	public void UnPackTo(IEnableRideFlyingCarUiGameplayT _o)
	{
		_o.Type = Type;
		_o.FirstPersonCameraTag = FirstPersonCameraTag;
		_o.ThirdPersonCameraTag = ThirdPersonCameraTag;
		_o.NullMask = NullMask;
	}

	public static Offset<IEnableRideFlyingCarUiGameplay> Pack(FlatBufferBuilder builder, IEnableRideFlyingCarUiGameplayT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEnableRideFlyingCarUiGameplay(builder, _o.Type, _o.FirstPersonCameraTag, _o.ThirdPersonCameraTag, _o.NullMask);
	}
}
