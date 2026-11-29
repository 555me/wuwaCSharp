using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRecoverDurability : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EntityId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRecoverDurability GetRootAsIRecoverDurability(ByteBuffer _bb)
	{
		return GetRootAsIRecoverDurability(_bb, default);
	}

	public static IRecoverDurability GetRootAsIRecoverDurability(ByteBuffer _bb, IRecoverDurability obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRecoverDurability __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRecoverDurability> CreateIRecoverDurability(FlatBufferBuilder builder, int EntityId = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddEntityId(builder, EntityId);
		return EndIRecoverDurability(builder);
	}

	public static void StartIRecoverDurability(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(0, entityId, 0);
	}

	public static Offset<IRecoverDurability> EndIRecoverDurability(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRecoverDurability>(builder.EndTable());
	}

	public IRecoverDurabilityT UnPack()
	{
		IRecoverDurabilityT recoverDurabilityT = new IRecoverDurabilityT();
		UnPackTo(recoverDurabilityT);
		return recoverDurabilityT;
	}

	public void UnPackTo(IRecoverDurabilityT _o)
	{
		_o.EntityId = EntityId;
	}

	public static Offset<IRecoverDurability> Pack(FlatBufferBuilder builder, IRecoverDurabilityT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRecoverDurability(builder, _o.EntityId);
	}
}
