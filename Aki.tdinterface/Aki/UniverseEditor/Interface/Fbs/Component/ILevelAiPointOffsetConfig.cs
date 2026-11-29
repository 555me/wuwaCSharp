using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ILevelAiPointOffsetConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float Radius
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Normal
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILevelAiPointOffsetConfig GetRootAsILevelAiPointOffsetConfig(ByteBuffer _bb)
	{
		return GetRootAsILevelAiPointOffsetConfig(_bb, default);
	}

	public static ILevelAiPointOffsetConfig GetRootAsILevelAiPointOffsetConfig(ByteBuffer _bb, ILevelAiPointOffsetConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelAiPointOffsetConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILevelAiPointOffsetConfig> CreateILevelAiPointOffsetConfig(FlatBufferBuilder builder, float Radius = 0f, Offset<IVectorInfo> NormalOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddNormal(builder, NormalOffset);
		AddRadius(builder, Radius);
		return EndILevelAiPointOffsetConfig(builder);
	}

	public static void StartILevelAiPointOffsetConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddRadius(FlatBufferBuilder builder, float radius)
	{
		builder.AddFloat(0, radius, 0.0);
	}

	public static void AddNormal(FlatBufferBuilder builder, Offset<IVectorInfo> normalOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, normalOffset.Value, 0);
	}

	public static Offset<ILevelAiPointOffsetConfig> EndILevelAiPointOffsetConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILevelAiPointOffsetConfig>(builder.EndTable());
	}

	public ILevelAiPointOffsetConfigT UnPack()
	{
		ILevelAiPointOffsetConfigT levelAiPointOffsetConfigT = new ILevelAiPointOffsetConfigT();
		UnPackTo(levelAiPointOffsetConfigT);
		return levelAiPointOffsetConfigT;
	}

	public void UnPackTo(ILevelAiPointOffsetConfigT _o)
	{
		_o.Radius = Radius;
		_o.Normal = (Normal.HasValue ? Normal.Value.UnPack() : null);
	}

	public static Offset<ILevelAiPointOffsetConfig> Pack(FlatBufferBuilder builder, ILevelAiPointOffsetConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> normalOffset = ((_o.Normal == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Normal));
		return CreateILevelAiPointOffsetConfig(builder, _o.Radius, normalOffset);
	}
}
