using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICommonTipType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECommonTipType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECommonTipType.ChallengeCondition;
			}
			return (ECommonTipType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICommonTipType GetRootAsICommonTipType(ByteBuffer _bb)
	{
		return GetRootAsICommonTipType(_bb, default);
	}

	public static ICommonTipType GetRootAsICommonTipType(ByteBuffer _bb, ICommonTipType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICommonTipType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICommonTipType> CreateICommonTipType(FlatBufferBuilder builder, ECommonTipType Type = ECommonTipType.ChallengeCondition)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndICommonTipType(builder);
	}

	public static void StartICommonTipType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ECommonTipType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ICommonTipType> EndICommonTipType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICommonTipType>(builder.EndTable());
	}

	public ICommonTipTypeT UnPack()
	{
		ICommonTipTypeT commonTipTypeT = new ICommonTipTypeT();
		UnPackTo(commonTipTypeT);
		return commonTipTypeT;
	}

	public void UnPackTo(ICommonTipTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ICommonTipType> Pack(FlatBufferBuilder builder, ICommonTipTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICommonTipType(builder, _o.Type);
	}
}
