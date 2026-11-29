using System;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAttachTimingLinkEffect : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string EffectPath
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IVectorInfo? StartPoint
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

	public IVectorInfo? EndPoint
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

	public static IAttachTimingLinkEffect GetRootAsIAttachTimingLinkEffect(ByteBuffer _bb)
	{
		return GetRootAsIAttachTimingLinkEffect(_bb, default);
	}

	public static IAttachTimingLinkEffect GetRootAsIAttachTimingLinkEffect(ByteBuffer _bb, IAttachTimingLinkEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAttachTimingLinkEffect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetEffectPathBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetEffectPathArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IAttachTimingLinkEffect> CreateIAttachTimingLinkEffect(FlatBufferBuilder builder, StringOffset EffectPathOffset = default(StringOffset), Offset<IVectorInfo> StartPointOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> EndPointOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddEndPoint(builder, EndPointOffset);
		AddStartPoint(builder, StartPointOffset);
		AddEffectPath(builder, EffectPathOffset);
		return EndIAttachTimingLinkEffect(builder);
	}

	public static void StartIAttachTimingLinkEffect(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddEffectPath(FlatBufferBuilder builder, StringOffset effectPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, effectPathOffset.Value, 0);
	}

	public static void AddStartPoint(FlatBufferBuilder builder, Offset<IVectorInfo> startPointOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, startPointOffset.Value, 0);
	}

	public static void AddEndPoint(FlatBufferBuilder builder, Offset<IVectorInfo> endPointOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, endPointOffset.Value, 0);
	}

	public static Offset<IAttachTimingLinkEffect> EndIAttachTimingLinkEffect(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAttachTimingLinkEffect>(builder.EndTable());
	}

	public IAttachTimingLinkEffectT UnPack()
	{
		IAttachTimingLinkEffectT attachTimingLinkEffectT = new IAttachTimingLinkEffectT();
		UnPackTo(attachTimingLinkEffectT);
		return attachTimingLinkEffectT;
	}

	public void UnPackTo(IAttachTimingLinkEffectT _o)
	{
		_o.EffectPath = EffectPath;
		_o.StartPoint = (StartPoint.HasValue ? StartPoint.Value.UnPack() : null);
		_o.EndPoint = (EndPoint.HasValue ? EndPoint.Value.UnPack() : null);
	}

	public static Offset<IAttachTimingLinkEffect> Pack(FlatBufferBuilder builder, IAttachTimingLinkEffectT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset effectPathOffset = ((_o.EffectPath == null) ? default(StringOffset) : builder.CreateString(_o.EffectPath));
		Offset<IVectorInfo> startPointOffset = ((_o.StartPoint == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.StartPoint));
		Offset<IVectorInfo> endPointOffset = ((_o.EndPoint == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.EndPoint));
		return CreateIAttachTimingLinkEffect(builder, effectPathOffset, startPointOffset, endPointOffset);
	}
}
