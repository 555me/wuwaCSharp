using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IItemFoundation : IFlatbufferObject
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

	public IAdsortTransform? AdsorptionPoint
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IAdsortTransform).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IEntityMatch? AdsorptionMatch
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IEntityMatch).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IEntityMatch? ActiveMatch
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IEntityMatch).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool IsSilent
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsDestroy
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

	public IItemChangeAdsorbateState? ChangeAdsorbateState
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(IItemChangeAdsorbateState).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static IItemFoundation GetRootAsIItemFoundation(ByteBuffer _bb)
	{
		return GetRootAsIItemFoundation(_bb, default);
	}

	public static IItemFoundation GetRootAsIItemFoundation(ByteBuffer _bb, IItemFoundation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IItemFoundation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IItemFoundation> CreateIItemFoundation(FlatBufferBuilder builder, bool Disabled = false, Offset<IAdsortTransform> AdsorptionPointOffset = default(Offset<IAdsortTransform>), Offset<IEntityMatch> AdsorptionMatchOffset = default(Offset<IEntityMatch>), Offset<IEntityMatch> ActiveMatchOffset = default(Offset<IEntityMatch>), bool IsSilent = false, bool IsDestroy = false, Offset<IItemChangeAdsorbateState> ChangeAdsorbateStateOffset = default(Offset<IItemChangeAdsorbateState>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddChangeAdsorbateState(builder, ChangeAdsorbateStateOffset);
		AddActiveMatch(builder, ActiveMatchOffset);
		AddAdsorptionMatch(builder, AdsorptionMatchOffset);
		AddAdsorptionPoint(builder, AdsorptionPointOffset);
		AddNullMask(builder, NullMask);
		AddIsDestroy(builder, IsDestroy);
		AddIsSilent(builder, IsSilent);
		AddDisabled(builder, Disabled);
		return EndIItemFoundation(builder);
	}

	public static void StartIItemFoundation(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddAdsorptionPoint(FlatBufferBuilder builder, Offset<IAdsortTransform> adsorptionPointOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, adsorptionPointOffset.Value, 0);
	}

	public static void AddAdsorptionMatch(FlatBufferBuilder builder, Offset<IEntityMatch> adsorptionMatchOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, adsorptionMatchOffset.Value, 0);
	}

	public static void AddActiveMatch(FlatBufferBuilder builder, Offset<IEntityMatch> activeMatchOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, activeMatchOffset.Value, 0);
	}

	public static void AddIsSilent(FlatBufferBuilder builder, bool isSilent)
	{
		builder.AddBool(4, isSilent, false);
	}

	public static void AddIsDestroy(FlatBufferBuilder builder, bool isDestroy)
	{
		builder.AddBool(5, isDestroy, false);
	}

	public static void AddChangeAdsorbateState(FlatBufferBuilder builder, Offset<IItemChangeAdsorbateState> changeAdsorbateStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, changeAdsorbateStateOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<IItemFoundation> EndIItemFoundation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IItemFoundation>(builder.EndTable());
	}

	public IItemFoundationT UnPack()
	{
		IItemFoundationT itemFoundationT = new IItemFoundationT();
		UnPackTo(itemFoundationT);
		return itemFoundationT;
	}

	public void UnPackTo(IItemFoundationT _o)
	{
		_o.Disabled = Disabled;
		_o.AdsorptionPoint = (AdsorptionPoint.HasValue ? AdsorptionPoint.Value.UnPack() : null);
		_o.AdsorptionMatch = (AdsorptionMatch.HasValue ? AdsorptionMatch.Value.UnPack() : null);
		_o.ActiveMatch = (ActiveMatch.HasValue ? ActiveMatch.Value.UnPack() : null);
		_o.IsSilent = IsSilent;
		_o.IsDestroy = IsDestroy;
		_o.ChangeAdsorbateState = (ChangeAdsorbateState.HasValue ? ChangeAdsorbateState.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IItemFoundation> Pack(FlatBufferBuilder builder, IItemFoundationT _o)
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
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IAdsortTransform> adsorptionPointOffset = ((_o.AdsorptionPoint == null) ? default(Offset<IAdsortTransform>) : IAdsortTransform.Pack(builder, _o.AdsorptionPoint));
		Offset<IEntityMatch> adsorptionMatchOffset = ((_o.AdsorptionMatch == null) ? default(Offset<IEntityMatch>) : IEntityMatch.Pack(builder, _o.AdsorptionMatch));
		Offset<IEntityMatch> activeMatchOffset = ((_o.ActiveMatch == null) ? default(Offset<IEntityMatch>) : IEntityMatch.Pack(builder, _o.ActiveMatch));
		Offset<IItemChangeAdsorbateState> changeAdsorbateStateOffset = ((_o.ChangeAdsorbateState == null) ? default(Offset<IItemChangeAdsorbateState>) : IItemChangeAdsorbateState.Pack(builder, _o.ChangeAdsorbateState));
		return CreateIItemFoundation(builder, _o.Disabled, adsorptionPointOffset, adsorptionMatchOffset, activeMatchOffset, _o.IsSilent, _o.IsDestroy, changeAdsorbateStateOffset, _o.NullMask);
	}
}
