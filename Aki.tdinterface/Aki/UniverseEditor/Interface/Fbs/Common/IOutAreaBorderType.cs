using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IOutAreaBorderType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EOutAreaBorderType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EOutAreaBorderType.TeleportTimer;
			}
			return (EOutAreaBorderType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IOutAreaBorderType GetRootAsIOutAreaBorderType(ByteBuffer _bb)
	{
		return GetRootAsIOutAreaBorderType(_bb, default);
	}

	public static IOutAreaBorderType GetRootAsIOutAreaBorderType(ByteBuffer _bb, IOutAreaBorderType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOutAreaBorderType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IOutAreaBorderType> CreateIOutAreaBorderType(FlatBufferBuilder builder, EOutAreaBorderType Type = EOutAreaBorderType.TeleportTimer)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIOutAreaBorderType(builder);
	}

	public static void StartIOutAreaBorderType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EOutAreaBorderType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IOutAreaBorderType> EndIOutAreaBorderType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOutAreaBorderType>(builder.EndTable());
	}

	public IOutAreaBorderTypeT UnPack()
	{
		IOutAreaBorderTypeT outAreaBorderTypeT = new IOutAreaBorderTypeT();
		UnPackTo(outAreaBorderTypeT);
		return outAreaBorderTypeT;
	}

	public void UnPackTo(IOutAreaBorderTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IOutAreaBorderType> Pack(FlatBufferBuilder builder, IOutAreaBorderTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIOutAreaBorderType(builder, _o.Type);
	}
}
