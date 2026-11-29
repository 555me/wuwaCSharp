using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IElementalBoxStateTarget : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EElementalBoxStateTargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EElementalBoxStateTargetType.Player;
			}
			return (EElementalBoxStateTargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IElementalBoxStateTarget GetRootAsIElementalBoxStateTarget(ByteBuffer _bb)
	{
		return GetRootAsIElementalBoxStateTarget(_bb, default);
	}

	public static IElementalBoxStateTarget GetRootAsIElementalBoxStateTarget(ByteBuffer _bb, IElementalBoxStateTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IElementalBoxStateTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IElementalBoxStateTarget> CreateIElementalBoxStateTarget(FlatBufferBuilder builder, EElementalBoxStateTargetType Type = EElementalBoxStateTargetType.Player)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIElementalBoxStateTarget(builder);
	}

	public static void StartIElementalBoxStateTarget(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EElementalBoxStateTargetType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IElementalBoxStateTarget> EndIElementalBoxStateTarget(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IElementalBoxStateTarget>(builder.EndTable());
	}

	public IElementalBoxStateTargetT UnPack()
	{
		IElementalBoxStateTargetT elementalBoxStateTargetT = new IElementalBoxStateTargetT();
		UnPackTo(elementalBoxStateTargetT);
		return elementalBoxStateTargetT;
	}

	public void UnPackTo(IElementalBoxStateTargetT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IElementalBoxStateTarget> Pack(FlatBufferBuilder builder, IElementalBoxStateTargetT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIElementalBoxStateTarget(builder, _o.Type);
	}
}
