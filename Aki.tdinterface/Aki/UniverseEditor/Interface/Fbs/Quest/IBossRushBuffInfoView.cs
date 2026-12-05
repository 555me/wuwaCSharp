using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IBossRushBuffInfoView : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EInformationViewType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EInformationViewType.LevelPlay;
			}
			return (EInformationViewType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBossRushBuffInfoView GetRootAsIBossRushBuffInfoView(ByteBuffer _bb)
	{
		return GetRootAsIBossRushBuffInfoView(_bb, default);
	}

	public static IBossRushBuffInfoView GetRootAsIBossRushBuffInfoView(ByteBuffer _bb, IBossRushBuffInfoView obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBossRushBuffInfoView __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBossRushBuffInfoView> CreateIBossRushBuffInfoView(FlatBufferBuilder builder, EInformationViewType Type = EInformationViewType.LevelPlay)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIBossRushBuffInfoView(builder);
	}

	public static void StartIBossRushBuffInfoView(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EInformationViewType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IBossRushBuffInfoView> EndIBossRushBuffInfoView(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBossRushBuffInfoView>(builder.EndTable());
	}

	public IBossRushBuffInfoViewT UnPack()
	{
		IBossRushBuffInfoViewT bossRushBuffInfoViewT = new IBossRushBuffInfoViewT();
		UnPackTo(bossRushBuffInfoViewT);
		return bossRushBuffInfoViewT;
	}

	public void UnPackTo(IBossRushBuffInfoViewT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IBossRushBuffInfoView> Pack(FlatBufferBuilder builder, IBossRushBuffInfoViewT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBossRushBuffInfoView(builder, _o.Type);
	}
}
