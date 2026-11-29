using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IOverrideCollisionChannel : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECollisionChannelPreset CollisionChannelPreset
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECollisionChannelPreset.CanBePassedThrough;
			}
			return (ECollisionChannelPreset)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float BlurResponseRadius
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

	public static IOverrideCollisionChannel GetRootAsIOverrideCollisionChannel(ByteBuffer _bb)
	{
		return GetRootAsIOverrideCollisionChannel(_bb, default);
	}

	public static IOverrideCollisionChannel GetRootAsIOverrideCollisionChannel(ByteBuffer _bb, IOverrideCollisionChannel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOverrideCollisionChannel __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IOverrideCollisionChannel> CreateIOverrideCollisionChannel(FlatBufferBuilder builder, ECollisionChannelPreset CollisionChannelPreset = ECollisionChannelPreset.CanBePassedThrough, float BlurResponseRadius = 0f, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddBlurResponseRadius(builder, BlurResponseRadius);
		AddNullMask(builder, NullMask);
		AddCollisionChannelPreset(builder, CollisionChannelPreset);
		return EndIOverrideCollisionChannel(builder);
	}

	public static void StartIOverrideCollisionChannel(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddCollisionChannelPreset(FlatBufferBuilder builder, ECollisionChannelPreset collisionChannelPreset)
	{
		builder.AddByte(0, (byte)collisionChannelPreset, (byte)0);
	}

	public static void AddBlurResponseRadius(FlatBufferBuilder builder, float blurResponseRadius)
	{
		builder.AddFloat(1, blurResponseRadius, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IOverrideCollisionChannel> EndIOverrideCollisionChannel(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOverrideCollisionChannel>(builder.EndTable());
	}

	public IOverrideCollisionChannelT UnPack()
	{
		IOverrideCollisionChannelT overrideCollisionChannelT = new IOverrideCollisionChannelT();
		UnPackTo(overrideCollisionChannelT);
		return overrideCollisionChannelT;
	}

	public void UnPackTo(IOverrideCollisionChannelT _o)
	{
		_o.CollisionChannelPreset = CollisionChannelPreset;
		_o.BlurResponseRadius = BlurResponseRadius;
		_o.NullMask = NullMask;
	}

	public static Offset<IOverrideCollisionChannel> Pack(FlatBufferBuilder builder, IOverrideCollisionChannelT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIOverrideCollisionChannel(builder, _o.CollisionChannelPreset, _o.BlurResponseRadius, _o.NullMask);
	}
}
