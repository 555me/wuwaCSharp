using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISkyboxGlobalTrigger : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISkyboxGlobalTrigger GetRootAsISkyboxGlobalTrigger(ByteBuffer _bb)
	{
		return GetRootAsISkyboxGlobalTrigger(_bb, default);
	}

	public static ISkyboxGlobalTrigger GetRootAsISkyboxGlobalTrigger(ByteBuffer _bb, ISkyboxGlobalTrigger obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISkyboxGlobalTrigger __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISkyboxGlobalTrigger> CreateISkyboxGlobalTrigger(FlatBufferBuilder builder, ETriggerMode Type = ETriggerMode.Distance)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISkyboxGlobalTrigger(builder);
	}

	public static void StartISkyboxGlobalTrigger(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETriggerMode type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISkyboxGlobalTrigger> EndISkyboxGlobalTrigger(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISkyboxGlobalTrigger>(builder.EndTable());
	}

	public ISkyboxGlobalTriggerT UnPack()
	{
		ISkyboxGlobalTriggerT skyboxGlobalTriggerT = new ISkyboxGlobalTriggerT();
		UnPackTo(skyboxGlobalTriggerT);
		return skyboxGlobalTriggerT;
	}

	public void UnPackTo(ISkyboxGlobalTriggerT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISkyboxGlobalTrigger> Pack(FlatBufferBuilder builder, ISkyboxGlobalTriggerT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISkyboxGlobalTrigger(builder, _o.Type);
	}
}
