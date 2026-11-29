using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITrackEntityGroup : IFlatbufferObject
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

	public int EntitiesLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public TTrackRuleType TrackRuleTypeType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return TTrackRuleType.NONE;
			}
			return (TTrackRuleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITrackEntityGroup GetRootAsITrackEntityGroup(ByteBuffer _bb)
	{
		return GetRootAsITrackEntityGroup(_bb, default);
	}

	public static ITrackEntityGroup GetRootAsITrackEntityGroup(ByteBuffer _bb, ITrackEntityGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrackEntityGroup __assign(int _i, ByteBuffer _bb)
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

	public int Entities(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEntitiesBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetEntitiesArray()
	{
		return __p.__vector_as_array<int>(10);
	}

	public TTable? TrackRuleType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ITrackRuleFindFirstNotMatchState TrackRuleTypeAsITrackRuleFindFirstNotMatchState()
	{
		return this.TrackRuleType<ITrackRuleFindFirstNotMatchState>().Value;
	}

	public ITrackRuleFindLastMatchState TrackRuleTypeAsITrackRuleFindLastMatchState()
	{
		return this.TrackRuleType<ITrackRuleFindLastMatchState>().Value;
	}

	public static Offset<ITrackEntityGroup> CreateITrackEntityGroup(FlatBufferBuilder builder, ETrackType Type = ETrackType.Locations, TGravityDirection GravityDirection_type = TGravityDirection.NONE, int GravityDirectionOffset = 0, VectorOffset EntitiesOffset = default(VectorOffset), TTrackRuleType TrackRuleType_type = TTrackRuleType.NONE, int TrackRuleTypeOffset = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddTrackRuleType(builder, TrackRuleTypeOffset);
		AddEntities(builder, EntitiesOffset);
		AddGravityDirection(builder, GravityDirectionOffset);
		AddTrackRuleTypeType(builder, TrackRuleType_type);
		AddGravityDirectionType(builder, GravityDirection_type);
		AddType(builder, Type);
		return EndITrackEntityGroup(builder);
	}

	public static void StartITrackEntityGroup(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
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

	public static void AddEntities(FlatBufferBuilder builder, VectorOffset entitiesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, entitiesOffset.Value, 0);
	}

	public static VectorOffset CreateEntitiesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEntitiesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddTrackRuleTypeType(FlatBufferBuilder builder, TTrackRuleType trackRuleTypeType)
	{
		builder.AddByte(4, (byte)trackRuleTypeType, (byte)0);
	}

	public static void AddTrackRuleType(FlatBufferBuilder builder, int trackRuleTypeOffset)
	{
		builder.AddOffset(5, trackRuleTypeOffset, 0);
	}

	public static Offset<ITrackEntityGroup> EndITrackEntityGroup(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITrackEntityGroup>(builder.EndTable());
	}

	public ITrackEntityGroupT UnPack()
	{
		ITrackEntityGroupT trackEntityGroupT = new ITrackEntityGroupT();
		UnPackTo(trackEntityGroupT);
		return trackEntityGroupT;
	}

	public void UnPackTo(ITrackEntityGroupT _o)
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
		_o.Entities = new List<int>();
		for (int i = 0; i < EntitiesLength; i++)
		{
			_o.Entities.Add(Entities(i));
		}
		_o.TrackRuleType = new TTrackRuleTypeUnion();
		_o.TrackRuleType.Type = TrackRuleTypeType;
		switch (TrackRuleTypeType)
		{
		case TTrackRuleType.ITrackRuleFindFirstNotMatchState:
			_o.TrackRuleType.Value = (this.TrackRuleType<ITrackRuleFindFirstNotMatchState>().HasValue ? this.TrackRuleType<ITrackRuleFindFirstNotMatchState>().Value.UnPack() : null);
			break;
		case TTrackRuleType.ITrackRuleFindLastMatchState:
			_o.TrackRuleType.Value = (this.TrackRuleType<ITrackRuleFindLastMatchState>().HasValue ? this.TrackRuleType<ITrackRuleFindLastMatchState>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ITrackEntityGroup> Pack(FlatBufferBuilder builder, ITrackEntityGroupT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TGravityDirection gravityDirection_type = ((_o.GravityDirection != null) ? _o.GravityDirection.Type : TGravityDirection.NONE);
		int gravityDirectionOffset = ((_o.GravityDirection != null) ? TGravityDirectionUnion.Pack(builder, _o.GravityDirection) : 0);
		VectorOffset entitiesOffset = default;
		if (_o.Entities != null)
		{
			int[] data = _o.Entities.ToArray();
			entitiesOffset = CreateEntitiesVector(builder, data);
		}
		TTrackRuleType trackRuleType_type = ((_o.TrackRuleType != null) ? _o.TrackRuleType.Type : TTrackRuleType.NONE);
		int trackRuleTypeOffset = ((_o.TrackRuleType != null) ? TTrackRuleTypeUnion.Pack(builder, _o.TrackRuleType) : 0);
		return CreateITrackEntityGroup(builder, _o.Type, gravityDirection_type, gravityDirectionOffset, entitiesOffset, trackRuleType_type, trackRuleTypeOffset);
	}
}
