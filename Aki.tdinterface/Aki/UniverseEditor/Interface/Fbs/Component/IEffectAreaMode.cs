using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IEffectAreaMode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEffectAreaType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEffectAreaType.BuffArea;
			}
			return (EEffectAreaType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEffectAreaMode GetRootAsIEffectAreaMode(ByteBuffer _bb)
	{
		return GetRootAsIEffectAreaMode(_bb, default);
	}

	public static IEffectAreaMode GetRootAsIEffectAreaMode(ByteBuffer _bb, IEffectAreaMode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEffectAreaMode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEffectAreaMode> CreateIEffectAreaMode(FlatBufferBuilder builder, EEffectAreaType Type = EEffectAreaType.BuffArea)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIEffectAreaMode(builder);
	}

	public static void StartIEffectAreaMode(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EEffectAreaType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IEffectAreaMode> EndIEffectAreaMode(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEffectAreaMode>(builder.EndTable());
	}

	public IEffectAreaModeT UnPack()
	{
		IEffectAreaModeT effectAreaModeT = new IEffectAreaModeT();
		UnPackTo(effectAreaModeT);
		return effectAreaModeT;
	}

	public void UnPackTo(IEffectAreaModeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IEffectAreaMode> Pack(FlatBufferBuilder builder, IEffectAreaModeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEffectAreaMode(builder, _o.Type);
	}
}
