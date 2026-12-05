using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPointAttachTarget : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAttachType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAttachType.Actor;
			}
			return (EAttachType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? RelativePoint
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

	public static IPointAttachTarget GetRootAsIPointAttachTarget(ByteBuffer _bb)
	{
		return GetRootAsIPointAttachTarget(_bb, default);
	}

	public static IPointAttachTarget GetRootAsIPointAttachTarget(ByteBuffer _bb, IPointAttachTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPointAttachTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPointAttachTarget> CreateIPointAttachTarget(FlatBufferBuilder builder, EAttachType Type = EAttachType.Actor, Offset<IVectorInfo> RelativePointOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRelativePoint(builder, RelativePointOffset);
		AddType(builder, Type);
		return EndIPointAttachTarget(builder);
	}

	public static void StartIPointAttachTarget(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EAttachType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRelativePoint(FlatBufferBuilder builder, Offset<IVectorInfo> relativePointOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, relativePointOffset.Value, 0);
	}

	public static Offset<IPointAttachTarget> EndIPointAttachTarget(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPointAttachTarget>(builder.EndTable());
	}

	public IPointAttachTargetT UnPack()
	{
		IPointAttachTargetT pointAttachTargetT = new IPointAttachTargetT();
		UnPackTo(pointAttachTargetT);
		return pointAttachTargetT;
	}

	public void UnPackTo(IPointAttachTargetT _o)
	{
		_o.Type = Type;
		_o.RelativePoint = (RelativePoint.HasValue ? RelativePoint.Value.UnPack() : null);
	}

	public static Offset<IPointAttachTarget> Pack(FlatBufferBuilder builder, IPointAttachTargetT _o)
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
		Offset<IVectorInfo> relativePointOffset = ((_o.RelativePoint == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.RelativePoint));
		return CreateIPointAttachTarget(builder, _o.Type, relativePointOffset);
	}
}
