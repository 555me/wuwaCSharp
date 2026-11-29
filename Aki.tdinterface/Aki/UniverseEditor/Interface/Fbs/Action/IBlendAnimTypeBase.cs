using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IBlendAnimTypeBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBlendAnimType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBlendAnimType.StateMachine;
			}
			return (EBlendAnimType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBlendAnimTypeBase GetRootAsIBlendAnimTypeBase(ByteBuffer _bb)
	{
		return GetRootAsIBlendAnimTypeBase(_bb, default);
	}

	public static IBlendAnimTypeBase GetRootAsIBlendAnimTypeBase(ByteBuffer _bb, IBlendAnimTypeBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBlendAnimTypeBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBlendAnimTypeBase> CreateIBlendAnimTypeBase(FlatBufferBuilder builder, EBlendAnimType Type = EBlendAnimType.StateMachine)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIBlendAnimTypeBase(builder);
	}

	public static void StartIBlendAnimTypeBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EBlendAnimType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IBlendAnimTypeBase> EndIBlendAnimTypeBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBlendAnimTypeBase>(builder.EndTable());
	}

	public IBlendAnimTypeBaseT UnPack()
	{
		IBlendAnimTypeBaseT blendAnimTypeBaseT = new IBlendAnimTypeBaseT();
		UnPackTo(blendAnimTypeBaseT);
		return blendAnimTypeBaseT;
	}

	public void UnPackTo(IBlendAnimTypeBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IBlendAnimTypeBase> Pack(FlatBufferBuilder builder, IBlendAnimTypeBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBlendAnimTypeBase(builder, _o.Type);
	}
}
