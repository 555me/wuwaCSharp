using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IToggleEntityElementalAbility : IFlatbufferObject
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

	public bool Enable
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IToggleEntityElementalAbility GetRootAsIToggleEntityElementalAbility(ByteBuffer _bb)
	{
		return GetRootAsIToggleEntityElementalAbility(_bb, default);
	}

	public static IToggleEntityElementalAbility GetRootAsIToggleEntityElementalAbility(ByteBuffer _bb, IToggleEntityElementalAbility obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IToggleEntityElementalAbility __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IToggleEntityElementalAbility> CreateIToggleEntityElementalAbility(FlatBufferBuilder builder, int EntityId = 0, bool Enable = false)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEntityId(builder, EntityId);
		AddEnable(builder, Enable);
		return EndIToggleEntityElementalAbility(builder);
	}

	public static void StartIToggleEntityElementalAbility(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(0, entityId, 0);
	}

	public static void AddEnable(FlatBufferBuilder builder, bool enable)
	{
		builder.AddBool(1, enable, false);
	}

	public static Offset<IToggleEntityElementalAbility> EndIToggleEntityElementalAbility(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IToggleEntityElementalAbility>(builder.EndTable());
	}

	public IToggleEntityElementalAbilityT UnPack()
	{
		IToggleEntityElementalAbilityT toggleEntityElementalAbilityT = new IToggleEntityElementalAbilityT();
		UnPackTo(toggleEntityElementalAbilityT);
		return toggleEntityElementalAbilityT;
	}

	public void UnPackTo(IToggleEntityElementalAbilityT _o)
	{
		_o.EntityId = EntityId;
		_o.Enable = Enable;
	}

	public static Offset<IToggleEntityElementalAbility> Pack(FlatBufferBuilder builder, IToggleEntityElementalAbilityT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIToggleEntityElementalAbility(builder, _o.EntityId, _o.Enable);
	}
}
