using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMonsterNpcInteractionGazePerform : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMonsterNpcInteractionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMonsterNpcInteractionType.WallRun;
			}
			return (EMonsterNpcInteractionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMonsterNpcInteractionGazePerform GetRootAsIMonsterNpcInteractionGazePerform(ByteBuffer _bb)
	{
		return GetRootAsIMonsterNpcInteractionGazePerform(_bb, default);
	}

	public static IMonsterNpcInteractionGazePerform GetRootAsIMonsterNpcInteractionGazePerform(ByteBuffer _bb, IMonsterNpcInteractionGazePerform obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMonsterNpcInteractionGazePerform __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMonsterNpcInteractionGazePerform> CreateIMonsterNpcInteractionGazePerform(FlatBufferBuilder builder, EMonsterNpcInteractionType Type = EMonsterNpcInteractionType.WallRun)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIMonsterNpcInteractionGazePerform(builder);
	}

	public static void StartIMonsterNpcInteractionGazePerform(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EMonsterNpcInteractionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IMonsterNpcInteractionGazePerform> EndIMonsterNpcInteractionGazePerform(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMonsterNpcInteractionGazePerform>(builder.EndTable());
	}

	public IMonsterNpcInteractionGazePerformT UnPack()
	{
		IMonsterNpcInteractionGazePerformT monsterNpcInteractionGazePerformT = new IMonsterNpcInteractionGazePerformT();
		UnPackTo(monsterNpcInteractionGazePerformT);
		return monsterNpcInteractionGazePerformT;
	}

	public void UnPackTo(IMonsterNpcInteractionGazePerformT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IMonsterNpcInteractionGazePerform> Pack(FlatBufferBuilder builder, IMonsterNpcInteractionGazePerformT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMonsterNpcInteractionGazePerform(builder, _o.Type);
	}
}
