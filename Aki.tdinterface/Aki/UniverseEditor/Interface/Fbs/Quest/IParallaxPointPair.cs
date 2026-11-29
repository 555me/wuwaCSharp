using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IParallaxPointPair : IFlatbufferObject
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IParallaxPointPair GetRootAsIParallaxPointPair(ByteBuffer _bb)
	{
		return GetRootAsIParallaxPointPair(_bb, default);
	}

	public static IParallaxPointPair GetRootAsIParallaxPointPair(ByteBuffer _bb, IParallaxPointPair obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IParallaxPointPair __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IParallaxPointPair> CreateIParallaxPointPair(FlatBufferBuilder builder, Offset<IVectorInfo> SourcePosOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> TargetPosOffset = default(Offset<IVectorInfo>), float ErrorRange = 0f, byte NullMask = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddErrorRange(builder, ErrorRange);
		AddTargetPos(builder, TargetPosOffset);
		AddSourcePos(builder, SourcePosOffset);
		AddNullMask(builder, NullMask);
		return EndIParallaxPointPair(builder);
	}

	public static void StartIParallaxPointPair(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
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

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IParallaxPointPair> EndIParallaxPointPair(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IParallaxPointPair>(builder.EndTable());
	}

	public IParallaxPointPairT UnPack()
	{
		IParallaxPointPairT parallaxPointPairT = new IParallaxPointPairT();
		UnPackTo(parallaxPointPairT);
		return parallaxPointPairT;
	}

	public void UnPackTo(IParallaxPointPairT _o)
	{
		_o.SourcePos = (SourcePos.HasValue ? SourcePos.Value.UnPack() : null);
		_o.TargetPos = (TargetPos.HasValue ? TargetPos.Value.UnPack() : null);
		_o.ErrorRange = ErrorRange;
		_o.NullMask = NullMask;
	}

	public static Offset<IParallaxPointPair> Pack(FlatBufferBuilder builder, IParallaxPointPairT _o)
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
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> sourcePosOffset = ((_o.SourcePos == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.SourcePos));
		Offset<IVectorInfo> targetPosOffset = ((_o.TargetPos == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.TargetPos));
		return CreateIParallaxPointPair(builder, sourcePosOffset, targetPosOffset, _o.ErrorRange, _o.NullMask);
	}
}
