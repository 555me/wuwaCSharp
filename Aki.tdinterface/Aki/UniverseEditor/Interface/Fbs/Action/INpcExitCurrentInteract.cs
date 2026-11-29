using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct INpcExitCurrentInteract : IFlatbufferObject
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

	public static INpcExitCurrentInteract GetRootAsINpcExitCurrentInteract(ByteBuffer _bb)
	{
		return GetRootAsINpcExitCurrentInteract(_bb, default);
	}

	public static INpcExitCurrentInteract GetRootAsINpcExitCurrentInteract(ByteBuffer _bb, INpcExitCurrentInteract obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcExitCurrentInteract __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<INpcExitCurrentInteract> CreateINpcExitCurrentInteract(FlatBufferBuilder builder, ENpcLeisureInteract Type = ENpcLeisureInteract.SitDown, bool KeepState = false, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddNullMask(builder, NullMask);
		AddKeepState(builder, KeepState);
		AddType(builder, Type);
		return EndINpcExitCurrentInteract(builder);
	}

	public static void StartINpcExitCurrentInteract(FlatBufferBuilder builder)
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

	public static Offset<INpcExitCurrentInteract> EndINpcExitCurrentInteract(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcExitCurrentInteract>(builder.EndTable());
	}

	public INpcExitCurrentInteractT UnPack()
	{
		INpcExitCurrentInteractT npcExitCurrentInteractT = new INpcExitCurrentInteractT();
		UnPackTo(npcExitCurrentInteractT);
		return npcExitCurrentInteractT;
	}

	public void UnPackTo(INpcExitCurrentInteractT _o)
	{
		_o.Type = Type;
		_o.KeepState = KeepState;
		_o.NullMask = NullMask;
	}

	public static Offset<INpcExitCurrentInteract> Pack(FlatBufferBuilder builder, INpcExitCurrentInteractT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateINpcExitCurrentInteract(builder, _o.Type, _o.KeepState, _o.NullMask);
	}
}
