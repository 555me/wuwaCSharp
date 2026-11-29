using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITalkItemAutoPlayConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ITalkItemDisableAutoSelectOptionGroup? DisableAutoSelectOptionGroup
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(ITalkItemDisableAutoSelectOptionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITalkItemAutoPlayConfig GetRootAsITalkItemAutoPlayConfig(ByteBuffer _bb)
	{
		return GetRootAsITalkItemAutoPlayConfig(_bb, default);
	}

	public static ITalkItemAutoPlayConfig GetRootAsITalkItemAutoPlayConfig(ByteBuffer _bb, ITalkItemAutoPlayConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITalkItemAutoPlayConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITalkItemAutoPlayConfig> CreateITalkItemAutoPlayConfig(FlatBufferBuilder builder, Offset<ITalkItemDisableAutoSelectOptionGroup> DisableAutoSelectOptionGroupOffset = default(Offset<ITalkItemDisableAutoSelectOptionGroup>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddDisableAutoSelectOptionGroup(builder, DisableAutoSelectOptionGroupOffset);
		return EndITalkItemAutoPlayConfig(builder);
	}

	public static void StartITalkItemAutoPlayConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddDisableAutoSelectOptionGroup(FlatBufferBuilder builder, Offset<ITalkItemDisableAutoSelectOptionGroup> disableAutoSelectOptionGroupOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, disableAutoSelectOptionGroupOffset.Value, 0);
	}

	public static Offset<ITalkItemAutoPlayConfig> EndITalkItemAutoPlayConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITalkItemAutoPlayConfig>(builder.EndTable());
	}

	public ITalkItemAutoPlayConfigT UnPack()
	{
		ITalkItemAutoPlayConfigT talkItemAutoPlayConfigT = new ITalkItemAutoPlayConfigT();
		UnPackTo(talkItemAutoPlayConfigT);
		return talkItemAutoPlayConfigT;
	}

	public void UnPackTo(ITalkItemAutoPlayConfigT _o)
	{
		_o.DisableAutoSelectOptionGroup = (DisableAutoSelectOptionGroup.HasValue ? DisableAutoSelectOptionGroup.Value.UnPack() : null);
	}

	public static Offset<ITalkItemAutoPlayConfig> Pack(FlatBufferBuilder builder, ITalkItemAutoPlayConfigT _o)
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
		Offset<ITalkItemDisableAutoSelectOptionGroup> disableAutoSelectOptionGroupOffset = ((_o.DisableAutoSelectOptionGroup == null) ? default(Offset<ITalkItemDisableAutoSelectOptionGroup>) : ITalkItemDisableAutoSelectOptionGroup.Pack(builder, _o.DisableAutoSelectOptionGroup));
		return CreateITalkItemAutoPlayConfig(builder, disableAutoSelectOptionGroupOffset);
	}
}
