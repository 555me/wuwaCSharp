using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICondition2 : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICondition2 GetRootAsICondition2(ByteBuffer _bb)
	{
		return GetRootAsICondition2(_bb, default);
	}

	public static ICondition2 GetRootAsICondition2(ByteBuffer _bb, ICondition2 obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICondition2 __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICondition2> CreateICondition2(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndICondition2(builder);
	}

	public static void StartICondition2(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ICondition2> EndICondition2(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICondition2>(builder.EndTable());
	}

	public ICondition2T UnPack()
	{
		ICondition2T condition2T = new ICondition2T();
		UnPackTo(condition2T);
		return condition2T;
	}

	public void UnPackTo(ICondition2T _o)
	{
		_o.Type = Type;
	}

	public static Offset<ICondition2> Pack(FlatBufferBuilder builder, ICondition2T _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICondition2(builder, _o.Type);
	}
}
