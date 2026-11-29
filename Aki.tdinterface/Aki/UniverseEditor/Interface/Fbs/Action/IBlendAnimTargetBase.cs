using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IBlendAnimTargetBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBlendAnimTarget Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBlendAnimTarget.Player;
			}
			return (EBlendAnimTarget)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBlendAnimTargetBase GetRootAsIBlendAnimTargetBase(ByteBuffer _bb)
	{
		return GetRootAsIBlendAnimTargetBase(_bb, default);
	}

	public static IBlendAnimTargetBase GetRootAsIBlendAnimTargetBase(ByteBuffer _bb, IBlendAnimTargetBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBlendAnimTargetBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBlendAnimTargetBase> CreateIBlendAnimTargetBase(FlatBufferBuilder builder, EBlendAnimTarget Type = EBlendAnimTarget.Player)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIBlendAnimTargetBase(builder);
	}

	public static void StartIBlendAnimTargetBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EBlendAnimTarget type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IBlendAnimTargetBase> EndIBlendAnimTargetBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBlendAnimTargetBase>(builder.EndTable());
	}

	public IBlendAnimTargetBaseT UnPack()
	{
		IBlendAnimTargetBaseT blendAnimTargetBaseT = new IBlendAnimTargetBaseT();
		UnPackTo(blendAnimTargetBaseT);
		return blendAnimTargetBaseT;
	}

	public void UnPackTo(IBlendAnimTargetBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IBlendAnimTargetBase> Pack(FlatBufferBuilder builder, IBlendAnimTargetBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBlendAnimTargetBase(builder, _o.Type);
	}
}
