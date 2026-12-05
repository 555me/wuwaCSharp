using System;
using Aki.UniverseEditor.Interface.Fbs.Match;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IBossStateViewConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBossStateViewType BossStateViewType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBossStateViewType.None;
			}
			return (EBossStateViewType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IDoubleViewBossStateViewStyle? BossStateViewStyle
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IDoubleViewBossStateViewStyle).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string TidBossSubTitle
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public EBossStateInfoShowType BossStateInfoShowType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EBossStateInfoShowType.Common;
			}
			return (EBossStateInfoShowType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string TidLevelText
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool OnlyShowInBattleState
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int ShowDistance
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBossStateViewConfig GetRootAsIBossStateViewConfig(ByteBuffer _bb)
	{
		return GetRootAsIBossStateViewConfig(_bb, default);
	}

	public static IBossStateViewConfig GetRootAsIBossStateViewConfig(ByteBuffer _bb, IBossStateViewConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBossStateViewConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidBossSubTitleBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetTidBossSubTitleArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public Span<byte> GetTidLevelTextBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetTidLevelTextArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public static Offset<IBossStateViewConfig> CreateIBossStateViewConfig(FlatBufferBuilder builder, EBossStateViewType BossStateViewType = EBossStateViewType.None, Offset<IDoubleViewBossStateViewStyle> BossStateViewStyleOffset = default(Offset<IDoubleViewBossStateViewStyle>), StringOffset TidBossSubTitleOffset = default(StringOffset), EBossStateInfoShowType BossStateInfoShowType = EBossStateInfoShowType.Common, StringOffset TidLevelTextOffset = default(StringOffset), bool OnlyShowInBattleState = false, int ShowDistance = 0, byte NullMask = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddShowDistance(builder, ShowDistance);
		AddTidLevelText(builder, TidLevelTextOffset);
		AddTidBossSubTitle(builder, TidBossSubTitleOffset);
		AddBossStateViewStyle(builder, BossStateViewStyleOffset);
		AddNullMask(builder, NullMask);
		AddOnlyShowInBattleState(builder, OnlyShowInBattleState);
		AddBossStateInfoShowType(builder, BossStateInfoShowType);
		AddBossStateViewType(builder, BossStateViewType);
		return EndIBossStateViewConfig(builder);
	}

	public static void StartIBossStateViewConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddBossStateViewType(FlatBufferBuilder builder, EBossStateViewType bossStateViewType)
	{
		builder.AddByte(0, (byte)bossStateViewType, (byte)0);
	}

	public static void AddBossStateViewStyle(FlatBufferBuilder builder, Offset<IDoubleViewBossStateViewStyle> bossStateViewStyleOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, bossStateViewStyleOffset.Value, 0);
	}

	public static void AddTidBossSubTitle(FlatBufferBuilder builder, StringOffset tidBossSubTitleOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, tidBossSubTitleOffset.Value, 0);
	}

	public static void AddBossStateInfoShowType(FlatBufferBuilder builder, EBossStateInfoShowType bossStateInfoShowType)
	{
		builder.AddByte(3, (byte)bossStateInfoShowType, (byte)0);
	}

	public static void AddTidLevelText(FlatBufferBuilder builder, StringOffset tidLevelTextOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, tidLevelTextOffset.Value, 0);
	}

	public static void AddOnlyShowInBattleState(FlatBufferBuilder builder, bool onlyShowInBattleState)
	{
		builder.AddBool(5, onlyShowInBattleState, false);
	}

	public static void AddShowDistance(FlatBufferBuilder builder, int showDistance)
	{
		builder.AddInt(6, showDistance, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<IBossStateViewConfig> EndIBossStateViewConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBossStateViewConfig>(builder.EndTable());
	}

	public IBossStateViewConfigT UnPack()
	{
		IBossStateViewConfigT bossStateViewConfigT = new IBossStateViewConfigT();
		UnPackTo(bossStateViewConfigT);
		return bossStateViewConfigT;
	}

	public void UnPackTo(IBossStateViewConfigT _o)
	{
		_o.BossStateViewType = BossStateViewType;
		_o.BossStateViewStyle = (BossStateViewStyle.HasValue ? BossStateViewStyle.Value.UnPack() : null);
		_o.TidBossSubTitle = TidBossSubTitle;
		_o.BossStateInfoShowType = BossStateInfoShowType;
		_o.TidLevelText = TidLevelText;
		_o.OnlyShowInBattleState = OnlyShowInBattleState;
		_o.ShowDistance = ShowDistance;
		_o.NullMask = NullMask;
	}

	public static Offset<IBossStateViewConfig> Pack(FlatBufferBuilder builder, IBossStateViewConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IDoubleViewBossStateViewStyle> bossStateViewStyleOffset = ((_o.BossStateViewStyle == null) ? default(Offset<IDoubleViewBossStateViewStyle>) : IDoubleViewBossStateViewStyle.Pack(builder, _o.BossStateViewStyle));
		StringOffset tidBossSubTitleOffset = ((_o.TidBossSubTitle == null) ? default(StringOffset) : builder.CreateString(_o.TidBossSubTitle));
		StringOffset tidLevelTextOffset = ((_o.TidLevelText == null) ? default(StringOffset) : builder.CreateString(_o.TidLevelText));
		return CreateIBossStateViewConfig(builder, _o.BossStateViewType, bossStateViewStyleOffset, tidBossSubTitleOffset, _o.BossStateInfoShowType, tidLevelTextOffset, _o.OnlyShowInBattleState, _o.ShowDistance, _o.NullMask);
	}
}
