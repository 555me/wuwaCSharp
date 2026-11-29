using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICameraLockTargetPosition : IFlatbufferObject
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

	public IVectorInfo? Pos
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICameraLockTargetPosition GetRootAsICameraLockTargetPosition(ByteBuffer _bb)
	{
		return GetRootAsICameraLockTargetPosition(_bb, default);
	}

	public static ICameraLockTargetPosition GetRootAsICameraLockTargetPosition(ByteBuffer _bb, ICameraLockTargetPosition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICameraLockTargetPosition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICameraLockTargetPosition> CreateICameraLockTargetPosition(FlatBufferBuilder builder, ECameraLockTargetType Type = ECameraLockTargetType.TargetPosition, Offset<IVectorInfo> PosOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPos(builder, PosOffset);
		AddType(builder, Type);
		return EndICameraLockTargetPosition(builder);
	}

	public static void StartICameraLockTargetPosition(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECameraLockTargetType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPos(FlatBufferBuilder builder, Offset<IVectorInfo> posOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, posOffset.Value, 0);
	}

	public static Offset<ICameraLockTargetPosition> EndICameraLockTargetPosition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICameraLockTargetPosition>(builder.EndTable());
	}

	public ICameraLockTargetPositionT UnPack()
	{
		ICameraLockTargetPositionT cameraLockTargetPositionT = new ICameraLockTargetPositionT();
		UnPackTo(cameraLockTargetPositionT);
		return cameraLockTargetPositionT;
	}

	public void UnPackTo(ICameraLockTargetPositionT _o)
	{
		_o.Type = Type;
		_o.Pos = (Pos.HasValue ? Pos.Value.UnPack() : null);
	}

	public static Offset<ICameraLockTargetPosition> Pack(FlatBufferBuilder builder, ICameraLockTargetPositionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> posOffset = ((_o.Pos == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Pos));
		return CreateICameraLockTargetPosition(builder, _o.Type, posOffset);
	}
}
