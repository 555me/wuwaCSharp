using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITeleportToLatestResetPoint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ITeleportToLatestResetPointDirectly? Option
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(ITeleportToLatestResetPointDirectly).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITeleportToLatestResetPoint GetRootAsITeleportToLatestResetPoint(ByteBuffer _bb)
	{
		return GetRootAsITeleportToLatestResetPoint(_bb, default);
	}

	public static ITeleportToLatestResetPoint GetRootAsITeleportToLatestResetPoint(ByteBuffer _bb, ITeleportToLatestResetPoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITeleportToLatestResetPoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITeleportToLatestResetPoint> CreateITeleportToLatestResetPoint(FlatBufferBuilder builder, Offset<ITeleportToLatestResetPointDirectly> OptionOffset = default(Offset<ITeleportToLatestResetPointDirectly>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddOption(builder, OptionOffset);
		return EndITeleportToLatestResetPoint(builder);
	}

	public static void StartITeleportToLatestResetPoint(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddOption(FlatBufferBuilder builder, Offset<ITeleportToLatestResetPointDirectly> optionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, optionOffset.Value, 0);
	}

	public static Offset<ITeleportToLatestResetPoint> EndITeleportToLatestResetPoint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITeleportToLatestResetPoint>(builder.EndTable());
	}

	public ITeleportToLatestResetPointT UnPack()
	{
		ITeleportToLatestResetPointT teleportToLatestResetPointT = new ITeleportToLatestResetPointT();
		UnPackTo(teleportToLatestResetPointT);
		return teleportToLatestResetPointT;
	}

	public void UnPackTo(ITeleportToLatestResetPointT _o)
	{
		_o.Option = (Option.HasValue ? Option.Value.UnPack() : null);
	}

	public static Offset<ITeleportToLatestResetPoint> Pack(FlatBufferBuilder builder, ITeleportToLatestResetPointT _o)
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
		Offset<ITeleportToLatestResetPointDirectly> optionOffset = ((_o.Option == null) ? default(Offset<ITeleportToLatestResetPointDirectly>) : ITeleportToLatestResetPointDirectly.Pack(builder, _o.Option));
		return CreateITeleportToLatestResetPoint(builder, optionOffset);
	}
}
