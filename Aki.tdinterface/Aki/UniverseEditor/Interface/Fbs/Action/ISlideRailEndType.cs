using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISlideRailEndType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESlideRailEndType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESlideRailEndType.Player;
			}
			return (ESlideRailEndType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISlideRailEndType GetRootAsISlideRailEndType(ByteBuffer _bb)
	{
		return GetRootAsISlideRailEndType(_bb, default);
	}

	public static ISlideRailEndType GetRootAsISlideRailEndType(ByteBuffer _bb, ISlideRailEndType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISlideRailEndType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISlideRailEndType> CreateISlideRailEndType(FlatBufferBuilder builder, ESlideRailEndType Type = ESlideRailEndType.Player)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISlideRailEndType(builder);
	}

	public static void StartISlideRailEndType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESlideRailEndType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISlideRailEndType> EndISlideRailEndType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISlideRailEndType>(builder.EndTable());
	}

	public ISlideRailEndTypeT UnPack()
	{
		ISlideRailEndTypeT slideRailEndTypeT = new ISlideRailEndTypeT();
		UnPackTo(slideRailEndTypeT);
		return slideRailEndTypeT;
	}

	public void UnPackTo(ISlideRailEndTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISlideRailEndType> Pack(FlatBufferBuilder builder, ISlideRailEndTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISlideRailEndType(builder, _o.Type);
	}
}
