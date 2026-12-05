using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IUniformMotion : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMoveMotion Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMoveMotion.UniformMotion;
			}
			return (EMoveMotion)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float Time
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IUniformMotion GetRootAsIUniformMotion(ByteBuffer _bb)
	{
		return GetRootAsIUniformMotion(_bb, default);
	}

	public static IUniformMotion GetRootAsIUniformMotion(ByteBuffer _bb, IUniformMotion obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IUniformMotion __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IUniformMotion> CreateIUniformMotion(FlatBufferBuilder builder, EMoveMotion Type = EMoveMotion.UniformMotion, float Time = 0f)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTime(builder, Time);
		AddType(builder, Type);
		return EndIUniformMotion(builder);
	}

	public static void StartIUniformMotion(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EMoveMotion type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTime(FlatBufferBuilder builder, float time)
	{
		builder.AddFloat(1, time, 0.0);
	}

	public static Offset<IUniformMotion> EndIUniformMotion(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IUniformMotion>(builder.EndTable());
	}

	public IUniformMotionT UnPack()
	{
		IUniformMotionT uniformMotionT = new IUniformMotionT();
		UnPackTo(uniformMotionT);
		return uniformMotionT;
	}

	public void UnPackTo(IUniformMotionT _o)
	{
		_o.Type = Type;
		_o.Time = Time;
	}

	public static Offset<IUniformMotion> Pack(FlatBufferBuilder builder, IUniformMotionT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIUniformMotion(builder, _o.Type, _o.Time);
	}
}
