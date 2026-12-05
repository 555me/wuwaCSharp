using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDynamicLevelPlayTypeBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDynamicLevelPlayType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDynamicLevelPlayType.DarkTide;
			}
			return (EDynamicLevelPlayType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDynamicLevelPlayTypeBase GetRootAsIDynamicLevelPlayTypeBase(ByteBuffer _bb)
	{
		return GetRootAsIDynamicLevelPlayTypeBase(_bb, default);
	}

	public static IDynamicLevelPlayTypeBase GetRootAsIDynamicLevelPlayTypeBase(ByteBuffer _bb, IDynamicLevelPlayTypeBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDynamicLevelPlayTypeBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDynamicLevelPlayTypeBase> CreateIDynamicLevelPlayTypeBase(FlatBufferBuilder builder, EDynamicLevelPlayType Type = EDynamicLevelPlayType.DarkTide)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIDynamicLevelPlayTypeBase(builder);
	}

	public static void StartIDynamicLevelPlayTypeBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EDynamicLevelPlayType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IDynamicLevelPlayTypeBase> EndIDynamicLevelPlayTypeBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDynamicLevelPlayTypeBase>(builder.EndTable());
	}

	public IDynamicLevelPlayTypeBaseT UnPack()
	{
		IDynamicLevelPlayTypeBaseT dynamicLevelPlayTypeBaseT = new IDynamicLevelPlayTypeBaseT();
		UnPackTo(dynamicLevelPlayTypeBaseT);
		return dynamicLevelPlayTypeBaseT;
	}

	public void UnPackTo(IDynamicLevelPlayTypeBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IDynamicLevelPlayTypeBase> Pack(FlatBufferBuilder builder, IDynamicLevelPlayTypeBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDynamicLevelPlayTypeBase(builder, _o.Type);
	}
}
