using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckSystemStateType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECheckSystemStateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECheckSystemStateType.TrackMoonBuilding;
			}
			return (ECheckSystemStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckSystemStateType GetRootAsICheckSystemStateType(ByteBuffer _bb)
	{
		return GetRootAsICheckSystemStateType(_bb, default);
	}

	public static ICheckSystemStateType GetRootAsICheckSystemStateType(ByteBuffer _bb, ICheckSystemStateType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckSystemStateType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckSystemStateType> CreateICheckSystemStateType(FlatBufferBuilder builder, ECheckSystemStateType Type = ECheckSystemStateType.TrackMoonBuilding)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndICheckSystemStateType(builder);
	}

	public static void StartICheckSystemStateType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ECheckSystemStateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ICheckSystemStateType> EndICheckSystemStateType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckSystemStateType>(builder.EndTable());
	}

	public ICheckSystemStateTypeT UnPack()
	{
		ICheckSystemStateTypeT checkSystemStateTypeT = new ICheckSystemStateTypeT();
		UnPackTo(checkSystemStateTypeT);
		return checkSystemStateTypeT;
	}

	public void UnPackTo(ICheckSystemStateTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ICheckSystemStateType> Pack(FlatBufferBuilder builder, ICheckSystemStateTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckSystemStateType(builder, _o.Type);
	}
}
