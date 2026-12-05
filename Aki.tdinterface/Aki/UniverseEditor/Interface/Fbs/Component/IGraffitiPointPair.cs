using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IGraffitiPointPair : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IVectorInfo? SourcePos
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? TargetPos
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

	public float ErrorRange
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IGraffitiPointPair GetRootAsIGraffitiPointPair(ByteBuffer _bb)
	{
		return GetRootAsIGraffitiPointPair(_bb, default);
	}

	public static IGraffitiPointPair GetRootAsIGraffitiPointPair(ByteBuffer _bb, IGraffitiPointPair obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGraffitiPointPair __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGraffitiPointPair> CreateIGraffitiPointPair(FlatBufferBuilder builder, Offset<IVectorInfo> SourcePosOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> TargetPosOffset = default(Offset<IVectorInfo>), float ErrorRange = 0f)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddErrorRange(builder, ErrorRange);
		AddTargetPos(builder, TargetPosOffset);
		AddSourcePos(builder, SourcePosOffset);
		return EndIGraffitiPointPair(builder);
	}

	public static void StartIGraffitiPointPair(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddSourcePos(FlatBufferBuilder builder, Offset<IVectorInfo> sourcePosOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, sourcePosOffset.Value, 0);
	}

	public static void AddTargetPos(FlatBufferBuilder builder, Offset<IVectorInfo> targetPosOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, targetPosOffset.Value, 0);
	}

	public static void AddErrorRange(FlatBufferBuilder builder, float errorRange)
	{
		builder.AddFloat(2, errorRange, 0.0);
	}

	public static Offset<IGraffitiPointPair> EndIGraffitiPointPair(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGraffitiPointPair>(builder.EndTable());
	}

	public IGraffitiPointPairT UnPack()
	{
		IGraffitiPointPairT graffitiPointPairT = new IGraffitiPointPairT();
		UnPackTo(graffitiPointPairT);
		return graffitiPointPairT;
	}

	public void UnPackTo(IGraffitiPointPairT _o)
	{
		_o.SourcePos = (SourcePos.HasValue ? SourcePos.Value.UnPack() : null);
		_o.TargetPos = (TargetPos.HasValue ? TargetPos.Value.UnPack() : null);
		_o.ErrorRange = ErrorRange;
	}

	public static Offset<IGraffitiPointPair> Pack(FlatBufferBuilder builder, IGraffitiPointPairT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> sourcePosOffset = ((_o.SourcePos == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.SourcePos));
		Offset<IVectorInfo> targetPosOffset = ((_o.TargetPos == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.TargetPos));
		return CreateIGraffitiPointPair(builder, sourcePosOffset, targetPosOffset, _o.ErrorRange);
	}
}
