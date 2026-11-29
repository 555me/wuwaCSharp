using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IConstantCameraShake : IFlatbufferObject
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

	public static IConstantCameraShake GetRootAsIConstantCameraShake(ByteBuffer _bb)
	{
		return GetRootAsIConstantCameraShake(_bb, default);
	}

	public static IConstantCameraShake GetRootAsIConstantCameraShake(ByteBuffer _bb, IConstantCameraShake obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IConstantCameraShake __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IConstantCameraShake> CreateIConstantCameraShake(FlatBufferBuilder builder, ECameraShakeType Type = ECameraShakeType.Constant)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIConstantCameraShake(builder);
	}

	public static void StartIConstantCameraShake(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ECameraShakeType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IConstantCameraShake> EndIConstantCameraShake(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IConstantCameraShake>(builder.EndTable());
	}

	public IConstantCameraShakeT UnPack()
	{
		IConstantCameraShakeT constantCameraShakeT = new IConstantCameraShakeT();
		UnPackTo(constantCameraShakeT);
		return constantCameraShakeT;
	}

	public void UnPackTo(IConstantCameraShakeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IConstantCameraShake> Pack(FlatBufferBuilder builder, IConstantCameraShakeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIConstantCameraShake(builder, _o.Type);
	}
}
