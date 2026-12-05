using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICategoryMatchingSucceed : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsSilent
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

	public bool IsDestroy
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool SyncAdsorbatePerformance
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string ChangeSelfState
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IEntityState? ChangeItemState
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IEntityState).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int DelayDischarge
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IEntityState? ChangeItemStateAfterDischarged
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(IEntityState).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string ChangeSelfStateAfterDischarged
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IItemChangeAdsorbateState? ChangeAdsorbateState
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return default(IItemChangeAdsorbateState).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string DischargeSequence
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(24);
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

	public static ICategoryMatchingSucceed GetRootAsICategoryMatchingSucceed(ByteBuffer _bb)
	{
		return GetRootAsICategoryMatchingSucceed(_bb, default);
	}

	public static ICategoryMatchingSucceed GetRootAsICategoryMatchingSucceed(ByteBuffer _bb, ICategoryMatchingSucceed obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICategoryMatchingSucceed __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetChangeSelfStateBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetChangeSelfStateArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public Span<byte> GetChangeSelfStateAfterDischargedBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetChangeSelfStateAfterDischargedArray()
	{
		return __p.__vector_as_array<byte>(18);
	}

	public Span<byte> GetDischargeSequenceBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetDischargeSequenceArray()
	{
		return __p.__vector_as_array<byte>(22);
	}

	public static Offset<ICategoryMatchingSucceed> CreateICategoryMatchingSucceed(FlatBufferBuilder builder, bool IsSilent = false, bool IsDestroy = false, bool SyncAdsorbatePerformance = false, StringOffset ChangeSelfStateOffset = default(StringOffset), Offset<IEntityState> ChangeItemStateOffset = default(Offset<IEntityState>), int DelayDischarge = 0, Offset<IEntityState> ChangeItemStateAfterDischargedOffset = default(Offset<IEntityState>), StringOffset ChangeSelfStateAfterDischargedOffset = default(StringOffset), Offset<IItemChangeAdsorbateState> ChangeAdsorbateStateOffset = default(Offset<IItemChangeAdsorbateState>), StringOffset DischargeSequenceOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(11);
		AddDischargeSequence(builder, DischargeSequenceOffset);
		AddChangeAdsorbateState(builder, ChangeAdsorbateStateOffset);
		AddChangeSelfStateAfterDischarged(builder, ChangeSelfStateAfterDischargedOffset);
		AddChangeItemStateAfterDischarged(builder, ChangeItemStateAfterDischargedOffset);
		AddDelayDischarge(builder, DelayDischarge);
		AddChangeItemState(builder, ChangeItemStateOffset);
		AddChangeSelfState(builder, ChangeSelfStateOffset);
		AddNullMask(builder, NullMask);
		AddSyncAdsorbatePerformance(builder, SyncAdsorbatePerformance);
		AddIsDestroy(builder, IsDestroy);
		AddIsSilent(builder, IsSilent);
		return EndICategoryMatchingSucceed(builder);
	}

	public static void StartICategoryMatchingSucceed(FlatBufferBuilder builder)
	{
		builder.StartTable(11);
	}

	public static void AddIsSilent(FlatBufferBuilder builder, bool isSilent)
	{
		builder.AddBool(0, isSilent, false);
	}

	public static void AddIsDestroy(FlatBufferBuilder builder, bool isDestroy)
	{
		builder.AddBool(1, isDestroy, false);
	}

	public static void AddSyncAdsorbatePerformance(FlatBufferBuilder builder, bool syncAdsorbatePerformance)
	{
		builder.AddBool(2, syncAdsorbatePerformance, false);
	}

	public static void AddChangeSelfState(FlatBufferBuilder builder, StringOffset changeSelfStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, changeSelfStateOffset.Value, 0);
	}

	public static void AddChangeItemState(FlatBufferBuilder builder, Offset<IEntityState> changeItemStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, changeItemStateOffset.Value, 0);
	}

	public static void AddDelayDischarge(FlatBufferBuilder builder, int delayDischarge)
	{
		builder.AddInt(5, delayDischarge, 0);
	}

	public static void AddChangeItemStateAfterDischarged(FlatBufferBuilder builder, Offset<IEntityState> changeItemStateAfterDischargedOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, changeItemStateAfterDischargedOffset.Value, 0);
	}

	public static void AddChangeSelfStateAfterDischarged(FlatBufferBuilder builder, StringOffset changeSelfStateAfterDischargedOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, changeSelfStateAfterDischargedOffset.Value, 0);
	}

	public static void AddChangeAdsorbateState(FlatBufferBuilder builder, Offset<IItemChangeAdsorbateState> changeAdsorbateStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, changeAdsorbateStateOffset.Value, 0);
	}

	public static void AddDischargeSequence(FlatBufferBuilder builder, StringOffset dischargeSequenceOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, dischargeSequenceOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(10, nullMask, (byte)0);
	}

	public static Offset<ICategoryMatchingSucceed> EndICategoryMatchingSucceed(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICategoryMatchingSucceed>(builder.EndTable());
	}

	public ICategoryMatchingSucceedT UnPack()
	{
		ICategoryMatchingSucceedT categoryMatchingSucceedT = new ICategoryMatchingSucceedT();
		UnPackTo(categoryMatchingSucceedT);
		return categoryMatchingSucceedT;
	}

	public void UnPackTo(ICategoryMatchingSucceedT _o)
	{
		_o.IsSilent = IsSilent;
		_o.IsDestroy = IsDestroy;
		_o.SyncAdsorbatePerformance = SyncAdsorbatePerformance;
		_o.ChangeSelfState = ChangeSelfState;
		_o.ChangeItemState = (ChangeItemState.HasValue ? ChangeItemState.Value.UnPack() : null);
		_o.DelayDischarge = DelayDischarge;
		_o.ChangeItemStateAfterDischarged = (ChangeItemStateAfterDischarged.HasValue ? ChangeItemStateAfterDischarged.Value.UnPack() : null);
		_o.ChangeSelfStateAfterDischarged = ChangeSelfStateAfterDischarged;
		_o.ChangeAdsorbateState = (ChangeAdsorbateState.HasValue ? ChangeAdsorbateState.Value.UnPack() : null);
		_o.DischargeSequence = DischargeSequence;
		_o.NullMask = NullMask;
	}

	public static Offset<ICategoryMatchingSucceed> Pack(FlatBufferBuilder builder, ICategoryMatchingSucceedT _o)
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
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset changeSelfStateOffset = ((_o.ChangeSelfState == null) ? default(StringOffset) : builder.CreateString(_o.ChangeSelfState));
		Offset<IEntityState> changeItemStateOffset = ((_o.ChangeItemState == null) ? default(Offset<IEntityState>) : IEntityState.Pack(builder, _o.ChangeItemState));
		Offset<IEntityState> changeItemStateAfterDischargedOffset = ((_o.ChangeItemStateAfterDischarged == null) ? default(Offset<IEntityState>) : IEntityState.Pack(builder, _o.ChangeItemStateAfterDischarged));
		StringOffset changeSelfStateAfterDischargedOffset = ((_o.ChangeSelfStateAfterDischarged == null) ? default(StringOffset) : builder.CreateString(_o.ChangeSelfStateAfterDischarged));
		Offset<IItemChangeAdsorbateState> changeAdsorbateStateOffset = ((_o.ChangeAdsorbateState == null) ? default(Offset<IItemChangeAdsorbateState>) : IItemChangeAdsorbateState.Pack(builder, _o.ChangeAdsorbateState));
		StringOffset dischargeSequenceOffset = ((_o.DischargeSequence == null) ? default(StringOffset) : builder.CreateString(_o.DischargeSequence));
		return CreateICategoryMatchingSucceed(builder, _o.IsSilent, _o.IsDestroy, _o.SyncAdsorbatePerformance, changeSelfStateOffset, changeItemStateOffset, _o.DelayDischarge, changeItemStateAfterDischargedOffset, changeSelfStateAfterDischargedOffset, changeAdsorbateStateOffset, dischargeSequenceOffset, _o.NullMask);
	}
}
