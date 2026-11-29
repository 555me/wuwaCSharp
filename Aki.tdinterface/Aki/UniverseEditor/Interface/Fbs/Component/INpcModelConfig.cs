using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INpcModelConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ENpcModelType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ENpcModelType.Mesh;
			}
			return (ENpcModelType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static INpcModelConfig GetRootAsINpcModelConfig(ByteBuffer _bb)
	{
		return GetRootAsINpcModelConfig(_bb, default);
	}

	public static INpcModelConfig GetRootAsINpcModelConfig(ByteBuffer _bb, INpcModelConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcModelConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<INpcModelConfig> CreateINpcModelConfig(FlatBufferBuilder builder, ENpcModelType Type = ENpcModelType.Mesh)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndINpcModelConfig(builder);
	}

	public static void StartINpcModelConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ENpcModelType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<INpcModelConfig> EndINpcModelConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcModelConfig>(builder.EndTable());
	}

	public INpcModelConfigT UnPack()
	{
		INpcModelConfigT npcModelConfigT = new INpcModelConfigT();
		UnPackTo(npcModelConfigT);
		return npcModelConfigT;
	}

	public void UnPackTo(INpcModelConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<INpcModelConfig> Pack(FlatBufferBuilder builder, INpcModelConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateINpcModelConfig(builder, _o.Type);
	}
}
