using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ILevelAIBehaviourSpline : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELevelAIBehaviourType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELevelAIBehaviourType.Spline;
			}
			return (ELevelAIBehaviourType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SplineEntityId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILevelAIBehaviourSpline GetRootAsILevelAIBehaviourSpline(ByteBuffer _bb)
	{
		return GetRootAsILevelAIBehaviourSpline(_bb, default);
	}

	public static ILevelAIBehaviourSpline GetRootAsILevelAIBehaviourSpline(ByteBuffer _bb, ILevelAIBehaviourSpline obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelAIBehaviourSpline __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILevelAIBehaviourSpline> CreateILevelAIBehaviourSpline(FlatBufferBuilder builder, ELevelAIBehaviourType Type = ELevelAIBehaviourType.Spline, int SplineEntityId = 0, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddSplineEntityId(builder, SplineEntityId);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndILevelAIBehaviourSpline(builder);
	}

	public static void StartILevelAIBehaviourSpline(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ELevelAIBehaviourType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSplineEntityId(FlatBufferBuilder builder, int splineEntityId)
	{
		builder.AddInt(1, splineEntityId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<ILevelAIBehaviourSpline> EndILevelAIBehaviourSpline(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILevelAIBehaviourSpline>(builder.EndTable());
	}

	public ILevelAIBehaviourSplineT UnPack()
	{
		ILevelAIBehaviourSplineT levelAIBehaviourSplineT = new ILevelAIBehaviourSplineT();
		UnPackTo(levelAIBehaviourSplineT);
		return levelAIBehaviourSplineT;
	}

	public void UnPackTo(ILevelAIBehaviourSplineT _o)
	{
		_o.Type = Type;
		_o.SplineEntityId = SplineEntityId;
		_o.NullMask = NullMask;
	}

	public static Offset<ILevelAIBehaviourSpline> Pack(FlatBufferBuilder builder, ILevelAIBehaviourSplineT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILevelAIBehaviourSpline(builder, _o.Type, _o.SplineEntityId, _o.NullMask);
	}
}
