using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INoiseRemovalSphereBoarder : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ENoiseRemovalBoarderShape Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ENoiseRemovalBoarderShape.Box;
			}
			return (ENoiseRemovalBoarderShape)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float Radius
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

	public static INoiseRemovalSphereBoarder GetRootAsINoiseRemovalSphereBoarder(ByteBuffer _bb)
	{
		return GetRootAsINoiseRemovalSphereBoarder(_bb, default);
	}

	public static INoiseRemovalSphereBoarder GetRootAsINoiseRemovalSphereBoarder(ByteBuffer _bb, INoiseRemovalSphereBoarder obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INoiseRemovalSphereBoarder __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<INoiseRemovalSphereBoarder> CreateINoiseRemovalSphereBoarder(FlatBufferBuilder builder, ENoiseRemovalBoarderShape Type = ENoiseRemovalBoarderShape.Box, float Radius = 0f)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRadius(builder, Radius);
		AddType(builder, Type);
		return EndINoiseRemovalSphereBoarder(builder);
	}

	public static void StartINoiseRemovalSphereBoarder(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ENoiseRemovalBoarderShape type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRadius(FlatBufferBuilder builder, float radius)
	{
		builder.AddFloat(1, radius, 0.0);
	}

	public static Offset<INoiseRemovalSphereBoarder> EndINoiseRemovalSphereBoarder(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INoiseRemovalSphereBoarder>(builder.EndTable());
	}

	public INoiseRemovalSphereBoarderT UnPack()
	{
		INoiseRemovalSphereBoarderT noiseRemovalSphereBoarderT = new INoiseRemovalSphereBoarderT();
		UnPackTo(noiseRemovalSphereBoarderT);
		return noiseRemovalSphereBoarderT;
	}

	public void UnPackTo(INoiseRemovalSphereBoarderT _o)
	{
		_o.Type = Type;
		_o.Radius = Radius;
	}

	public static Offset<INoiseRemovalSphereBoarder> Pack(FlatBufferBuilder builder, INoiseRemovalSphereBoarderT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateINoiseRemovalSphereBoarder(builder, _o.Type, _o.Radius);
	}
}
