using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IInteractPlayerDiractionType : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IInteractPlayerDiractionType GetRootAsIInteractPlayerDiractionType(ByteBuffer _bb)
	{
		return GetRootAsIInteractPlayerDiractionType(_bb, default);
	}

	public static IInteractPlayerDiractionType GetRootAsIInteractPlayerDiractionType(ByteBuffer _bb, IInteractPlayerDiractionType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInteractPlayerDiractionType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IInteractPlayerDiractionType> CreateIInteractPlayerDiractionType(FlatBufferBuilder builder, EInteractPlayerDiractionType Type = EInteractPlayerDiractionType.Npc)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIInteractPlayerDiractionType(builder);
	}

	public static void StartIInteractPlayerDiractionType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EInteractPlayerDiractionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IInteractPlayerDiractionType> EndIInteractPlayerDiractionType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInteractPlayerDiractionType>(builder.EndTable());
	}

	public IInteractPlayerDiractionTypeT UnPack()
	{
		IInteractPlayerDiractionTypeT interactPlayerDiractionTypeT = new IInteractPlayerDiractionTypeT();
		UnPackTo(interactPlayerDiractionTypeT);
		return interactPlayerDiractionTypeT;
	}

	public void UnPackTo(IInteractPlayerDiractionTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IInteractPlayerDiractionType> Pack(FlatBufferBuilder builder, IInteractPlayerDiractionTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIInteractPlayerDiractionType(builder, _o.Type);
	}
}
