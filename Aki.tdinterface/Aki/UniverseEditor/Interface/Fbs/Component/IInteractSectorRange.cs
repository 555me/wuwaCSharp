using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IInteractSectorRange : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float Begin
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float End
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IInteractSectorRange GetRootAsIInteractSectorRange(ByteBuffer _bb)
	{
		return GetRootAsIInteractSectorRange(_bb, default);
	}

	public static IInteractSectorRange GetRootAsIInteractSectorRange(ByteBuffer _bb, IInteractSectorRange obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInteractSectorRange __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IInteractSectorRange> CreateIInteractSectorRange(FlatBufferBuilder builder, float Begin = 0f, float End = 0f)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEnd(builder, End);
		AddBegin(builder, Begin);
		return EndIInteractSectorRange(builder);
	}

	public static void StartIInteractSectorRange(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddBegin(FlatBufferBuilder builder, float begin)
	{
		builder.AddFloat(0, begin, 0.0);
	}

	public static void AddEnd(FlatBufferBuilder builder, float end)
	{
		builder.AddFloat(1, end, 0.0);
	}

	public static Offset<IInteractSectorRange> EndIInteractSectorRange(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInteractSectorRange>(builder.EndTable());
	}

	public IInteractSectorRangeT UnPack()
	{
		IInteractSectorRangeT interactSectorRangeT = new IInteractSectorRangeT();
		UnPackTo(interactSectorRangeT);
		return interactSectorRangeT;
	}

	public void UnPackTo(IInteractSectorRangeT _o)
	{
		_o.Begin = Begin;
		_o.End = End;
	}

	public static Offset<IInteractSectorRange> Pack(FlatBufferBuilder builder, IInteractSectorRangeT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIInteractSectorRange(builder, _o.Begin, _o.End);
	}
}
