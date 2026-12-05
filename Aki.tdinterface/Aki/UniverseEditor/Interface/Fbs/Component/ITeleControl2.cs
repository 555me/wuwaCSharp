using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Match;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITeleControl2 : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ITeleControlBaseCfg? BaseCfg
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ITeleControlBaseCfg).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISearchTargetCfg? SearchTargetCfg
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ISearchTargetCfg).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IBulletCfg? BulletCfg
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IBulletCfg).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IDestroyCfg? DestroyCfg
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IDestroyCfg).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IHoldCfg? HoldCfg
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IHoldCfg).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IThrowCfg? ThrowCfg
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(IThrowCfg).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int PlayerStateRestritionId
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MatchRoleOptionTypeLength
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int MatchRoleOptionLength
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public TTeleCtrlTriggerConfig TriggerCfgType
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return TTeleCtrlTriggerConfig.NONE;
			}
			return (TTeleCtrlTriggerConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(28);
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

	public static ITeleControl2 GetRootAsITeleControl2(ByteBuffer _bb)
	{
		return GetRootAsITeleControl2(_bb, default);
	}

	public static ITeleControl2 GetRootAsITeleControl2(ByteBuffer _bb, ITeleControl2 obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITeleControl2 __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TMatchRoleOption MatchRoleOptionType(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return TMatchRoleOption.NONE;
		}
		return (TMatchRoleOption)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TMatchRoleOption> GetMatchRoleOptionTypeBytes()
	{
		return __p.__vector_as_span<TMatchRoleOption>(20, 1);
	}

	public TMatchRoleOption[] GetMatchRoleOptionTypeArray()
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TMatchRoleOption[] array = new TMatchRoleOption[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TMatchRoleOption)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? MatchRoleOption<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public TTable? TriggerCfg<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IMechascoutExplosiveBarrelTriggerConfig TriggerCfgAsIMechascoutExplosiveBarrelTriggerConfig()
	{
		return this.TriggerCfg<IMechascoutExplosiveBarrelTriggerConfig>().Value;
	}

	public IMechascoutJavelinTriggerConfig TriggerCfgAsIMechascoutJavelinTriggerConfig()
	{
		return this.TriggerCfg<IMechascoutJavelinTriggerConfig>().Value;
	}

	public static Offset<ITeleControl2> CreateITeleControl2(FlatBufferBuilder builder, bool Disabled = false, Offset<ITeleControlBaseCfg> BaseCfgOffset = default(Offset<ITeleControlBaseCfg>), Offset<ISearchTargetCfg> SearchTargetCfgOffset = default(Offset<ISearchTargetCfg>), Offset<IBulletCfg> BulletCfgOffset = default(Offset<IBulletCfg>), Offset<IDestroyCfg> DestroyCfgOffset = default(Offset<IDestroyCfg>), Offset<IHoldCfg> HoldCfgOffset = default(Offset<IHoldCfg>), Offset<IThrowCfg> ThrowCfgOffset = default(Offset<IThrowCfg>), int PlayerStateRestritionId = 0, VectorOffset MatchRoleOption_typeOffset = default(VectorOffset), VectorOffset MatchRoleOptionOffset = default(VectorOffset), TTeleCtrlTriggerConfig TriggerCfg_type = TTeleCtrlTriggerConfig.NONE, int TriggerCfgOffset = 0, byte NullMask = 0)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(13);
		AddTriggerCfg(builder, TriggerCfgOffset);
		AddMatchRoleOption(builder, MatchRoleOptionOffset);
		AddMatchRoleOptionType(builder, MatchRoleOption_typeOffset);
		AddPlayerStateRestritionId(builder, PlayerStateRestritionId);
		AddThrowCfg(builder, ThrowCfgOffset);
		AddHoldCfg(builder, HoldCfgOffset);
		AddDestroyCfg(builder, DestroyCfgOffset);
		AddBulletCfg(builder, BulletCfgOffset);
		AddSearchTargetCfg(builder, SearchTargetCfgOffset);
		AddBaseCfg(builder, BaseCfgOffset);
		AddNullMask(builder, NullMask);
		AddTriggerCfgType(builder, TriggerCfg_type);
		AddDisabled(builder, Disabled);
		return EndITeleControl2(builder);
	}

	public static void StartITeleControl2(FlatBufferBuilder builder)
	{
		builder.StartTable(13);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddBaseCfg(FlatBufferBuilder builder, Offset<ITeleControlBaseCfg> baseCfgOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, baseCfgOffset.Value, 0);
	}

	public static void AddSearchTargetCfg(FlatBufferBuilder builder, Offset<ISearchTargetCfg> searchTargetCfgOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, searchTargetCfgOffset.Value, 0);
	}

	public static void AddBulletCfg(FlatBufferBuilder builder, Offset<IBulletCfg> bulletCfgOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, bulletCfgOffset.Value, 0);
	}

	public static void AddDestroyCfg(FlatBufferBuilder builder, Offset<IDestroyCfg> destroyCfgOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, destroyCfgOffset.Value, 0);
	}

	public static void AddHoldCfg(FlatBufferBuilder builder, Offset<IHoldCfg> holdCfgOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, holdCfgOffset.Value, 0);
	}

	public static void AddThrowCfg(FlatBufferBuilder builder, Offset<IThrowCfg> throwCfgOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, throwCfgOffset.Value, 0);
	}

	public static void AddPlayerStateRestritionId(FlatBufferBuilder builder, int playerStateRestritionId)
	{
		builder.AddInt(7, playerStateRestritionId, 0);
	}

	public static void AddMatchRoleOptionType(FlatBufferBuilder builder, VectorOffset matchRoleOptionTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, matchRoleOptionTypeOffset.Value, 0);
	}

	public static VectorOffset CreateMatchRoleOptionTypeVector(FlatBufferBuilder builder, TMatchRoleOption[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionTypeVectorBlock(FlatBufferBuilder builder, TMatchRoleOption[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TMatchRoleOption>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TMatchRoleOption> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TMatchRoleOption>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TMatchRoleOption>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMatchRoleOptionTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddMatchRoleOption(FlatBufferBuilder builder, VectorOffset matchRoleOptionOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, matchRoleOptionOffset.Value, 0);
	}

	public static VectorOffset CreateMatchRoleOptionVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMatchRoleOptionVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddTriggerCfgType(FlatBufferBuilder builder, TTeleCtrlTriggerConfig triggerCfgType)
	{
		builder.AddByte(10, (byte)triggerCfgType, (byte)0);
	}

	public static void AddTriggerCfg(FlatBufferBuilder builder, int triggerCfgOffset)
	{
		builder.AddOffset(11, triggerCfgOffset, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(12, nullMask, (byte)0);
	}

	public static Offset<ITeleControl2> EndITeleControl2(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITeleControl2>(builder.EndTable());
	}

	public ITeleControl2T UnPack()
	{
		ITeleControl2T teleControl2T = new ITeleControl2T();
		UnPackTo(teleControl2T);
		return teleControl2T;
	}

	public void UnPackTo(ITeleControl2T _o)
	{
		_o.Disabled = Disabled;
		_o.BaseCfg = (BaseCfg.HasValue ? BaseCfg.Value.UnPack() : null);
		_o.SearchTargetCfg = (SearchTargetCfg.HasValue ? SearchTargetCfg.Value.UnPack() : null);
		_o.BulletCfg = (BulletCfg.HasValue ? BulletCfg.Value.UnPack() : null);
		_o.DestroyCfg = (DestroyCfg.HasValue ? DestroyCfg.Value.UnPack() : null);
		_o.HoldCfg = (HoldCfg.HasValue ? HoldCfg.Value.UnPack() : null);
		_o.ThrowCfg = (ThrowCfg.HasValue ? ThrowCfg.Value.UnPack() : null);
		_o.PlayerStateRestritionId = PlayerStateRestritionId;
		_o.MatchRoleOption = new List<TMatchRoleOptionUnion>();
		for (int i = 0; i < MatchRoleOptionLength; i++)
		{
			TMatchRoleOptionUnion tMatchRoleOptionUnion = new TMatchRoleOptionUnion();
			tMatchRoleOptionUnion.Type = MatchRoleOptionType(i);
			switch (MatchRoleOptionType(i))
			{
			case TMatchRoleOption.IMatchAssistCharacterRole:
				tMatchRoleOptionUnion.Value = (this.MatchRoleOption<IMatchAssistCharacterRole>(i).HasValue ? this.MatchRoleOption<IMatchAssistCharacterRole>(i).Value.UnPack() : null);
				break;
			case TMatchRoleOption.IMatchPhantomRole:
				tMatchRoleOptionUnion.Value = (this.MatchRoleOption<IMatchPhantomRole>(i).HasValue ? this.MatchRoleOption<IMatchPhantomRole>(i).Value.UnPack() : null);
				break;
			case TMatchRoleOption.IMatchPlayerRole:
				tMatchRoleOptionUnion.Value = (this.MatchRoleOption<IMatchPlayerRole>(i).HasValue ? this.MatchRoleOption<IMatchPlayerRole>(i).Value.UnPack() : null);
				break;
			}
			_o.MatchRoleOption.Add(tMatchRoleOptionUnion);
		}
		_o.TriggerCfg = new TTeleCtrlTriggerConfigUnion();
		_o.TriggerCfg.Type = TriggerCfgType;
		switch (TriggerCfgType)
		{
		case TTeleCtrlTriggerConfig.IMechascoutExplosiveBarrelTriggerConfig:
			_o.TriggerCfg.Value = (this.TriggerCfg<IMechascoutExplosiveBarrelTriggerConfig>().HasValue ? this.TriggerCfg<IMechascoutExplosiveBarrelTriggerConfig>().Value.UnPack() : null);
			break;
		case TTeleCtrlTriggerConfig.IMechascoutJavelinTriggerConfig:
			_o.TriggerCfg.Value = (this.TriggerCfg<IMechascoutJavelinTriggerConfig>().HasValue ? this.TriggerCfg<IMechascoutJavelinTriggerConfig>().Value.UnPack() : null);
			break;
		}
		_o.NullMask = NullMask;
	}

	public static Offset<ITeleControl2> Pack(FlatBufferBuilder builder, ITeleControl2T _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ITeleControlBaseCfg> baseCfgOffset = ((_o.BaseCfg == null) ? default(Offset<ITeleControlBaseCfg>) : ITeleControlBaseCfg.Pack(builder, _o.BaseCfg));
		Offset<ISearchTargetCfg> searchTargetCfgOffset = ((_o.SearchTargetCfg == null) ? default(Offset<ISearchTargetCfg>) : ISearchTargetCfg.Pack(builder, _o.SearchTargetCfg));
		Offset<IBulletCfg> bulletCfgOffset = ((_o.BulletCfg == null) ? default(Offset<IBulletCfg>) : IBulletCfg.Pack(builder, _o.BulletCfg));
		Offset<IDestroyCfg> destroyCfgOffset = ((_o.DestroyCfg == null) ? default(Offset<IDestroyCfg>) : IDestroyCfg.Pack(builder, _o.DestroyCfg));
		Offset<IHoldCfg> holdCfgOffset = ((_o.HoldCfg == null) ? default(Offset<IHoldCfg>) : IHoldCfg.Pack(builder, _o.HoldCfg));
		Offset<IThrowCfg> throwCfgOffset = ((_o.ThrowCfg == null) ? default(Offset<IThrowCfg>) : IThrowCfg.Pack(builder, _o.ThrowCfg));
		VectorOffset matchRoleOption_typeOffset = default;
		if (_o.MatchRoleOption != null)
		{
			TMatchRoleOption[] array = new TMatchRoleOption[_o.MatchRoleOption.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.MatchRoleOption[i].Type;
			}
			matchRoleOption_typeOffset = CreateMatchRoleOptionTypeVector(builder, array);
		}
		VectorOffset matchRoleOptionOffset = default;
		if (_o.MatchRoleOption != null)
		{
			int[] array2 = new int[_o.MatchRoleOption.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TMatchRoleOptionUnion.Pack(builder, _o.MatchRoleOption[j]);
			}
			matchRoleOptionOffset = CreateMatchRoleOptionVector(builder, array2);
		}
		TTeleCtrlTriggerConfig triggerCfg_type = ((_o.TriggerCfg != null) ? _o.TriggerCfg.Type : TTeleCtrlTriggerConfig.NONE);
		int triggerCfgOffset = ((_o.TriggerCfg != null) ? TTeleCtrlTriggerConfigUnion.Pack(builder, _o.TriggerCfg) : 0);
		return CreateITeleControl2(builder, _o.Disabled, baseCfgOffset, searchTargetCfgOffset, bulletCfgOffset, destroyCfgOffset, holdCfgOffset, throwCfgOffset, _o.PlayerStateRestritionId, matchRoleOption_typeOffset, matchRoleOptionOffset, triggerCfg_type, triggerCfgOffset, _o.NullMask);
	}
}
