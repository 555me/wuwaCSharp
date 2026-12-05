using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IEnrichmentEntitySearchTool : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int TargetType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public float Radius
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float Height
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

	public static IEnrichmentEntitySearchTool GetRootAsIEnrichmentEntitySearchTool(ByteBuffer _bb)
	{
		return GetRootAsIEnrichmentEntitySearchTool(_bb, default);
	}

	public static IEnrichmentEntitySearchTool GetRootAsIEnrichmentEntitySearchTool(ByteBuffer _bb, IEnrichmentEntitySearchTool obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnrichmentEntitySearchTool __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEnrichmentEntitySearchTool> CreateIEnrichmentEntitySearchTool(FlatBufferBuilder builder, int TargetType = 0, float Radius = 0f, float Height = 0f)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddHeight(builder, Height);
		AddRadius(builder, Radius);
		AddTargetType(builder, TargetType);
		return EndIEnrichmentEntitySearchTool(builder);
	}

	public static void StartIEnrichmentEntitySearchTool(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddTargetType(FlatBufferBuilder builder, int targetType)
	{
		builder.AddInt(0, targetType, 0);
	}

	public static void AddRadius(FlatBufferBuilder builder, float radius)
	{
		builder.AddFloat(1, radius, 0.0);
	}

	public static void AddHeight(FlatBufferBuilder builder, float height)
	{
		builder.AddFloat(2, height, 0.0);
	}

	public static Offset<IEnrichmentEntitySearchTool> EndIEnrichmentEntitySearchTool(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnrichmentEntitySearchTool>(builder.EndTable());
	}

	public IEnrichmentEntitySearchToolT UnPack()
	{
		IEnrichmentEntitySearchToolT enrichmentEntitySearchToolT = new IEnrichmentEntitySearchToolT();
		UnPackTo(enrichmentEntitySearchToolT);
		return enrichmentEntitySearchToolT;
	}

	public void UnPackTo(IEnrichmentEntitySearchToolT _o)
	{
		_o.TargetType = TargetType;
		_o.Radius = Radius;
		_o.Height = Height;
	}

	public static Offset<IEnrichmentEntitySearchTool> Pack(FlatBufferBuilder builder, IEnrichmentEntitySearchToolT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEnrichmentEntitySearchTool(builder, _o.TargetType, _o.Radius, _o.Height);
	}
}
