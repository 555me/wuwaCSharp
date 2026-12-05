using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IOutAreaBorderEffectType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EOutAreaBorderEffectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EOutAreaBorderEffectType.BuffId;
			}
			return (EOutAreaBorderEffectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IOutAreaBorderEffectType GetRootAsIOutAreaBorderEffectType(ByteBuffer _bb)
	{
		return GetRootAsIOutAreaBorderEffectType(_bb, default);
	}

	public static IOutAreaBorderEffectType GetRootAsIOutAreaBorderEffectType(ByteBuffer _bb, IOutAreaBorderEffectType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOutAreaBorderEffectType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IOutAreaBorderEffectType> CreateIOutAreaBorderEffectType(FlatBufferBuilder builder, EOutAreaBorderEffectType Type = EOutAreaBorderEffectType.BuffId)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIOutAreaBorderEffectType(builder);
	}

	public static void StartIOutAreaBorderEffectType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EOutAreaBorderEffectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IOutAreaBorderEffectType> EndIOutAreaBorderEffectType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOutAreaBorderEffectType>(builder.EndTable());
	}

	public IOutAreaBorderEffectTypeT UnPack()
	{
		IOutAreaBorderEffectTypeT outAreaBorderEffectTypeT = new IOutAreaBorderEffectTypeT();
		UnPackTo(outAreaBorderEffectTypeT);
		return outAreaBorderEffectTypeT;
	}

	public void UnPackTo(IOutAreaBorderEffectTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IOutAreaBorderEffectType> Pack(FlatBufferBuilder builder, IOutAreaBorderEffectTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIOutAreaBorderEffectType(builder, _o.Type);
	}
}
