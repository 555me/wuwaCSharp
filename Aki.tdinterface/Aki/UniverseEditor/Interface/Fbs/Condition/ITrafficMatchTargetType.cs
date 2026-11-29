using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ITrafficMatchTargetType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETrafficMatchTargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETrafficMatchTargetType.MatchByEntityLogic;
			}
			return (ETrafficMatchTargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITrafficMatchTargetType GetRootAsITrafficMatchTargetType(ByteBuffer _bb)
	{
		return GetRootAsITrafficMatchTargetType(_bb, default);
	}

	public static ITrafficMatchTargetType GetRootAsITrafficMatchTargetType(ByteBuffer _bb, ITrafficMatchTargetType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrafficMatchTargetType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITrafficMatchTargetType> CreateITrafficMatchTargetType(FlatBufferBuilder builder, ETrafficMatchTargetType Type = ETrafficMatchTargetType.MatchByEntityLogic)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITrafficMatchTargetType(builder);
	}

	public static void StartITrafficMatchTargetType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETrafficMatchTargetType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITrafficMatchTargetType> EndITrafficMatchTargetType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITrafficMatchTargetType>(builder.EndTable());
	}

	public ITrafficMatchTargetTypeT UnPack()
	{
		ITrafficMatchTargetTypeT trafficMatchTargetTypeT = new ITrafficMatchTargetTypeT();
		UnPackTo(trafficMatchTargetTypeT);
		return trafficMatchTargetTypeT;
	}

	public void UnPackTo(ITrafficMatchTargetTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITrafficMatchTargetType> Pack(FlatBufferBuilder builder, ITrafficMatchTargetTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITrafficMatchTargetType(builder, _o.Type);
	}
}
