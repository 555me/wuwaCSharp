using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDynamicSpawnMonsterPointComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int TagId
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDynamicSpawnMonsterPointComponent GetRootAsIDynamicSpawnMonsterPointComponent(ByteBuffer _bb)
	{
		return GetRootAsIDynamicSpawnMonsterPointComponent(_bb, default);
	}

	public static IDynamicSpawnMonsterPointComponent GetRootAsIDynamicSpawnMonsterPointComponent(ByteBuffer _bb, IDynamicSpawnMonsterPointComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDynamicSpawnMonsterPointComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDynamicSpawnMonsterPointComponent> CreateIDynamicSpawnMonsterPointComponent(FlatBufferBuilder builder, bool Disabled = false, int TagId = 0, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddTagId(builder, TagId);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIDynamicSpawnMonsterPointComponent(builder);
	}

	public static void StartIDynamicSpawnMonsterPointComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddTagId(FlatBufferBuilder builder, int tagId)
	{
		builder.AddInt(1, tagId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IDynamicSpawnMonsterPointComponent> EndIDynamicSpawnMonsterPointComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDynamicSpawnMonsterPointComponent>(builder.EndTable());
	}

	public IDynamicSpawnMonsterPointComponentT UnPack()
	{
		IDynamicSpawnMonsterPointComponentT dynamicSpawnMonsterPointComponentT = new IDynamicSpawnMonsterPointComponentT();
		UnPackTo(dynamicSpawnMonsterPointComponentT);
		return dynamicSpawnMonsterPointComponentT;
	}

	public void UnPackTo(IDynamicSpawnMonsterPointComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.TagId = TagId;
		_o.NullMask = NullMask;
	}

	public static Offset<IDynamicSpawnMonsterPointComponent> Pack(FlatBufferBuilder builder, IDynamicSpawnMonsterPointComponentT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDynamicSpawnMonsterPointComponent(builder, _o.Disabled, _o.TagId, _o.NullMask);
	}
}
