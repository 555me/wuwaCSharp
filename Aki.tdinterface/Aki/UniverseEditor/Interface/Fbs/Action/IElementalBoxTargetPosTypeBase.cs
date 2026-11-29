using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IElementalBoxTargetPosTypeBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EElementalBoxTargetPosType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EElementalBoxTargetPosType.PrefabElementalBoxTargetPos;
			}
			return (EElementalBoxTargetPosType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IElementalBoxTargetPosTypeBase GetRootAsIElementalBoxTargetPosTypeBase(ByteBuffer _bb)
	{
		return GetRootAsIElementalBoxTargetPosTypeBase(_bb, default);
	}

	public static IElementalBoxTargetPosTypeBase GetRootAsIElementalBoxTargetPosTypeBase(ByteBuffer _bb, IElementalBoxTargetPosTypeBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IElementalBoxTargetPosTypeBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IElementalBoxTargetPosTypeBase> CreateIElementalBoxTargetPosTypeBase(FlatBufferBuilder builder, EElementalBoxTargetPosType Type = EElementalBoxTargetPosType.PrefabElementalBoxTargetPos)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIElementalBoxTargetPosTypeBase(builder);
	}

	public static void StartIElementalBoxTargetPosTypeBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EElementalBoxTargetPosType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IElementalBoxTargetPosTypeBase> EndIElementalBoxTargetPosTypeBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IElementalBoxTargetPosTypeBase>(builder.EndTable());
	}

	public IElementalBoxTargetPosTypeBaseT UnPack()
	{
		IElementalBoxTargetPosTypeBaseT elementalBoxTargetPosTypeBaseT = new IElementalBoxTargetPosTypeBaseT();
		UnPackTo(elementalBoxTargetPosTypeBaseT);
		return elementalBoxTargetPosTypeBaseT;
	}

	public void UnPackTo(IElementalBoxTargetPosTypeBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IElementalBoxTargetPosTypeBase> Pack(FlatBufferBuilder builder, IElementalBoxTargetPosTypeBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIElementalBoxTargetPosTypeBase(builder, _o.Type);
	}
}
