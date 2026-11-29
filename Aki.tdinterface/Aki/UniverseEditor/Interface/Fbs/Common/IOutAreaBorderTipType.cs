using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IOutAreaBorderTipType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EOutAreaBorderTipType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EOutAreaBorderTipType.DownTimeTextTip;
			}
			return (EOutAreaBorderTipType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IOutAreaBorderTipType GetRootAsIOutAreaBorderTipType(ByteBuffer _bb)
	{
		return GetRootAsIOutAreaBorderTipType(_bb, default);
	}

	public static IOutAreaBorderTipType GetRootAsIOutAreaBorderTipType(ByteBuffer _bb, IOutAreaBorderTipType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOutAreaBorderTipType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IOutAreaBorderTipType> CreateIOutAreaBorderTipType(FlatBufferBuilder builder, EOutAreaBorderTipType Type = EOutAreaBorderTipType.DownTimeTextTip)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIOutAreaBorderTipType(builder);
	}

	public static void StartIOutAreaBorderTipType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EOutAreaBorderTipType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IOutAreaBorderTipType> EndIOutAreaBorderTipType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOutAreaBorderTipType>(builder.EndTable());
	}

	public IOutAreaBorderTipTypeT UnPack()
	{
		IOutAreaBorderTipTypeT outAreaBorderTipTypeT = new IOutAreaBorderTipTypeT();
		UnPackTo(outAreaBorderTipTypeT);
		return outAreaBorderTipTypeT;
	}

	public void UnPackTo(IOutAreaBorderTipTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IOutAreaBorderTipType> Pack(FlatBufferBuilder builder, IOutAreaBorderTipTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIOutAreaBorderTipType(builder, _o.Type);
	}
}
