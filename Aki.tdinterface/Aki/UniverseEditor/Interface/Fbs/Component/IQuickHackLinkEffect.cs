using System;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IQuickHackLinkEffect : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string RequiredState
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

	public string EffectPath
	{
		get
		{
			int num = __p.__offset(6);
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
			int num = __p.__offset(8);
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
			int num = __p.__offset(10);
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

	public static IQuickHackLinkEffect GetRootAsIQuickHackLinkEffect(ByteBuffer _bb)
	{
		return GetRootAsIQuickHackLinkEffect(_bb, default);
	}

	public static IQuickHackLinkEffect GetRootAsIQuickHackLinkEffect(ByteBuffer _bb, IQuickHackLinkEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuickHackLinkEffect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetRequiredStateBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetRequiredStateArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetEffectPathBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetEffectPathArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IQuickHackLinkEffect> CreateIQuickHackLinkEffect(FlatBufferBuilder builder, StringOffset RequiredStateOffset = default(StringOffset), StringOffset EffectPathOffset = default(StringOffset), Offset<IVectorInfo> StartPointOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> EndPointOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddEndPoint(builder, EndPointOffset);
		AddStartPoint(builder, StartPointOffset);
		AddEffectPath(builder, EffectPathOffset);
		AddRequiredState(builder, RequiredStateOffset);
		return EndIQuickHackLinkEffect(builder);
	}

	public static void StartIQuickHackLinkEffect(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddRequiredState(FlatBufferBuilder builder, StringOffset requiredStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, requiredStateOffset.Value, 0);
	}

	public static void AddEffectPath(FlatBufferBuilder builder, StringOffset effectPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, effectPathOffset.Value, 0);
	}

	public static void AddStartPoint(FlatBufferBuilder builder, Offset<IVectorInfo> startPointOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, startPointOffset.Value, 0);
	}

	public static void AddEndPoint(FlatBufferBuilder builder, Offset<IVectorInfo> endPointOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, endPointOffset.Value, 0);
	}

	public static Offset<IQuickHackLinkEffect> EndIQuickHackLinkEffect(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQuickHackLinkEffect>(builder.EndTable());
	}

	public IQuickHackLinkEffectT UnPack()
	{
		IQuickHackLinkEffectT quickHackLinkEffectT = new IQuickHackLinkEffectT();
		UnPackTo(quickHackLinkEffectT);
		return quickHackLinkEffectT;
	}

	public void UnPackTo(IQuickHackLinkEffectT _o)
	{
		_o.RequiredState = RequiredState;
		_o.EffectPath = EffectPath;
		_o.StartPoint = (StartPoint.HasValue ? StartPoint.Value.UnPack() : null);
		_o.EndPoint = (EndPoint.HasValue ? EndPoint.Value.UnPack() : null);
	}

	public static Offset<IQuickHackLinkEffect> Pack(FlatBufferBuilder builder, IQuickHackLinkEffectT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset requiredStateOffset = ((_o.RequiredState == null) ? default(StringOffset) : builder.CreateString(_o.RequiredState));
		StringOffset effectPathOffset = ((_o.EffectPath == null) ? default(StringOffset) : builder.CreateString(_o.EffectPath));
		Offset<IVectorInfo> startPointOffset = ((_o.StartPoint == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.StartPoint));
		Offset<IVectorInfo> endPointOffset = ((_o.EndPoint == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.EndPoint));
		return CreateIQuickHackLinkEffect(builder, requiredStateOffset, effectPathOffset, startPointOffset, endPointOffset);
	}
}
