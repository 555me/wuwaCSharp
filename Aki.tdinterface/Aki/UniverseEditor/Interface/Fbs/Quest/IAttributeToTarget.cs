using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IAttributeToTarget : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAttributeToTarget Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAttributeToTarget.Health;
			}
			return (EAttributeToTarget)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAttributeToTarget GetRootAsIAttributeToTarget(ByteBuffer _bb)
	{
		return GetRootAsIAttributeToTarget(_bb, default);
	}

	public static IAttributeToTarget GetRootAsIAttributeToTarget(ByteBuffer _bb, IAttributeToTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAttributeToTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAttributeToTarget> CreateIAttributeToTarget(FlatBufferBuilder builder, EAttributeToTarget Type = EAttributeToTarget.Health)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIAttributeToTarget(builder);
	}

	public static void StartIAttributeToTarget(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EAttributeToTarget type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IAttributeToTarget> EndIAttributeToTarget(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAttributeToTarget>(builder.EndTable());
	}

	public IAttributeToTargetT UnPack()
	{
		IAttributeToTargetT attributeToTargetT = new IAttributeToTargetT();
		UnPackTo(attributeToTargetT);
		return attributeToTargetT;
	}

	public void UnPackTo(IAttributeToTargetT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IAttributeToTarget> Pack(FlatBufferBuilder builder, IAttributeToTargetT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAttributeToTarget(builder, _o.Type);
	}
}
