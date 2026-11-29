using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDynamicAttachTarget : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAttachType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAttachType.Actor;
			}
			return (EAttachType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDynamicAttachTarget GetRootAsIDynamicAttachTarget(ByteBuffer _bb)
	{
		return GetRootAsIDynamicAttachTarget(_bb, default);
	}

	public static IDynamicAttachTarget GetRootAsIDynamicAttachTarget(ByteBuffer _bb, IDynamicAttachTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDynamicAttachTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDynamicAttachTarget> CreateIDynamicAttachTarget(FlatBufferBuilder builder, EAttachType Type = EAttachType.Actor)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIDynamicAttachTarget(builder);
	}

	public static void StartIDynamicAttachTarget(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EAttachType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IDynamicAttachTarget> EndIDynamicAttachTarget(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDynamicAttachTarget>(builder.EndTable());
	}

	public IDynamicAttachTargetT UnPack()
	{
		IDynamicAttachTargetT dynamicAttachTargetT = new IDynamicAttachTargetT();
		UnPackTo(dynamicAttachTargetT);
		return dynamicAttachTargetT;
	}

	public void UnPackTo(IDynamicAttachTargetT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IDynamicAttachTarget> Pack(FlatBufferBuilder builder, IDynamicAttachTargetT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDynamicAttachTarget(builder, _o.Type);
	}
}
