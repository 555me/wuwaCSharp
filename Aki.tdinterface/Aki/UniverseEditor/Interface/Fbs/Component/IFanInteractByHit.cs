using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFanInteractByHit : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFanInteractType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFanInteractType.Hit;
			}
			return (EFanInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFanInteractByHit GetRootAsIFanInteractByHit(ByteBuffer _bb)
	{
		return GetRootAsIFanInteractByHit(_bb, default);
	}

	public static IFanInteractByHit GetRootAsIFanInteractByHit(ByteBuffer _bb, IFanInteractByHit obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFanInteractByHit __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFanInteractByHit> CreateIFanInteractByHit(FlatBufferBuilder builder, EFanInteractType Type = EFanInteractType.Hit)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIFanInteractByHit(builder);
	}

	public static void StartIFanInteractByHit(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EFanInteractType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IFanInteractByHit> EndIFanInteractByHit(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFanInteractByHit>(builder.EndTable());
	}

	public IFanInteractByHitT UnPack()
	{
		IFanInteractByHitT fanInteractByHitT = new IFanInteractByHitT();
		UnPackTo(fanInteractByHitT);
		return fanInteractByHitT;
	}

	public void UnPackTo(IFanInteractByHitT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IFanInteractByHit> Pack(FlatBufferBuilder builder, IFanInteractByHitT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFanInteractByHit(builder, _o.Type);
	}
}
