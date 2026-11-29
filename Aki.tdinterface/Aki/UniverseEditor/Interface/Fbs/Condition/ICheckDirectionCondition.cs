using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckDirectionCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Direction
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int AngleInterval
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckDirectionCondition GetRootAsICheckDirectionCondition(ByteBuffer _bb)
	{
		return GetRootAsICheckDirectionCondition(_bb, default);
	}

	public static ICheckDirectionCondition GetRootAsICheckDirectionCondition(ByteBuffer _bb, ICheckDirectionCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckDirectionCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckDirectionCondition> CreateICheckDirectionCondition(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, Offset<IVectorInfo> DirectionOffset = default(Offset<IVectorInfo>), int AngleInterval = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddAngleInterval(builder, AngleInterval);
		AddDirection(builder, DirectionOffset);
		AddType(builder, Type);
		return EndICheckDirectionCondition(builder);
	}

	public static void StartICheckDirectionCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDirection(FlatBufferBuilder builder, Offset<IVectorInfo> directionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, directionOffset.Value, 0);
	}

	public static void AddAngleInterval(FlatBufferBuilder builder, int angleInterval)
	{
		builder.AddInt(2, angleInterval, 0);
	}

	public static Offset<ICheckDirectionCondition> EndICheckDirectionCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckDirectionCondition>(builder.EndTable());
	}

	public ICheckDirectionConditionT UnPack()
	{
		ICheckDirectionConditionT checkDirectionConditionT = new ICheckDirectionConditionT();
		UnPackTo(checkDirectionConditionT);
		return checkDirectionConditionT;
	}

	public void UnPackTo(ICheckDirectionConditionT _o)
	{
		_o.Type = Type;
		_o.Direction = (Direction.HasValue ? Direction.Value.UnPack() : null);
		_o.AngleInterval = AngleInterval;
	}

	public static Offset<ICheckDirectionCondition> Pack(FlatBufferBuilder builder, ICheckDirectionConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> directionOffset = ((_o.Direction == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Direction));
		return CreateICheckDirectionCondition(builder, _o.Type, directionOffset, _o.AngleInterval);
	}
}
