using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INpcSpecialMarkTrafficLight : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESpecialNpcMarkType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESpecialNpcMarkType.TrafficLight;
			}
			return (ESpecialNpcMarkType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static INpcSpecialMarkTrafficLight GetRootAsINpcSpecialMarkTrafficLight(ByteBuffer _bb)
	{
		return GetRootAsINpcSpecialMarkTrafficLight(_bb, default);
	}

	public static INpcSpecialMarkTrafficLight GetRootAsINpcSpecialMarkTrafficLight(ByteBuffer _bb, INpcSpecialMarkTrafficLight obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcSpecialMarkTrafficLight __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<INpcSpecialMarkTrafficLight> CreateINpcSpecialMarkTrafficLight(FlatBufferBuilder builder, ESpecialNpcMarkType Type = ESpecialNpcMarkType.TrafficLight)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndINpcSpecialMarkTrafficLight(builder);
	}

	public static void StartINpcSpecialMarkTrafficLight(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESpecialNpcMarkType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<INpcSpecialMarkTrafficLight> EndINpcSpecialMarkTrafficLight(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcSpecialMarkTrafficLight>(builder.EndTable());
	}

	public INpcSpecialMarkTrafficLightT UnPack()
	{
		INpcSpecialMarkTrafficLightT npcSpecialMarkTrafficLightT = new INpcSpecialMarkTrafficLightT();
		UnPackTo(npcSpecialMarkTrafficLightT);
		return npcSpecialMarkTrafficLightT;
	}

	public void UnPackTo(INpcSpecialMarkTrafficLightT _o)
	{
		_o.Type = Type;
	}

	public static Offset<INpcSpecialMarkTrafficLight> Pack(FlatBufferBuilder builder, INpcSpecialMarkTrafficLightT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateINpcSpecialMarkTrafficLight(builder, _o.Type);
	}
}
