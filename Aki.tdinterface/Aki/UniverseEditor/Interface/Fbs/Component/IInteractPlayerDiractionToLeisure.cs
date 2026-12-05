using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IInteractPlayerDiractionToLeisure : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EInteractPlayerDiractionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EInteractPlayerDiractionType.Npc;
			}
			return (EInteractPlayerDiractionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Begin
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

	public int End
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IInteractPlayerDiractionToLeisure GetRootAsIInteractPlayerDiractionToLeisure(ByteBuffer _bb)
	{
		return GetRootAsIInteractPlayerDiractionToLeisure(_bb, default);
	}

	public static IInteractPlayerDiractionToLeisure GetRootAsIInteractPlayerDiractionToLeisure(ByteBuffer _bb, IInteractPlayerDiractionToLeisure obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInteractPlayerDiractionToLeisure __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IInteractPlayerDiractionToLeisure> CreateIInteractPlayerDiractionToLeisure(FlatBufferBuilder builder, EInteractPlayerDiractionType Type = EInteractPlayerDiractionType.Npc, int Begin = 0, int End = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddEnd(builder, End);
		AddBegin(builder, Begin);
		AddType(builder, Type);
		return EndIInteractPlayerDiractionToLeisure(builder);
	}

	public static void StartIInteractPlayerDiractionToLeisure(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EInteractPlayerDiractionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddBegin(FlatBufferBuilder builder, int begin)
	{
		builder.AddInt(1, begin, 0);
	}

	public static void AddEnd(FlatBufferBuilder builder, int end)
	{
		builder.AddInt(2, end, 0);
	}

	public static Offset<IInteractPlayerDiractionToLeisure> EndIInteractPlayerDiractionToLeisure(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInteractPlayerDiractionToLeisure>(builder.EndTable());
	}

	public IInteractPlayerDiractionToLeisureT UnPack()
	{
		IInteractPlayerDiractionToLeisureT interactPlayerDiractionToLeisureT = new IInteractPlayerDiractionToLeisureT();
		UnPackTo(interactPlayerDiractionToLeisureT);
		return interactPlayerDiractionToLeisureT;
	}

	public void UnPackTo(IInteractPlayerDiractionToLeisureT _o)
	{
		_o.Type = Type;
		_o.Begin = Begin;
		_o.End = End;
	}

	public static Offset<IInteractPlayerDiractionToLeisure> Pack(FlatBufferBuilder builder, IInteractPlayerDiractionToLeisureT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIInteractPlayerDiractionToLeisure(builder, _o.Type, _o.Begin, _o.End);
	}
}
