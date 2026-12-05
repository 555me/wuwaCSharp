using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckEntitySelfDirection : IFlatbufferObject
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

	public float Tolerance
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckEntitySelfDirection GetRootAsICheckEntitySelfDirection(ByteBuffer _bb)
	{
		return GetRootAsICheckEntitySelfDirection(_bb, default);
	}

	public static ICheckEntitySelfDirection GetRootAsICheckEntitySelfDirection(ByteBuffer _bb, ICheckEntitySelfDirection obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckEntitySelfDirection __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckEntitySelfDirection> CreateICheckEntitySelfDirection(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, Offset<IVectorInfo> DirectionOffset = default(Offset<IVectorInfo>), float Tolerance = 0f)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddTolerance(builder, Tolerance);
		AddDirection(builder, DirectionOffset);
		AddType(builder, Type);
		return EndICheckEntitySelfDirection(builder);
	}

	public static void StartICheckEntitySelfDirection(FlatBufferBuilder builder)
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

	public static void AddTolerance(FlatBufferBuilder builder, float tolerance)
	{
		builder.AddFloat(2, tolerance, 0.0);
	}

	public static Offset<ICheckEntitySelfDirection> EndICheckEntitySelfDirection(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckEntitySelfDirection>(builder.EndTable());
	}

	public ICheckEntitySelfDirectionT UnPack()
	{
		ICheckEntitySelfDirectionT checkEntitySelfDirectionT = new ICheckEntitySelfDirectionT();
		UnPackTo(checkEntitySelfDirectionT);
		return checkEntitySelfDirectionT;
	}

	public void UnPackTo(ICheckEntitySelfDirectionT _o)
	{
		_o.Type = Type;
		_o.Direction = (Direction.HasValue ? Direction.Value.UnPack() : null);
		_o.Tolerance = Tolerance;
	}

	public static Offset<ICheckEntitySelfDirection> Pack(FlatBufferBuilder builder, ICheckEntitySelfDirectionT _o)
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
		return CreateICheckEntitySelfDirection(builder, _o.Type, directionOffset, _o.Tolerance);
	}
}
