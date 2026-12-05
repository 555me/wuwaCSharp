using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct INpcSwingGetUp : IFlatbufferObject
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

	public int TargetNpcId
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static INpcSwingGetUp GetRootAsINpcSwingGetUp(ByteBuffer _bb)
	{
		return GetRootAsINpcSwingGetUp(_bb, default);
	}

	public static INpcSwingGetUp GetRootAsINpcSwingGetUp(ByteBuffer _bb, INpcSwingGetUp obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcSwingGetUp __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<INpcSwingGetUp> CreateINpcSwingGetUp(FlatBufferBuilder builder, ENpcLeisureInteract Type = ENpcLeisureInteract.SitDown, bool KeepState = false, int TargetNpcId = 0, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddTargetNpcId(builder, TargetNpcId);
		AddNullMask(builder, NullMask);
		AddKeepState(builder, KeepState);
		AddType(builder, Type);
		return EndINpcSwingGetUp(builder);
	}

	public static void StartINpcSwingGetUp(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ENpcLeisureInteract type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddKeepState(FlatBufferBuilder builder, bool keepState)
	{
		builder.AddBool(1, keepState, false);
	}

	public static void AddTargetNpcId(FlatBufferBuilder builder, int targetNpcId)
	{
		builder.AddInt(2, targetNpcId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<INpcSwingGetUp> EndINpcSwingGetUp(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcSwingGetUp>(builder.EndTable());
	}

	public INpcSwingGetUpT UnPack()
	{
		INpcSwingGetUpT npcSwingGetUpT = new INpcSwingGetUpT();
		UnPackTo(npcSwingGetUpT);
		return npcSwingGetUpT;
	}

	public void UnPackTo(INpcSwingGetUpT _o)
	{
		_o.Type = Type;
		_o.KeepState = KeepState;
		_o.TargetNpcId = TargetNpcId;
		_o.NullMask = NullMask;
	}

	public static Offset<INpcSwingGetUp> Pack(FlatBufferBuilder builder, INpcSwingGetUpT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateINpcSwingGetUp(builder, _o.Type, _o.KeepState, _o.TargetNpcId, _o.NullMask);
	}
}
