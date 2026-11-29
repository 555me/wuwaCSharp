using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public struct IEntityListElement : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ParentId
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

	public IEntityData? EntityData
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IEntityData).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEntityListElement GetRootAsIEntityListElement(ByteBuffer _bb)
	{
		return GetRootAsIEntityListElement(_bb, default);
	}

	public static IEntityListElement GetRootAsIEntityListElement(ByteBuffer _bb, IEntityListElement obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityListElement __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEntityListElement> CreateIEntityListElement(FlatBufferBuilder builder, int ParentId = 0, Offset<IEntityData> EntityDataOffset = default(Offset<IEntityData>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEntityData(builder, EntityDataOffset);
		AddParentId(builder, ParentId);
		return EndIEntityListElement(builder);
	}

	public static void StartIEntityListElement(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddParentId(FlatBufferBuilder builder, int parentId)
	{
		builder.AddInt(0, parentId, 0);
	}

	public static void AddEntityData(FlatBufferBuilder builder, Offset<IEntityData> entityDataOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, entityDataOffset.Value, 0);
	}

	public static Offset<IEntityListElement> EndIEntityListElement(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityListElement>(builder.EndTable());
	}

	public IEntityListElementT UnPack()
	{
		IEntityListElementT entityListElementT = new IEntityListElementT();
		UnPackTo(entityListElementT);
		return entityListElementT;
	}

	public void UnPackTo(IEntityListElementT _o)
	{
		_o.ParentId = ParentId;
		_o.EntityData = (EntityData.HasValue ? EntityData.Value.UnPack() : null);
	}

	public static Offset<IEntityListElement> Pack(FlatBufferBuilder builder, IEntityListElementT _o)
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
		Offset<IEntityData> entityDataOffset = ((_o.EntityData == null) ? default(Offset<IEntityData>) : IEntityData.Pack(builder, _o.EntityData));
		return CreateIEntityListElement(builder, _o.ParentId, entityDataOffset);
	}
}
