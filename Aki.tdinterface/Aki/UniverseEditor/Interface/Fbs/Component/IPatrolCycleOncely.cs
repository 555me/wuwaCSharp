using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPatrolCycleOncely : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPatrolCycleMode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPatrolCycleMode.Loop;
			}
			return (EPatrolCycleMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPatrolCycleOncely GetRootAsIPatrolCycleOncely(ByteBuffer _bb)
	{
		return GetRootAsIPatrolCycleOncely(_bb, default);
	}

	public static IPatrolCycleOncely GetRootAsIPatrolCycleOncely(ByteBuffer _bb, IPatrolCycleOncely obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPatrolCycleOncely __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPatrolCycleOncely> CreateIPatrolCycleOncely(FlatBufferBuilder builder, EPatrolCycleMode Type = EPatrolCycleMode.Loop)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPatrolCycleOncely(builder);
	}

	public static void StartIPatrolCycleOncely(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPatrolCycleMode type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPatrolCycleOncely> EndIPatrolCycleOncely(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPatrolCycleOncely>(builder.EndTable());
	}

	public IPatrolCycleOncelyT UnPack()
	{
		IPatrolCycleOncelyT patrolCycleOncelyT = new IPatrolCycleOncelyT();
		UnPackTo(patrolCycleOncelyT);
		return patrolCycleOncelyT;
	}

	public void UnPackTo(IPatrolCycleOncelyT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPatrolCycleOncely> Pack(FlatBufferBuilder builder, IPatrolCycleOncelyT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPatrolCycleOncely(builder, _o.Type);
	}
}
