using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Common;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITrackLevelPlay : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETrackType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETrackType.Locations;
			}
			return (ETrackType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TGravityDirection GravityDirectionType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TGravityDirection.NONE;
			}
			return (TGravityDirection)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int LevelPlayId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IVectorInfo? OutOfRangeTrackPos
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int ConditionTrackPosListLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public ELevelPlayTrackSwitchRule TrackSwitchRule
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return ELevelPlayTrackSwitchRule.SwitchByLevelPlayTrack;
			}
			return (ELevelPlayTrackSwitchRule)__p.bb.Get(num + __p.bb_pos);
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

	public static ITrackLevelPlay GetRootAsITrackLevelPlay(ByteBuffer _bb)
	{
		return GetRootAsITrackLevelPlay(_bb, default);
	}

	public static ITrackLevelPlay GetRootAsITrackLevelPlay(ByteBuffer _bb, ITrackLevelPlay obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrackLevelPlay __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? GravityDirection<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IGravityDirectionByEntityGravity GravityDirectionAsIGravityDirectionByEntityGravity()
	{
		return this.GravityDirection<IGravityDirectionByEntityGravity>().Value;
	}

	public IGravityDirectionSelfRotation GravityDirectionAsIGravityDirectionSelfRotation()
	{
		return this.GravityDirection<IGravityDirectionSelfRotation>().Value;
	}

	public IGravityDirectionVectorInfo GravityDirectionAsIGravityDirectionVectorInfo()
	{
		return this.GravityDirection<IGravityDirectionVectorInfo>().Value;
	}

	public IGravityDirectionWorldAxis GravityDirectionAsIGravityDirectionWorldAxis()
	{
		return this.GravityDirection<IGravityDirectionWorldAxis>().Value;
	}

	public IConditionTrackPos? ConditionTrackPosList(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(IConditionTrackPos).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ITrackLevelPlay> CreateITrackLevelPlay(FlatBufferBuilder builder, ETrackType Type = ETrackType.Locations, TGravityDirection GravityDirection_type = TGravityDirection.NONE, int GravityDirectionOffset = 0, int LevelPlayId = 0, Offset<IVectorInfo> OutOfRangeTrackPosOffset = default(Offset<IVectorInfo>), VectorOffset ConditionTrackPosListOffset = default(VectorOffset), ELevelPlayTrackSwitchRule TrackSwitchRule = ELevelPlayTrackSwitchRule.SwitchByLevelPlayTrack, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddConditionTrackPosList(builder, ConditionTrackPosListOffset);
		AddOutOfRangeTrackPos(builder, OutOfRangeTrackPosOffset);
		AddLevelPlayId(builder, LevelPlayId);
		AddGravityDirection(builder, GravityDirectionOffset);
		AddNullMask(builder, NullMask);
		AddTrackSwitchRule(builder, TrackSwitchRule);
		AddGravityDirectionType(builder, GravityDirection_type);
		AddType(builder, Type);
		return EndITrackLevelPlay(builder);
	}

	public static void StartITrackLevelPlay(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddType(FlatBufferBuilder builder, ETrackType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddGravityDirectionType(FlatBufferBuilder builder, TGravityDirection gravityDirectionType)
	{
		builder.AddByte(1, (byte)gravityDirectionType, (byte)0);
	}

	public static void AddGravityDirection(FlatBufferBuilder builder, int gravityDirectionOffset)
	{
		builder.AddOffset(2, gravityDirectionOffset, 0);
	}

	public static void AddLevelPlayId(FlatBufferBuilder builder, int levelPlayId)
	{
		builder.AddInt(3, levelPlayId, 0);
	}

	public static void AddOutOfRangeTrackPos(FlatBufferBuilder builder, Offset<IVectorInfo> outOfRangeTrackPosOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, outOfRangeTrackPosOffset.Value, 0);
	}

	public static void AddConditionTrackPosList(FlatBufferBuilder builder, VectorOffset conditionTrackPosListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, conditionTrackPosListOffset.Value, 0);
	}

	public static VectorOffset CreateConditionTrackPosListVector(FlatBufferBuilder builder, Offset<IConditionTrackPos>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionTrackPosListVectorBlock(FlatBufferBuilder builder, Offset<IConditionTrackPos>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IConditionTrackPos>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionTrackPosListVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IConditionTrackPos>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IConditionTrackPos>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionTrackPosListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IConditionTrackPos>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartConditionTrackPosListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddTrackSwitchRule(FlatBufferBuilder builder, ELevelPlayTrackSwitchRule trackSwitchRule)
	{
		builder.AddByte(6, (byte)trackSwitchRule, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<ITrackLevelPlay> EndITrackLevelPlay(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITrackLevelPlay>(builder.EndTable());
	}

	public ITrackLevelPlayT UnPack()
	{
		ITrackLevelPlayT trackLevelPlayT = new ITrackLevelPlayT();
		UnPackTo(trackLevelPlayT);
		return trackLevelPlayT;
	}

	public void UnPackTo(ITrackLevelPlayT _o)
	{
		_o.Type = Type;
		_o.GravityDirection = new TGravityDirectionUnion();
		_o.GravityDirection.Type = GravityDirectionType;
		switch (GravityDirectionType)
		{
		case TGravityDirection.IGravityDirectionByEntityGravity:
			_o.GravityDirection.Value = (this.GravityDirection<IGravityDirectionByEntityGravity>().HasValue ? this.GravityDirection<IGravityDirectionByEntityGravity>().Value.UnPack() : null);
			break;
		case TGravityDirection.IGravityDirectionSelfRotation:
			_o.GravityDirection.Value = (this.GravityDirection<IGravityDirectionSelfRotation>().HasValue ? this.GravityDirection<IGravityDirectionSelfRotation>().Value.UnPack() : null);
			break;
		case TGravityDirection.IGravityDirectionVectorInfo:
			_o.GravityDirection.Value = (this.GravityDirection<IGravityDirectionVectorInfo>().HasValue ? this.GravityDirection<IGravityDirectionVectorInfo>().Value.UnPack() : null);
			break;
		case TGravityDirection.IGravityDirectionWorldAxis:
			_o.GravityDirection.Value = (this.GravityDirection<IGravityDirectionWorldAxis>().HasValue ? this.GravityDirection<IGravityDirectionWorldAxis>().Value.UnPack() : null);
			break;
		}
		_o.LevelPlayId = LevelPlayId;
		_o.OutOfRangeTrackPos = (OutOfRangeTrackPos.HasValue ? OutOfRangeTrackPos.Value.UnPack() : null);
		_o.ConditionTrackPosList = new List<IConditionTrackPosT>();
		for (int i = 0; i < ConditionTrackPosListLength; i++)
		{
			_o.ConditionTrackPosList.Add(ConditionTrackPosList(i).HasValue ? ConditionTrackPosList(i).Value.UnPack() : null);
		}
		_o.TrackSwitchRule = TrackSwitchRule;
		_o.NullMask = NullMask;
	}

	public static Offset<ITrackLevelPlay> Pack(FlatBufferBuilder builder, ITrackLevelPlayT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TGravityDirection gravityDirection_type = ((_o.GravityDirection != null) ? _o.GravityDirection.Type : TGravityDirection.NONE);
		int gravityDirectionOffset = ((_o.GravityDirection != null) ? TGravityDirectionUnion.Pack(builder, _o.GravityDirection) : 0);
		Offset<IVectorInfo> outOfRangeTrackPosOffset = ((_o.OutOfRangeTrackPos == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.OutOfRangeTrackPos));
		VectorOffset conditionTrackPosListOffset = default;
		if (_o.ConditionTrackPosList != null)
		{
			Offset<IConditionTrackPos>[] array = new Offset<IConditionTrackPos>[_o.ConditionTrackPosList.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IConditionTrackPos.Pack(builder, _o.ConditionTrackPosList[i]);
			}
			conditionTrackPosListOffset = CreateConditionTrackPosListVector(builder, array);
		}
		return CreateITrackLevelPlay(builder, _o.Type, gravityDirection_type, gravityDirectionOffset, _o.LevelPlayId, outOfRangeTrackPosOffset, conditionTrackPosListOffset, _o.TrackSwitchRule, _o.NullMask);
	}
}
