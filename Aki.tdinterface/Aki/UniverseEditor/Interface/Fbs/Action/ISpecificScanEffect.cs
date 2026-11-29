using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISpecificScanEffect : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESpecificScanType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESpecificScanType.None;
			}
			return (ESpecificScanType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISpecificScanEffect GetRootAsISpecificScanEffect(ByteBuffer _bb)
	{
		return GetRootAsISpecificScanEffect(_bb, default);
	}

	public static ISpecificScanEffect GetRootAsISpecificScanEffect(ByteBuffer _bb, ISpecificScanEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISpecificScanEffect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISpecificScanEffect> CreateISpecificScanEffect(FlatBufferBuilder builder, ESpecificScanType Type = ESpecificScanType.None)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISpecificScanEffect(builder);
	}

	public static void StartISpecificScanEffect(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESpecificScanType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISpecificScanEffect> EndISpecificScanEffect(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISpecificScanEffect>(builder.EndTable());
	}

	public ISpecificScanEffectT UnPack()
	{
		ISpecificScanEffectT specificScanEffectT = new ISpecificScanEffectT();
		UnPackTo(specificScanEffectT);
		return specificScanEffectT;
	}

	public void UnPackTo(ISpecificScanEffectT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISpecificScanEffect> Pack(FlatBufferBuilder builder, ISpecificScanEffectT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISpecificScanEffect(builder, _o.Type);
	}
}
