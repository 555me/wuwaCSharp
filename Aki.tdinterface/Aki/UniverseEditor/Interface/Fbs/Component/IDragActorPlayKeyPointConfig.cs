using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDragActorPlayKeyPointConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IVectorInfo? Position
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float Radius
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

	public bool IsSnapping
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

	public float SnapTime
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public string EnterSendSelfEvent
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

	public string ExitSendSelfEvent
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string ReleaseSendSelfEvent
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int ReleaseClientActionsLength
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public IConditionGroup? Condition
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(22);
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

	public static IDragActorPlayKeyPointConfig GetRootAsIDragActorPlayKeyPointConfig(ByteBuffer _bb)
	{
		return GetRootAsIDragActorPlayKeyPointConfig(_bb, default);
	}

	public static IDragActorPlayKeyPointConfig GetRootAsIDragActorPlayKeyPointConfig(ByteBuffer _bb, IDragActorPlayKeyPointConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDragActorPlayKeyPointConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetEnterSendSelfEventBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetEnterSendSelfEventArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public Span<byte> GetExitSendSelfEventBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetExitSendSelfEventArray()
	{
		return __p.__vector_as_array<byte>(14);
	}

	public Span<byte> GetReleaseSendSelfEventBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetReleaseSendSelfEventArray()
	{
		return __p.__vector_as_array<byte>(16);
	}

	public IActionInfo? ReleaseClientActions(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IDragActorPlayKeyPointConfig> CreateIDragActorPlayKeyPointConfig(FlatBufferBuilder builder, Offset<IVectorInfo> PositionOffset = default(Offset<IVectorInfo>), float Radius = 0f, bool IsSnapping = false, float SnapTime = 0f, StringOffset EnterSendSelfEventOffset = default(StringOffset), StringOffset ExitSendSelfEventOffset = default(StringOffset), StringOffset ReleaseSendSelfEventOffset = default(StringOffset), VectorOffset ReleaseClientActionsOffset = default(VectorOffset), Offset<IConditionGroup> ConditionOffset = default(Offset<IConditionGroup>), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(10);
		AddCondition(builder, ConditionOffset);
		AddReleaseClientActions(builder, ReleaseClientActionsOffset);
		AddReleaseSendSelfEvent(builder, ReleaseSendSelfEventOffset);
		AddExitSendSelfEvent(builder, ExitSendSelfEventOffset);
		AddEnterSendSelfEvent(builder, EnterSendSelfEventOffset);
		AddSnapTime(builder, SnapTime);
		AddRadius(builder, Radius);
		AddPosition(builder, PositionOffset);
		AddNullMask(builder, NullMask);
		AddIsSnapping(builder, IsSnapping);
		return EndIDragActorPlayKeyPointConfig(builder);
	}

	public static void StartIDragActorPlayKeyPointConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(10);
	}

	public static void AddPosition(FlatBufferBuilder builder, Offset<IVectorInfo> positionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, positionOffset.Value, 0);
	}

	public static void AddRadius(FlatBufferBuilder builder, float radius)
	{
		builder.AddFloat(1, radius, 0.0);
	}

	public static void AddIsSnapping(FlatBufferBuilder builder, bool isSnapping)
	{
		builder.AddBool(2, isSnapping, false);
	}

	public static void AddSnapTime(FlatBufferBuilder builder, float snapTime)
	{
		builder.AddFloat(3, snapTime, 0.0);
	}

	public static void AddEnterSendSelfEvent(FlatBufferBuilder builder, StringOffset enterSendSelfEventOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, enterSendSelfEventOffset.Value, 0);
	}

	public static void AddExitSendSelfEvent(FlatBufferBuilder builder, StringOffset exitSendSelfEventOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, exitSendSelfEventOffset.Value, 0);
	}

	public static void AddReleaseSendSelfEvent(FlatBufferBuilder builder, StringOffset releaseSendSelfEventOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, releaseSendSelfEventOffset.Value, 0);
	}

	public static void AddReleaseClientActions(FlatBufferBuilder builder, VectorOffset releaseClientActionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, releaseClientActionsOffset.Value, 0);
	}

	public static VectorOffset CreateReleaseClientActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateReleaseClientActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateReleaseClientActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateReleaseClientActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartReleaseClientActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddCondition(FlatBufferBuilder builder, Offset<IConditionGroup> conditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, conditionOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(9, nullMask, (byte)0);
	}

	public static Offset<IDragActorPlayKeyPointConfig> EndIDragActorPlayKeyPointConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDragActorPlayKeyPointConfig>(builder.EndTable());
	}

	public IDragActorPlayKeyPointConfigT UnPack()
	{
		IDragActorPlayKeyPointConfigT dragActorPlayKeyPointConfigT = new IDragActorPlayKeyPointConfigT();
		UnPackTo(dragActorPlayKeyPointConfigT);
		return dragActorPlayKeyPointConfigT;
	}

	public void UnPackTo(IDragActorPlayKeyPointConfigT _o)
	{
		_o.Position = (Position.HasValue ? Position.Value.UnPack() : null);
		_o.Radius = Radius;
		_o.IsSnapping = IsSnapping;
		_o.SnapTime = SnapTime;
		_o.EnterSendSelfEvent = EnterSendSelfEvent;
		_o.ExitSendSelfEvent = ExitSendSelfEvent;
		_o.ReleaseSendSelfEvent = ReleaseSendSelfEvent;
		_o.ReleaseClientActions = new List<IActionInfoT>();
		for (int i = 0; i < ReleaseClientActionsLength; i++)
		{
			_o.ReleaseClientActions.Add(ReleaseClientActions(i).HasValue ? ReleaseClientActions(i).Value.UnPack() : null);
		}
		_o.Condition = (Condition.HasValue ? Condition.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IDragActorPlayKeyPointConfig> Pack(FlatBufferBuilder builder, IDragActorPlayKeyPointConfigT _o)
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
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> positionOffset = ((_o.Position == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Position));
		StringOffset enterSendSelfEventOffset = ((_o.EnterSendSelfEvent == null) ? default(StringOffset) : builder.CreateString(_o.EnterSendSelfEvent));
		StringOffset exitSendSelfEventOffset = ((_o.ExitSendSelfEvent == null) ? default(StringOffset) : builder.CreateString(_o.ExitSendSelfEvent));
		StringOffset releaseSendSelfEventOffset = ((_o.ReleaseSendSelfEvent == null) ? default(StringOffset) : builder.CreateString(_o.ReleaseSendSelfEvent));
		VectorOffset releaseClientActionsOffset = default;
		if (_o.ReleaseClientActions != null)
		{
			Offset<IActionInfo>[] array = new Offset<IActionInfo>[_o.ReleaseClientActions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IActionInfo.Pack(builder, _o.ReleaseClientActions[i]);
			}
			releaseClientActionsOffset = CreateReleaseClientActionsVector(builder, array);
		}
		Offset<IConditionGroup> conditionOffset = ((_o.Condition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.Condition));
		return CreateIDragActorPlayKeyPointConfig(builder, positionOffset, _o.Radius, _o.IsSnapping, _o.SnapTime, enterSendSelfEventOffset, exitSendSelfEventOffset, releaseSendSelfEventOffset, releaseClientActionsOffset, conditionOffset, _o.NullMask);
	}
}
