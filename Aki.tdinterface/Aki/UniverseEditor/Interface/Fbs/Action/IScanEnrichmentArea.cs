using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IScanEnrichmentArea : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEnrichmentAreaType EnrichmentAreaType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEnrichmentAreaType.BigWorld;
			}
			return (EEnrichmentAreaType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EnrichmentAreaEntityId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IScanEnrichmentArea GetRootAsIScanEnrichmentArea(ByteBuffer _bb)
	{
		return GetRootAsIScanEnrichmentArea(_bb, default);
	}

	public static IScanEnrichmentArea GetRootAsIScanEnrichmentArea(ByteBuffer _bb, IScanEnrichmentArea obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IScanEnrichmentArea __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IScanEnrichmentArea> CreateIScanEnrichmentArea(FlatBufferBuilder builder, EEnrichmentAreaType EnrichmentAreaType = EEnrichmentAreaType.BigWorld, int EnrichmentAreaEntityId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEnrichmentAreaEntityId(builder, EnrichmentAreaEntityId);
		AddEnrichmentAreaType(builder, EnrichmentAreaType);
		return EndIScanEnrichmentArea(builder);
	}

	public static void StartIScanEnrichmentArea(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddEnrichmentAreaType(FlatBufferBuilder builder, EEnrichmentAreaType enrichmentAreaType)
	{
		builder.AddByte(0, (byte)enrichmentAreaType, (byte)0);
	}

	public static void AddEnrichmentAreaEntityId(FlatBufferBuilder builder, int enrichmentAreaEntityId)
	{
		builder.AddInt(1, enrichmentAreaEntityId, 0);
	}

	public static Offset<IScanEnrichmentArea> EndIScanEnrichmentArea(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IScanEnrichmentArea>(builder.EndTable());
	}

	public IScanEnrichmentAreaT UnPack()
	{
		IScanEnrichmentAreaT scanEnrichmentAreaT = new IScanEnrichmentAreaT();
		UnPackTo(scanEnrichmentAreaT);
		return scanEnrichmentAreaT;
	}

	public void UnPackTo(IScanEnrichmentAreaT _o)
	{
		_o.EnrichmentAreaType = EnrichmentAreaType;
		_o.EnrichmentAreaEntityId = EnrichmentAreaEntityId;
	}

	public static Offset<IScanEnrichmentArea> Pack(FlatBufferBuilder builder, IScanEnrichmentAreaT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIScanEnrichmentArea(builder, _o.EnrichmentAreaType, _o.EnrichmentAreaEntityId);
	}
}
