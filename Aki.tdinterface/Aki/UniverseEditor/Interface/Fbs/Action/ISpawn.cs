using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISpawn : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int TemplateGuid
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

	public ITransform? Transform
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ITransform).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISpawn GetRootAsISpawn(ByteBuffer _bb)
	{
		return GetRootAsISpawn(_bb, default);
	}

	public static ISpawn GetRootAsISpawn(ByteBuffer _bb, ISpawn obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISpawn __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISpawn> CreateISpawn(FlatBufferBuilder builder, int TemplateGuid = 0, Offset<ITransform> TransformOffset = default(Offset<ITransform>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTransform(builder, TransformOffset);
		AddTemplateGuid(builder, TemplateGuid);
		return EndISpawn(builder);
	}

	public static void StartISpawn(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddTemplateGuid(FlatBufferBuilder builder, int templateGuid)
	{
		builder.AddInt(0, templateGuid, 0);
	}

	public static void AddTransform(FlatBufferBuilder builder, Offset<ITransform> transformOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, transformOffset.Value, 0);
	}

	public static Offset<ISpawn> EndISpawn(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISpawn>(builder.EndTable());
	}

	public ISpawnT UnPack()
	{
		ISpawnT spawnT = new ISpawnT();
		UnPackTo(spawnT);
		return spawnT;
	}

	public void UnPackTo(ISpawnT _o)
	{
		_o.TemplateGuid = TemplateGuid;
		_o.Transform = (Transform.HasValue ? Transform.Value.UnPack() : null);
	}

	public static Offset<ISpawn> Pack(FlatBufferBuilder builder, ISpawnT _o)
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
		Offset<ITransform> transformOffset = ((_o.Transform == null) ? default(Offset<ITransform>) : ITransform.Pack(builder, _o.Transform));
		return CreateISpawn(builder, _o.TemplateGuid, transformOffset);
	}
}
