using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public struct IGmRoguelikeStartInGm : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGmCommand Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGmCommand.SkipToLevelPlayNode;
			}
			return (EGmCommand)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int DungeonId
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

	public int SeasonId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Inherit
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RoleId
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IGmRoguelikeStartInGm GetRootAsIGmRoguelikeStartInGm(ByteBuffer _bb)
	{
		return GetRootAsIGmRoguelikeStartInGm(_bb, default);
	}

	public static IGmRoguelikeStartInGm GetRootAsIGmRoguelikeStartInGm(ByteBuffer _bb, IGmRoguelikeStartInGm obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGmRoguelikeStartInGm __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGmRoguelikeStartInGm> CreateIGmRoguelikeStartInGm(FlatBufferBuilder builder, EGmCommand Type = EGmCommand.SkipToLevelPlayNode, int DungeonId = 0, int SeasonId = 0, int Inherit = 0, int RoleId = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddRoleId(builder, RoleId);
		AddInherit(builder, Inherit);
		AddSeasonId(builder, SeasonId);
		AddDungeonId(builder, DungeonId);
		AddType(builder, Type);
		return EndIGmRoguelikeStartInGm(builder);
	}

	public static void StartIGmRoguelikeStartInGm(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EGmCommand type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDungeonId(FlatBufferBuilder builder, int dungeonId)
	{
		builder.AddInt(1, dungeonId, 0);
	}

	public static void AddSeasonId(FlatBufferBuilder builder, int seasonId)
	{
		builder.AddInt(2, seasonId, 0);
	}

	public static void AddInherit(FlatBufferBuilder builder, int inherit)
	{
		builder.AddInt(3, inherit, 0);
	}

	public static void AddRoleId(FlatBufferBuilder builder, int roleId)
	{
		builder.AddInt(4, roleId, 0);
	}

	public static Offset<IGmRoguelikeStartInGm> EndIGmRoguelikeStartInGm(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGmRoguelikeStartInGm>(builder.EndTable());
	}

	public IGmRoguelikeStartInGmT UnPack()
	{
		IGmRoguelikeStartInGmT gmRoguelikeStartInGmT = new IGmRoguelikeStartInGmT();
		UnPackTo(gmRoguelikeStartInGmT);
		return gmRoguelikeStartInGmT;
	}

	public void UnPackTo(IGmRoguelikeStartInGmT _o)
	{
		_o.Type = Type;
		_o.DungeonId = DungeonId;
		_o.SeasonId = SeasonId;
		_o.Inherit = Inherit;
		_o.RoleId = RoleId;
	}

	public static Offset<IGmRoguelikeStartInGm> Pack(FlatBufferBuilder builder, IGmRoguelikeStartInGmT _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIGmRoguelikeStartInGm(builder, _o.Type, _o.DungeonId, _o.SeasonId, _o.Inherit, _o.RoleId);
	}
}
