using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IHitLogicType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EHitLogicType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EHitLogicType.ChangeNextState;
			}
			return (EHitLogicType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IHitLogicType GetRootAsIHitLogicType(ByteBuffer _bb)
	{
		return GetRootAsIHitLogicType(_bb, default);
	}

	public static IHitLogicType GetRootAsIHitLogicType(ByteBuffer _bb, IHitLogicType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHitLogicType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHitLogicType> CreateIHitLogicType(FlatBufferBuilder builder, EHitLogicType Type = EHitLogicType.ChangeNextState)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIHitLogicType(builder);
	}

	public static void StartIHitLogicType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EHitLogicType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IHitLogicType> EndIHitLogicType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHitLogicType>(builder.EndTable());
	}

	public IHitLogicTypeT UnPack()
	{
		IHitLogicTypeT hitLogicTypeT = new IHitLogicTypeT();
		UnPackTo(hitLogicTypeT);
		return hitLogicTypeT;
	}

	public void UnPackTo(IHitLogicTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IHitLogicType> Pack(FlatBufferBuilder builder, IHitLogicTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIHitLogicType(builder, _o.Type);
	}
}
