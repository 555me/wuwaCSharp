using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IIndependentSystemRewardType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EIndependentSystemRewardType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EIndependentSystemRewardType.DarkTide;
			}
			return (EIndependentSystemRewardType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IIndependentSystemRewardType GetRootAsIIndependentSystemRewardType(ByteBuffer _bb)
	{
		return GetRootAsIIndependentSystemRewardType(_bb, default);
	}

	public static IIndependentSystemRewardType GetRootAsIIndependentSystemRewardType(ByteBuffer _bb, IIndependentSystemRewardType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IIndependentSystemRewardType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IIndependentSystemRewardType> CreateIIndependentSystemRewardType(FlatBufferBuilder builder, EIndependentSystemRewardType Type = EIndependentSystemRewardType.DarkTide)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIIndependentSystemRewardType(builder);
	}

	public static void StartIIndependentSystemRewardType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EIndependentSystemRewardType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IIndependentSystemRewardType> EndIIndependentSystemRewardType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IIndependentSystemRewardType>(builder.EndTable());
	}

	public IIndependentSystemRewardTypeT UnPack()
	{
		IIndependentSystemRewardTypeT independentSystemRewardTypeT = new IIndependentSystemRewardTypeT();
		UnPackTo(independentSystemRewardTypeT);
		return independentSystemRewardTypeT;
	}

	public void UnPackTo(IIndependentSystemRewardTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IIndependentSystemRewardType> Pack(FlatBufferBuilder builder, IIndependentSystemRewardTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIIndependentSystemRewardType(builder, _o.Type);
	}
}
