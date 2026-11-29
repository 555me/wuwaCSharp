using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDurationInteract : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float Duration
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDurationInteract GetRootAsIDurationInteract(ByteBuffer _bb)
	{
		return GetRootAsIDurationInteract(_bb, default);
	}

	public static IDurationInteract GetRootAsIDurationInteract(ByteBuffer _bb, IDurationInteract obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDurationInteract __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDurationInteract> CreateIDurationInteract(FlatBufferBuilder builder, float Duration = 0f)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddDuration(builder, Duration);
		return EndIDurationInteract(builder);
	}

	public static void StartIDurationInteract(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddDuration(FlatBufferBuilder builder, float duration)
	{
		builder.AddFloat(0, duration, 0.0);
	}

	public static Offset<IDurationInteract> EndIDurationInteract(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDurationInteract>(builder.EndTable());
	}

	public IDurationInteractT UnPack()
	{
		IDurationInteractT durationInteractT = new IDurationInteractT();
		UnPackTo(durationInteractT);
		return durationInteractT;
	}

	public void UnPackTo(IDurationInteractT _o)
	{
		_o.Duration = Duration;
	}

	public static Offset<IDurationInteract> Pack(FlatBufferBuilder builder, IDurationInteractT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDurationInteract(builder, _o.Duration);
	}
}
