using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public struct IEffectConfigBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEffectConfigType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEffectConfigType.Death;
			}
			return (EEffectConfigType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEffectConfigBase GetRootAsIEffectConfigBase(ByteBuffer _bb)
	{
		return GetRootAsIEffectConfigBase(_bb, default);
	}

	public static IEffectConfigBase GetRootAsIEffectConfigBase(ByteBuffer _bb, IEffectConfigBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEffectConfigBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEffectConfigBase> CreateIEffectConfigBase(FlatBufferBuilder builder, EEffectConfigType Type = EEffectConfigType.Death)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIEffectConfigBase(builder);
	}

	public static void StartIEffectConfigBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EEffectConfigType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IEffectConfigBase> EndIEffectConfigBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEffectConfigBase>(builder.EndTable());
	}

	public IEffectConfigBaseT UnPack()
	{
		IEffectConfigBaseT effectConfigBaseT = new IEffectConfigBaseT();
		UnPackTo(effectConfigBaseT);
		return effectConfigBaseT;
	}

	public void UnPackTo(IEffectConfigBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IEffectConfigBase> Pack(FlatBufferBuilder builder, IEffectConfigBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEffectConfigBase(builder, _o.Type);
	}
}
