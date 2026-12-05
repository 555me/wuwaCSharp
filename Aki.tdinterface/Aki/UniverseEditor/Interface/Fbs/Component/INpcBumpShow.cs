using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INpcBumpShow : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public INpcPerformBubble? BumpBubble
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(INpcPerformBubble).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static INpcBumpShow GetRootAsINpcBumpShow(ByteBuffer _bb)
	{
		return GetRootAsINpcBumpShow(_bb, default);
	}

	public static INpcBumpShow GetRootAsINpcBumpShow(ByteBuffer _bb, INpcBumpShow obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcBumpShow __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<INpcBumpShow> CreateINpcBumpShow(FlatBufferBuilder builder, Offset<INpcPerformBubble> BumpBubbleOffset = default(Offset<INpcPerformBubble>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddBumpBubble(builder, BumpBubbleOffset);
		return EndINpcBumpShow(builder);
	}

	public static void StartINpcBumpShow(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddBumpBubble(FlatBufferBuilder builder, Offset<INpcPerformBubble> bumpBubbleOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, bumpBubbleOffset.Value, 0);
	}

	public static Offset<INpcBumpShow> EndINpcBumpShow(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcBumpShow>(builder.EndTable());
	}

	public INpcBumpShowT UnPack()
	{
		INpcBumpShowT npcBumpShowT = new INpcBumpShowT();
		UnPackTo(npcBumpShowT);
		return npcBumpShowT;
	}

	public void UnPackTo(INpcBumpShowT _o)
	{
		_o.BumpBubble = (BumpBubble.HasValue ? BumpBubble.Value.UnPack() : null);
	}

	public static Offset<INpcBumpShow> Pack(FlatBufferBuilder builder, INpcBumpShowT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<INpcPerformBubble> bumpBubbleOffset = ((_o.BumpBubble == null) ? default(Offset<INpcPerformBubble>) : INpcPerformBubble.Pack(builder, _o.BumpBubble));
		return CreateINpcBumpShow(builder, bumpBubbleOffset);
	}
}
