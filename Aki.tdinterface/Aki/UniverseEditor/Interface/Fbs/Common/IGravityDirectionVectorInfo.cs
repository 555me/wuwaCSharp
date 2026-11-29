using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IGravityDirectionVectorInfo : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGravityDirectionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGravityDirectionType.SelfRotation;
			}
			return (EGravityDirectionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Direction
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

	public static IGravityDirectionVectorInfo GetRootAsIGravityDirectionVectorInfo(ByteBuffer _bb)
	{
		return GetRootAsIGravityDirectionVectorInfo(_bb, default);
	}

	public static IGravityDirectionVectorInfo GetRootAsIGravityDirectionVectorInfo(ByteBuffer _bb, IGravityDirectionVectorInfo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGravityDirectionVectorInfo __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGravityDirectionVectorInfo> CreateIGravityDirectionVectorInfo(FlatBufferBuilder builder, EGravityDirectionType Type = EGravityDirectionType.SelfRotation, Offset<IVectorInfo> DirectionOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddDirection(builder, DirectionOffset);
		AddType(builder, Type);
		return EndIGravityDirectionVectorInfo(builder);
	}

	public static void StartIGravityDirectionVectorInfo(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EGravityDirectionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDirection(FlatBufferBuilder builder, Offset<IVectorInfo> directionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, directionOffset.Value, 0);
	}

	public static Offset<IGravityDirectionVectorInfo> EndIGravityDirectionVectorInfo(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGravityDirectionVectorInfo>(builder.EndTable());
	}

	public IGravityDirectionVectorInfoT UnPack()
	{
		IGravityDirectionVectorInfoT gravityDirectionVectorInfoT = new IGravityDirectionVectorInfoT();
		UnPackTo(gravityDirectionVectorInfoT);
		return gravityDirectionVectorInfoT;
	}

	public void UnPackTo(IGravityDirectionVectorInfoT _o)
	{
		_o.Type = Type;
		_o.Direction = (Direction.HasValue ? Direction.Value.UnPack() : null);
	}

	public static Offset<IGravityDirectionVectorInfo> Pack(FlatBufferBuilder builder, IGravityDirectionVectorInfoT _o)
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
		Offset<IVectorInfo> directionOffset = ((_o.Direction == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Direction));
		return CreateIGravityDirectionVectorInfo(builder, _o.Type, directionOffset);
	}
}
