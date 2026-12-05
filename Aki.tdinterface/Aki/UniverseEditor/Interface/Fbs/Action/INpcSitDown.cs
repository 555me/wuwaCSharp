using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct INpcSitDown : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ENpcLeisureInteract Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ENpcLeisureInteract.SitDown;
			}
			return (ENpcLeisureInteract)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool KeepState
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

	public IMontageId? MontageId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IMontageId).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int PosEntityId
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

	public float Duration
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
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

	public static INpcSitDown GetRootAsINpcSitDown(ByteBuffer _bb)
	{
		return GetRootAsINpcSitDown(_bb, default);
	}

	public static INpcSitDown GetRootAsINpcSitDown(ByteBuffer _bb, INpcSitDown obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcSitDown __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<INpcSitDown> CreateINpcSitDown(FlatBufferBuilder builder, ENpcLeisureInteract Type = ENpcLeisureInteract.SitDown, bool KeepState = false, Offset<IMontageId> MontageIdOffset = default(Offset<IMontageId>), int PosEntityId = 0, float Duration = 0f, byte NullMask = 0)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddDuration(builder, Duration);
		AddPosEntityId(builder, PosEntityId);
		AddMontageId(builder, MontageIdOffset);
		AddNullMask(builder, NullMask);
		AddKeepState(builder, KeepState);
		AddType(builder, Type);
		return EndINpcSitDown(builder);
	}

	public static void StartINpcSitDown(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, ENpcLeisureInteract type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddKeepState(FlatBufferBuilder builder, bool keepState)
	{
		builder.AddBool(1, keepState, false);
	}

	public static void AddMontageId(FlatBufferBuilder builder, Offset<IMontageId> montageIdOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, montageIdOffset.Value, 0);
	}

	public static void AddPosEntityId(FlatBufferBuilder builder, int posEntityId)
	{
		builder.AddInt(3, posEntityId, 0);
	}

	public static void AddDuration(FlatBufferBuilder builder, float duration)
	{
		builder.AddFloat(4, duration, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<INpcSitDown> EndINpcSitDown(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcSitDown>(builder.EndTable());
	}

	public INpcSitDownT UnPack()
	{
		INpcSitDownT npcSitDownT = new INpcSitDownT();
		UnPackTo(npcSitDownT);
		return npcSitDownT;
	}

	public void UnPackTo(INpcSitDownT _o)
	{
		_o.Type = Type;
		_o.KeepState = KeepState;
		_o.MontageId = (MontageId.HasValue ? MontageId.Value.UnPack() : null);
		_o.PosEntityId = PosEntityId;
		_o.Duration = Duration;
		_o.NullMask = NullMask;
	}

	public static Offset<INpcSitDown> Pack(FlatBufferBuilder builder, INpcSitDownT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IMontageId> montageIdOffset = ((_o.MontageId == null) ? default(Offset<IMontageId>) : IMontageId.Pack(builder, _o.MontageId));
		return CreateINpcSitDown(builder, _o.Type, _o.KeepState, montageIdOffset, _o.PosEntityId, _o.Duration, _o.NullMask);
	}
}
