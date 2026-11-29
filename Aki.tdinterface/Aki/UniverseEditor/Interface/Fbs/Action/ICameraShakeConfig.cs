using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICameraShakeConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECameraShakeType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECameraShakeType.Constant;
			}
			return (ECameraShakeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICameraShakeConfig GetRootAsICameraShakeConfig(ByteBuffer _bb)
	{
		return GetRootAsICameraShakeConfig(_bb, default);
	}

	public static ICameraShakeConfig GetRootAsICameraShakeConfig(ByteBuffer _bb, ICameraShakeConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICameraShakeConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICameraShakeConfig> CreateICameraShakeConfig(FlatBufferBuilder builder, ECameraShakeType Type = ECameraShakeType.Constant)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndICameraShakeConfig(builder);
	}

	public static void StartICameraShakeConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ECameraShakeType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ICameraShakeConfig> EndICameraShakeConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICameraShakeConfig>(builder.EndTable());
	}

	public ICameraShakeConfigT UnPack()
	{
		ICameraShakeConfigT cameraShakeConfigT = new ICameraShakeConfigT();
		UnPackTo(cameraShakeConfigT);
		return cameraShakeConfigT;
	}

	public void UnPackTo(ICameraShakeConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ICameraShakeConfig> Pack(FlatBufferBuilder builder, ICameraShakeConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICameraShakeConfig(builder, _o.Type);
	}
}
