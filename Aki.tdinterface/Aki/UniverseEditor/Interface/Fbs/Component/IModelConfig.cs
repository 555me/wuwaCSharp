using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IModelConfig : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IModelConfig GetRootAsIModelConfig(ByteBuffer _bb)
	{
		return GetRootAsIModelConfig(_bb, default);
	}

	public static IModelConfig GetRootAsIModelConfig(ByteBuffer _bb, IModelConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IModelConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IModelConfig> CreateIModelConfig(FlatBufferBuilder builder, EModelType Type = EModelType.LevelPrefab)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIModelConfig(builder);
	}

	public static void StartIModelConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EModelType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IModelConfig> EndIModelConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IModelConfig>(builder.EndTable());
	}

	public IModelConfigT UnPack()
	{
		IModelConfigT modelConfigT = new IModelConfigT();
		UnPackTo(modelConfigT);
		return modelConfigT;
	}

	public void UnPackTo(IModelConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IModelConfig> Pack(FlatBufferBuilder builder, IModelConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIModelConfig(builder, _o.Type);
	}
}
