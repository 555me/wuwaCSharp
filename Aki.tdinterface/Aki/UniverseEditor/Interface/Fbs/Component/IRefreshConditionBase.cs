using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRefreshConditionBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERewardDropType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERewardDropType.Death;
			}
			return (ERewardDropType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRefreshConditionBase GetRootAsIRefreshConditionBase(ByteBuffer _bb)
	{
		return GetRootAsIRefreshConditionBase(_bb, default);
	}

	public static IRefreshConditionBase GetRootAsIRefreshConditionBase(ByteBuffer _bb, IRefreshConditionBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRefreshConditionBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRefreshConditionBase> CreateIRefreshConditionBase(FlatBufferBuilder builder, ERewardDropType Type = ERewardDropType.Death)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIRefreshConditionBase(builder);
	}

	public static void StartIRefreshConditionBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ERewardDropType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IRefreshConditionBase> EndIRefreshConditionBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRefreshConditionBase>(builder.EndTable());
	}

	public IRefreshConditionBaseT UnPack()
	{
		IRefreshConditionBaseT refreshConditionBaseT = new IRefreshConditionBaseT();
		UnPackTo(refreshConditionBaseT);
		return refreshConditionBaseT;
	}

	public void UnPackTo(IRefreshConditionBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IRefreshConditionBase> Pack(FlatBufferBuilder builder, IRefreshConditionBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRefreshConditionBase(builder, _o.Type);
	}
}
