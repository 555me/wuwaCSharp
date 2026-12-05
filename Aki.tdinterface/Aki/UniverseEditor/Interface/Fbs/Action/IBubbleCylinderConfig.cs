using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IBubbleCylinderConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float Radius
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float Height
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

	public static IBubbleCylinderConfig GetRootAsIBubbleCylinderConfig(ByteBuffer _bb)
	{
		return GetRootAsIBubbleCylinderConfig(_bb, default);
	}

	public static IBubbleCylinderConfig GetRootAsIBubbleCylinderConfig(ByteBuffer _bb, IBubbleCylinderConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBubbleCylinderConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBubbleCylinderConfig> CreateIBubbleCylinderConfig(FlatBufferBuilder builder, float Radius = 0f, float Height = 0f)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddHeight(builder, Height);
		AddRadius(builder, Radius);
		return EndIBubbleCylinderConfig(builder);
	}

	public static void StartIBubbleCylinderConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddRadius(FlatBufferBuilder builder, float radius)
	{
		builder.AddFloat(0, radius, 0.0);
	}

	public static void AddHeight(FlatBufferBuilder builder, float height)
	{
		builder.AddFloat(1, height, 0.0);
	}

	public static Offset<IBubbleCylinderConfig> EndIBubbleCylinderConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBubbleCylinderConfig>(builder.EndTable());
	}

	public IBubbleCylinderConfigT UnPack()
	{
		IBubbleCylinderConfigT bubbleCylinderConfigT = new IBubbleCylinderConfigT();
		UnPackTo(bubbleCylinderConfigT);
		return bubbleCylinderConfigT;
	}

	public void UnPackTo(IBubbleCylinderConfigT _o)
	{
		_o.Radius = Radius;
		_o.Height = Height;
	}

	public static Offset<IBubbleCylinderConfig> Pack(FlatBufferBuilder builder, IBubbleCylinderConfigT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBubbleCylinderConfig(builder, _o.Radius, _o.Height);
	}
}
