using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISkyboxDistanceTrigger : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETriggerMode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETriggerMode.Distance;
			}
			return (ETriggerMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float Distance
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

	public static ISkyboxDistanceTrigger GetRootAsISkyboxDistanceTrigger(ByteBuffer _bb)
	{
		return GetRootAsISkyboxDistanceTrigger(_bb, default);
	}

	public static ISkyboxDistanceTrigger GetRootAsISkyboxDistanceTrigger(ByteBuffer _bb, ISkyboxDistanceTrigger obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISkyboxDistanceTrigger __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISkyboxDistanceTrigger> CreateISkyboxDistanceTrigger(FlatBufferBuilder builder, ETriggerMode Type = ETriggerMode.Distance, float Distance = 0f)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddDistance(builder, Distance);
		AddType(builder, Type);
		return EndISkyboxDistanceTrigger(builder);
	}

	public static void StartISkyboxDistanceTrigger(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ETriggerMode type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDistance(FlatBufferBuilder builder, float distance)
	{
		builder.AddFloat(1, distance, 0.0);
	}

	public static Offset<ISkyboxDistanceTrigger> EndISkyboxDistanceTrigger(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISkyboxDistanceTrigger>(builder.EndTable());
	}

	public ISkyboxDistanceTriggerT UnPack()
	{
		ISkyboxDistanceTriggerT skyboxDistanceTriggerT = new ISkyboxDistanceTriggerT();
		UnPackTo(skyboxDistanceTriggerT);
		return skyboxDistanceTriggerT;
	}

	public void UnPackTo(ISkyboxDistanceTriggerT _o)
	{
		_o.Type = Type;
		_o.Distance = Distance;
	}

	public static Offset<ISkyboxDistanceTrigger> Pack(FlatBufferBuilder builder, ISkyboxDistanceTriggerT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISkyboxDistanceTrigger(builder, _o.Type, _o.Distance);
	}
}
