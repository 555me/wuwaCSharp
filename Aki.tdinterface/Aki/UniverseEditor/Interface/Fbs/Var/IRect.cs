using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IRect : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IVector2? Min
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IVector2).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVector2? Max
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVector2).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRect GetRootAsIRect(ByteBuffer _bb)
	{
		return GetRootAsIRect(_bb, default);
	}

	public static IRect GetRootAsIRect(ByteBuffer _bb, IRect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRect> CreateIRect(FlatBufferBuilder builder, Offset<IVector2> MinOffset = default(Offset<IVector2>), Offset<IVector2> MaxOffset = default(Offset<IVector2>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMax(builder, MaxOffset);
		AddMin(builder, MinOffset);
		return EndIRect(builder);
	}

	public static void StartIRect(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddMin(FlatBufferBuilder builder, Offset<IVector2> minOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, minOffset.Value, 0);
	}

	public static void AddMax(FlatBufferBuilder builder, Offset<IVector2> maxOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, maxOffset.Value, 0);
	}

	public static Offset<IRect> EndIRect(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRect>(builder.EndTable());
	}

	public IRectT UnPack()
	{
		IRectT rectT = new IRectT();
		UnPackTo(rectT);
		return rectT;
	}

	public void UnPackTo(IRectT _o)
	{
		_o.Min = (Min.HasValue ? Min.Value.UnPack() : null);
		_o.Max = (Max.HasValue ? Max.Value.UnPack() : null);
	}

	public static Offset<IRect> Pack(FlatBufferBuilder builder, IRectT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVector2> minOffset = ((_o.Min == null) ? default(Offset<IVector2>) : IVector2.Pack(builder, _o.Min));
		Offset<IVector2> maxOffset = ((_o.Max == null) ? default(Offset<IVector2>) : IVector2.Pack(builder, _o.Max));
		return CreateIRect(builder, minOffset, maxOffset);
	}
}
