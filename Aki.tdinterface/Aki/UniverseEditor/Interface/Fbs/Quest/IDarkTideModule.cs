using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IDarkTideModule : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDarkTideModuleType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDarkTideModuleType.BossEvent;
			}
			return (EDarkTideModuleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDarkTideModule GetRootAsIDarkTideModule(ByteBuffer _bb)
	{
		return GetRootAsIDarkTideModule(_bb, default);
	}

	public static IDarkTideModule GetRootAsIDarkTideModule(ByteBuffer _bb, IDarkTideModule obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDarkTideModule __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDarkTideModule> CreateIDarkTideModule(FlatBufferBuilder builder, EDarkTideModuleType Type = EDarkTideModuleType.BossEvent)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIDarkTideModule(builder);
	}

	public static void StartIDarkTideModule(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EDarkTideModuleType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IDarkTideModule> EndIDarkTideModule(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDarkTideModule>(builder.EndTable());
	}

	public IDarkTideModuleT UnPack()
	{
		IDarkTideModuleT darkTideModuleT = new IDarkTideModuleT();
		UnPackTo(darkTideModuleT);
		return darkTideModuleT;
	}

	public void UnPackTo(IDarkTideModuleT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IDarkTideModule> Pack(FlatBufferBuilder builder, IDarkTideModuleT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDarkTideModule(builder, _o.Type);
	}
}
