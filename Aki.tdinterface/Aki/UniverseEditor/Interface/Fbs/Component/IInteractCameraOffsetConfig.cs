using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IInteractCameraOffsetConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int CenterOffsetPercent
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public float OffsetZ
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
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

	public static IInteractCameraOffsetConfig GetRootAsIInteractCameraOffsetConfig(ByteBuffer _bb)
	{
		return GetRootAsIInteractCameraOffsetConfig(_bb, default);
	}

	public static IInteractCameraOffsetConfig GetRootAsIInteractCameraOffsetConfig(ByteBuffer _bb, IInteractCameraOffsetConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInteractCameraOffsetConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IInteractCameraOffsetConfig> CreateIInteractCameraOffsetConfig(FlatBufferBuilder builder, int CenterOffsetPercent = 0, float OffsetZ = 0f, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddOffsetZ(builder, OffsetZ);
		AddCenterOffsetPercent(builder, CenterOffsetPercent);
		AddNullMask(builder, NullMask);
		return EndIInteractCameraOffsetConfig(builder);
	}

	public static void StartIInteractCameraOffsetConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddCenterOffsetPercent(FlatBufferBuilder builder, int centerOffsetPercent)
	{
		builder.AddInt(0, centerOffsetPercent, 0);
	}

	public static void AddOffsetZ(FlatBufferBuilder builder, float offsetZ)
	{
		builder.AddFloat(1, offsetZ, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IInteractCameraOffsetConfig> EndIInteractCameraOffsetConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInteractCameraOffsetConfig>(builder.EndTable());
	}

	public IInteractCameraOffsetConfigT UnPack()
	{
		IInteractCameraOffsetConfigT interactCameraOffsetConfigT = new IInteractCameraOffsetConfigT();
		UnPackTo(interactCameraOffsetConfigT);
		return interactCameraOffsetConfigT;
	}

	public void UnPackTo(IInteractCameraOffsetConfigT _o)
	{
		_o.CenterOffsetPercent = CenterOffsetPercent;
		_o.OffsetZ = OffsetZ;
		_o.NullMask = NullMask;
	}

	public static Offset<IInteractCameraOffsetConfig> Pack(FlatBufferBuilder builder, IInteractCameraOffsetConfigT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIInteractCameraOffsetConfig(builder, _o.CenterOffsetPercent, _o.OffsetZ, _o.NullMask);
	}
}
