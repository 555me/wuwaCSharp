using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFollowTrackToFoundation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFollowTrackEndType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFollowTrackEndType.ToStart;
			}
			return (EFollowTrackEndType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int FoundationId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IVectorInfo? FinalOffset
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IFollowTrackToFoundation GetRootAsIFollowTrackToFoundation(ByteBuffer _bb)
	{
		return GetRootAsIFollowTrackToFoundation(_bb, default);
	}

	public static IFollowTrackToFoundation GetRootAsIFollowTrackToFoundation(ByteBuffer _bb, IFollowTrackToFoundation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFollowTrackToFoundation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFollowTrackToFoundation> CreateIFollowTrackToFoundation(FlatBufferBuilder builder, EFollowTrackEndType Type = EFollowTrackEndType.ToStart, int FoundationId = 0, Offset<IVectorInfo> FinalOffsetOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddFinalOffset(builder, FinalOffsetOffset);
		AddFoundationId(builder, FoundationId);
		AddType(builder, Type);
		return EndIFollowTrackToFoundation(builder);
	}

	public static void StartIFollowTrackToFoundation(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EFollowTrackEndType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddFoundationId(FlatBufferBuilder builder, int foundationId)
	{
		builder.AddInt(1, foundationId, 0);
	}

	public static void AddFinalOffset(FlatBufferBuilder builder, Offset<IVectorInfo> finalOffsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, finalOffsetOffset.Value, 0);
	}

	public static Offset<IFollowTrackToFoundation> EndIFollowTrackToFoundation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFollowTrackToFoundation>(builder.EndTable());
	}

	public IFollowTrackToFoundationT UnPack()
	{
		IFollowTrackToFoundationT followTrackToFoundationT = new IFollowTrackToFoundationT();
		UnPackTo(followTrackToFoundationT);
		return followTrackToFoundationT;
	}

	public void UnPackTo(IFollowTrackToFoundationT _o)
	{
		_o.Type = Type;
		_o.FoundationId = FoundationId;
		_o.FinalOffset = (FinalOffset.HasValue ? FinalOffset.Value.UnPack() : null);
	}

	public static Offset<IFollowTrackToFoundation> Pack(FlatBufferBuilder builder, IFollowTrackToFoundationT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> finalOffsetOffset = ((_o.FinalOffset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.FinalOffset));
		return CreateIFollowTrackToFoundation(builder, _o.Type, _o.FoundationId, finalOffsetOffset);
	}
}
