using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICameraLockTargetBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECameraLockTargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECameraLockTargetType.TargetPosition;
			}
			return (ECameraLockTargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICameraLockTargetBase GetRootAsICameraLockTargetBase(ByteBuffer _bb)
	{
		return GetRootAsICameraLockTargetBase(_bb, default);
	}

	public static ICameraLockTargetBase GetRootAsICameraLockTargetBase(ByteBuffer _bb, ICameraLockTargetBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICameraLockTargetBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICameraLockTargetBase> CreateICameraLockTargetBase(FlatBufferBuilder builder, ECameraLockTargetType Type = ECameraLockTargetType.TargetPosition)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndICameraLockTargetBase(builder);
	}

	public static void StartICameraLockTargetBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ECameraLockTargetType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ICameraLockTargetBase> EndICameraLockTargetBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICameraLockTargetBase>(builder.EndTable());
	}

	public ICameraLockTargetBaseT UnPack()
	{
		ICameraLockTargetBaseT cameraLockTargetBaseT = new ICameraLockTargetBaseT();
		UnPackTo(cameraLockTargetBaseT);
		return cameraLockTargetBaseT;
	}

	public void UnPackTo(ICameraLockTargetBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ICameraLockTargetBase> Pack(FlatBufferBuilder builder, ICameraLockTargetBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICameraLockTargetBase(builder, _o.Type);
	}
}
