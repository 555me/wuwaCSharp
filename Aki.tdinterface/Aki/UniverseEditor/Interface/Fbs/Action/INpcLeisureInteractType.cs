using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct INpcLeisureInteractType : IFlatbufferObject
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

	public static INpcLeisureInteractType GetRootAsINpcLeisureInteractType(ByteBuffer _bb)
	{
		return GetRootAsINpcLeisureInteractType(_bb, default);
	}

	public static INpcLeisureInteractType GetRootAsINpcLeisureInteractType(ByteBuffer _bb, INpcLeisureInteractType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcLeisureInteractType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<INpcLeisureInteractType> CreateINpcLeisureInteractType(FlatBufferBuilder builder, ENpcLeisureInteract Type = ENpcLeisureInteract.SitDown, bool KeepState = false, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddNullMask(builder, NullMask);
		AddKeepState(builder, KeepState);
		AddType(builder, Type);
		return EndINpcLeisureInteractType(builder);
	}

	public static void StartINpcLeisureInteractType(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ENpcLeisureInteract type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddKeepState(FlatBufferBuilder builder, bool keepState)
	{
		builder.AddBool(1, keepState, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<INpcLeisureInteractType> EndINpcLeisureInteractType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcLeisureInteractType>(builder.EndTable());
	}

	public INpcLeisureInteractTypeT UnPack()
	{
		INpcLeisureInteractTypeT npcLeisureInteractTypeT = new INpcLeisureInteractTypeT();
		UnPackTo(npcLeisureInteractTypeT);
		return npcLeisureInteractTypeT;
	}

	public void UnPackTo(INpcLeisureInteractTypeT _o)
	{
		_o.Type = Type;
		_o.KeepState = KeepState;
		_o.NullMask = NullMask;
	}

	public static Offset<INpcLeisureInteractType> Pack(FlatBufferBuilder builder, INpcLeisureInteractTypeT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateINpcLeisureInteractType(builder, _o.Type, _o.KeepState, _o.NullMask);
	}
}
