using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITransitionPopupArtTextTypeBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETransitionPopupArtTextType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETransitionPopupArtTextType.YuanCheng;
			}
			return (ETransitionPopupArtTextType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITransitionPopupArtTextTypeBase GetRootAsITransitionPopupArtTextTypeBase(ByteBuffer _bb)
	{
		return GetRootAsITransitionPopupArtTextTypeBase(_bb, default);
	}

	public static ITransitionPopupArtTextTypeBase GetRootAsITransitionPopupArtTextTypeBase(ByteBuffer _bb, ITransitionPopupArtTextTypeBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITransitionPopupArtTextTypeBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITransitionPopupArtTextTypeBase> CreateITransitionPopupArtTextTypeBase(FlatBufferBuilder builder, ETransitionPopupArtTextType Type = ETransitionPopupArtTextType.YuanCheng)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITransitionPopupArtTextTypeBase(builder);
	}

	public static void StartITransitionPopupArtTextTypeBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETransitionPopupArtTextType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITransitionPopupArtTextTypeBase> EndITransitionPopupArtTextTypeBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITransitionPopupArtTextTypeBase>(builder.EndTable());
	}

	public ITransitionPopupArtTextTypeBaseT UnPack()
	{
		ITransitionPopupArtTextTypeBaseT transitionPopupArtTextTypeBaseT = new ITransitionPopupArtTextTypeBaseT();
		UnPackTo(transitionPopupArtTextTypeBaseT);
		return transitionPopupArtTextTypeBaseT;
	}

	public void UnPackTo(ITransitionPopupArtTextTypeBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITransitionPopupArtTextTypeBase> Pack(FlatBufferBuilder builder, ITransitionPopupArtTextTypeBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITransitionPopupArtTextTypeBase(builder, _o.Type);
	}
}
