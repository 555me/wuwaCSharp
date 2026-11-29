using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEntityControlConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsControlPlayer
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

	public bool HideSkipButton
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

	public EEntityControlCameraMode CameraMode
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EEntityControlCameraMode.UseSequenceCamera;
			}
			return (EEntityControlCameraMode)__p.bb.Get(num + __p.bb_pos);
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

	public static IEntityControlConfig GetRootAsIEntityControlConfig(ByteBuffer _bb)
	{
		return GetRootAsIEntityControlConfig(_bb, default);
	}

	public static IEntityControlConfig GetRootAsIEntityControlConfig(ByteBuffer _bb, IEntityControlConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityControlConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEntityControlConfig> CreateIEntityControlConfig(FlatBufferBuilder builder, bool IsControlPlayer = false, bool HideSkipButton = false, EEntityControlCameraMode CameraMode = EEntityControlCameraMode.UseSequenceCamera, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddNullMask(builder, NullMask);
		AddCameraMode(builder, CameraMode);
		AddHideSkipButton(builder, HideSkipButton);
		AddIsControlPlayer(builder, IsControlPlayer);
		return EndIEntityControlConfig(builder);
	}

	public static void StartIEntityControlConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddIsControlPlayer(FlatBufferBuilder builder, bool isControlPlayer)
	{
		builder.AddBool(0, isControlPlayer, false);
	}

	public static void AddHideSkipButton(FlatBufferBuilder builder, bool hideSkipButton)
	{
		builder.AddBool(1, hideSkipButton, false);
	}

	public static void AddCameraMode(FlatBufferBuilder builder, EEntityControlCameraMode cameraMode)
	{
		builder.AddByte(2, (byte)cameraMode, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IEntityControlConfig> EndIEntityControlConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityControlConfig>(builder.EndTable());
	}

	public IEntityControlConfigT UnPack()
	{
		IEntityControlConfigT entityControlConfigT = new IEntityControlConfigT();
		UnPackTo(entityControlConfigT);
		return entityControlConfigT;
	}

	public void UnPackTo(IEntityControlConfigT _o)
	{
		_o.IsControlPlayer = IsControlPlayer;
		_o.HideSkipButton = HideSkipButton;
		_o.CameraMode = CameraMode;
		_o.NullMask = NullMask;
	}

	public static Offset<IEntityControlConfig> Pack(FlatBufferBuilder builder, IEntityControlConfigT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEntityControlConfig(builder, _o.IsControlPlayer, _o.HideSkipButton, _o.CameraMode, _o.NullMask);
	}
}
