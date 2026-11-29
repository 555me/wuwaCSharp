using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPatrolPositionRefreshOnEntityAwake : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPatrolPositionRefreshTriggerType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPatrolPositionRefreshTriggerType.EntityAwake;
			}
			return (EPatrolPositionRefreshTriggerType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPatrolPositionRefreshOnEntityAwake GetRootAsIPatrolPositionRefreshOnEntityAwake(ByteBuffer _bb)
	{
		return GetRootAsIPatrolPositionRefreshOnEntityAwake(_bb, default);
	}

	public static IPatrolPositionRefreshOnEntityAwake GetRootAsIPatrolPositionRefreshOnEntityAwake(ByteBuffer _bb, IPatrolPositionRefreshOnEntityAwake obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPatrolPositionRefreshOnEntityAwake __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPatrolPositionRefreshOnEntityAwake> CreateIPatrolPositionRefreshOnEntityAwake(FlatBufferBuilder builder, EPatrolPositionRefreshTriggerType Type = EPatrolPositionRefreshTriggerType.EntityAwake)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPatrolPositionRefreshOnEntityAwake(builder);
	}

	public static void StartIPatrolPositionRefreshOnEntityAwake(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPatrolPositionRefreshTriggerType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPatrolPositionRefreshOnEntityAwake> EndIPatrolPositionRefreshOnEntityAwake(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPatrolPositionRefreshOnEntityAwake>(builder.EndTable());
	}

	public IPatrolPositionRefreshOnEntityAwakeT UnPack()
	{
		IPatrolPositionRefreshOnEntityAwakeT patrolPositionRefreshOnEntityAwakeT = new IPatrolPositionRefreshOnEntityAwakeT();
		UnPackTo(patrolPositionRefreshOnEntityAwakeT);
		return patrolPositionRefreshOnEntityAwakeT;
	}

	public void UnPackTo(IPatrolPositionRefreshOnEntityAwakeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPatrolPositionRefreshOnEntityAwake> Pack(FlatBufferBuilder builder, IPatrolPositionRefreshOnEntityAwakeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPatrolPositionRefreshOnEntityAwake(builder, _o.Type);
	}
}
