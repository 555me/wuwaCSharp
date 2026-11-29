using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPatrolCycleLooply : IFlatbufferObject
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

	public bool IsCircle
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPatrolCycleLooply GetRootAsIPatrolCycleLooply(ByteBuffer _bb)
	{
		return GetRootAsIPatrolCycleLooply(_bb, default);
	}

	public static IPatrolCycleLooply GetRootAsIPatrolCycleLooply(ByteBuffer _bb, IPatrolCycleLooply obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPatrolCycleLooply __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPatrolCycleLooply> CreateIPatrolCycleLooply(FlatBufferBuilder builder, EPatrolCycleMode Type = EPatrolCycleMode.Loop, bool IsCircle = false)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddIsCircle(builder, IsCircle);
		AddType(builder, Type);
		return EndIPatrolCycleLooply(builder);
	}

	public static void StartIPatrolCycleLooply(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EPatrolCycleMode type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddIsCircle(FlatBufferBuilder builder, bool isCircle)
	{
		builder.AddBool(1, isCircle, false);
	}

	public static Offset<IPatrolCycleLooply> EndIPatrolCycleLooply(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPatrolCycleLooply>(builder.EndTable());
	}

	public IPatrolCycleLooplyT UnPack()
	{
		IPatrolCycleLooplyT patrolCycleLooplyT = new IPatrolCycleLooplyT();
		UnPackTo(patrolCycleLooplyT);
		return patrolCycleLooplyT;
	}

	public void UnPackTo(IPatrolCycleLooplyT _o)
	{
		_o.Type = Type;
		_o.IsCircle = IsCircle;
	}

	public static Offset<IPatrolCycleLooply> Pack(FlatBufferBuilder builder, IPatrolCycleLooplyT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPatrolCycleLooply(builder, _o.Type, _o.IsCircle);
	}
}
