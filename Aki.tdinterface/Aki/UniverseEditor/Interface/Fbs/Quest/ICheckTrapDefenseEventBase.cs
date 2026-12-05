using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ICheckTrapDefenseEventBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECheckTrapDefenseEvent Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECheckTrapDefenseEvent.MonsterKilled;
			}
			return (ECheckTrapDefenseEvent)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckTrapDefenseEventBase GetRootAsICheckTrapDefenseEventBase(ByteBuffer _bb)
	{
		return GetRootAsICheckTrapDefenseEventBase(_bb, default);
	}

	public static ICheckTrapDefenseEventBase GetRootAsICheckTrapDefenseEventBase(ByteBuffer _bb, ICheckTrapDefenseEventBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckTrapDefenseEventBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckTrapDefenseEventBase> CreateICheckTrapDefenseEventBase(FlatBufferBuilder builder, ECheckTrapDefenseEvent Type = ECheckTrapDefenseEvent.MonsterKilled)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndICheckTrapDefenseEventBase(builder);
	}

	public static void StartICheckTrapDefenseEventBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ECheckTrapDefenseEvent type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ICheckTrapDefenseEventBase> EndICheckTrapDefenseEventBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckTrapDefenseEventBase>(builder.EndTable());
	}

	public ICheckTrapDefenseEventBaseT UnPack()
	{
		ICheckTrapDefenseEventBaseT checkTrapDefenseEventBaseT = new ICheckTrapDefenseEventBaseT();
		UnPackTo(checkTrapDefenseEventBaseT);
		return checkTrapDefenseEventBaseT;
	}

	public void UnPackTo(ICheckTrapDefenseEventBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ICheckTrapDefenseEventBase> Pack(FlatBufferBuilder builder, ICheckTrapDefenseEventBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckTrapDefenseEventBase(builder, _o.Type);
	}
}
