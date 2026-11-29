using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITransitionPopupStyle : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETransitionPopupStyleType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETransitionPopupStyleType.LeftTopTip;
			}
			return (ETransitionPopupStyleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITransitionPopupStyle GetRootAsITransitionPopupStyle(ByteBuffer _bb)
	{
		return GetRootAsITransitionPopupStyle(_bb, default);
	}

	public static ITransitionPopupStyle GetRootAsITransitionPopupStyle(ByteBuffer _bb, ITransitionPopupStyle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITransitionPopupStyle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITransitionPopupStyle> CreateITransitionPopupStyle(FlatBufferBuilder builder, ETransitionPopupStyleType Type = ETransitionPopupStyleType.LeftTopTip)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITransitionPopupStyle(builder);
	}

	public static void StartITransitionPopupStyle(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETransitionPopupStyleType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITransitionPopupStyle> EndITransitionPopupStyle(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITransitionPopupStyle>(builder.EndTable());
	}

	public ITransitionPopupStyleT UnPack()
	{
		ITransitionPopupStyleT transitionPopupStyleT = new ITransitionPopupStyleT();
		UnPackTo(transitionPopupStyleT);
		return transitionPopupStyleT;
	}

	public void UnPackTo(ITransitionPopupStyleT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITransitionPopupStyle> Pack(FlatBufferBuilder builder, ITransitionPopupStyleT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITransitionPopupStyle(builder, _o.Type);
	}
}
