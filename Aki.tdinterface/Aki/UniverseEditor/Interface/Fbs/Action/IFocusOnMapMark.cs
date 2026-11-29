using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFocusOnMapMark : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMapMarkType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMapMarkType.Custom;
			}
			return (EMapMarkType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFocusOnMapMark GetRootAsIFocusOnMapMark(ByteBuffer _bb)
	{
		return GetRootAsIFocusOnMapMark(_bb, default);
	}

	public static IFocusOnMapMark GetRootAsIFocusOnMapMark(ByteBuffer _bb, IFocusOnMapMark obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFocusOnMapMark __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFocusOnMapMark> CreateIFocusOnMapMark(FlatBufferBuilder builder, EMapMarkType Type = EMapMarkType.Custom)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIFocusOnMapMark(builder);
	}

	public static void StartIFocusOnMapMark(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EMapMarkType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IFocusOnMapMark> EndIFocusOnMapMark(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFocusOnMapMark>(builder.EndTable());
	}

	public IFocusOnMapMarkT UnPack()
	{
		IFocusOnMapMarkT focusOnMapMarkT = new IFocusOnMapMarkT();
		UnPackTo(focusOnMapMarkT);
		return focusOnMapMarkT;
	}

	public void UnPackTo(IFocusOnMapMarkT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IFocusOnMapMark> Pack(FlatBufferBuilder builder, IFocusOnMapMarkT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFocusOnMapMark(builder, _o.Type);
	}
}
