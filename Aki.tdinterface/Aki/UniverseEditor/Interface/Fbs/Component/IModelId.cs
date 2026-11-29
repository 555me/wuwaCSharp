using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IModelId : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EModelType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EModelType.LevelPrefab;
			}
			return (EModelType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ModelId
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

	public static IModelId GetRootAsIModelId(ByteBuffer _bb)
	{
		return GetRootAsIModelId(_bb, default);
	}

	public static IModelId GetRootAsIModelId(ByteBuffer _bb, IModelId obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IModelId __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IModelId> CreateIModelId(FlatBufferBuilder builder, EModelType Type = EModelType.LevelPrefab, int ModelId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddModelId(builder, ModelId);
		AddType(builder, Type);
		return EndIModelId(builder);
	}

	public static void StartIModelId(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EModelType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddModelId(FlatBufferBuilder builder, int modelId)
	{
		builder.AddInt(1, modelId, 0);
	}

	public static Offset<IModelId> EndIModelId(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IModelId>(builder.EndTable());
	}

	public IModelIdT UnPack()
	{
		IModelIdT modelIdT = new IModelIdT();
		UnPackTo(modelIdT);
		return modelIdT;
	}

	public void UnPackTo(IModelIdT _o)
	{
		_o.Type = Type;
		_o.ModelId = ModelId;
	}

	public static Offset<IModelId> Pack(FlatBufferBuilder builder, IModelIdT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIModelId(builder, _o.Type, _o.ModelId);
	}
}
