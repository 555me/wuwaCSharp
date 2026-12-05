using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public struct IInstEntityData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int InstId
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

	public int EntityConfigId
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

	public static IInstEntityData GetRootAsIInstEntityData(ByteBuffer _bb)
	{
		return GetRootAsIInstEntityData(_bb, default);
	}

	public static IInstEntityData GetRootAsIInstEntityData(ByteBuffer _bb, IInstEntityData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInstEntityData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IInstEntityData> CreateIInstEntityData(FlatBufferBuilder builder, int InstId = 0, int EntityConfigId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEntityConfigId(builder, EntityConfigId);
		AddInstId(builder, InstId);
		return EndIInstEntityData(builder);
	}

	public static void StartIInstEntityData(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddInstId(FlatBufferBuilder builder, int instId)
	{
		builder.AddInt(0, instId, 0);
	}

	public static void AddEntityConfigId(FlatBufferBuilder builder, int entityConfigId)
	{
		builder.AddInt(1, entityConfigId, 0);
	}

	public static Offset<IInstEntityData> EndIInstEntityData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInstEntityData>(builder.EndTable());
	}

	public IInstEntityDataT UnPack()
	{
		IInstEntityDataT instEntityDataT = new IInstEntityDataT();
		UnPackTo(instEntityDataT);
		return instEntityDataT;
	}

	public void UnPackTo(IInstEntityDataT _o)
	{
		_o.InstId = InstId;
		_o.EntityConfigId = EntityConfigId;
	}

	public static Offset<IInstEntityData> Pack(FlatBufferBuilder builder, IInstEntityDataT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIInstEntityData(builder, _o.InstId, _o.EntityConfigId);
	}
}
