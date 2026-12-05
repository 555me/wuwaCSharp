using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ICheckTrapDefenseBdBuffQualityUp : IFlatbufferObject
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

	public static ICheckTrapDefenseBdBuffQualityUp GetRootAsICheckTrapDefenseBdBuffQualityUp(ByteBuffer _bb)
	{
		return GetRootAsICheckTrapDefenseBdBuffQualityUp(_bb, default);
	}

	public static ICheckTrapDefenseBdBuffQualityUp GetRootAsICheckTrapDefenseBdBuffQualityUp(ByteBuffer _bb, ICheckTrapDefenseBdBuffQualityUp obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckTrapDefenseBdBuffQualityUp __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckTrapDefenseBdBuffQualityUp> CreateICheckTrapDefenseBdBuffQualityUp(FlatBufferBuilder builder, ECheckTrapDefenseEvent Type = ECheckTrapDefenseEvent.MonsterKilled)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndICheckTrapDefenseBdBuffQualityUp(builder);
	}

	public static void StartICheckTrapDefenseBdBuffQualityUp(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ECheckTrapDefenseEvent type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ICheckTrapDefenseBdBuffQualityUp> EndICheckTrapDefenseBdBuffQualityUp(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckTrapDefenseBdBuffQualityUp>(builder.EndTable());
	}

	public ICheckTrapDefenseBdBuffQualityUpT UnPack()
	{
		ICheckTrapDefenseBdBuffQualityUpT checkTrapDefenseBdBuffQualityUpT = new ICheckTrapDefenseBdBuffQualityUpT();
		UnPackTo(checkTrapDefenseBdBuffQualityUpT);
		return checkTrapDefenseBdBuffQualityUpT;
	}

	public void UnPackTo(ICheckTrapDefenseBdBuffQualityUpT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ICheckTrapDefenseBdBuffQualityUp> Pack(FlatBufferBuilder builder, ICheckTrapDefenseBdBuffQualityUpT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckTrapDefenseBdBuffQualityUp(builder, _o.Type);
	}
}
