using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Actor;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPortalRenderConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TPortalViewDistanceConfig ViewDistanceType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TPortalViewDistanceConfig.NONE;
			}
			return (TPortalViewDistanceConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ForceRenderActorsLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int SetRenderFlagsLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IPortalRenderConfig GetRootAsIPortalRenderConfig(ByteBuffer _bb)
	{
		return GetRootAsIPortalRenderConfig(_bb, default);
	}

	public static IPortalRenderConfig GetRootAsIPortalRenderConfig(ByteBuffer _bb, IPortalRenderConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPortalRenderConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ViewDistance<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICustomViewDistance ViewDistanceAsICustomViewDistance()
	{
		return this.ViewDistance<ICustomViewDistance>().Value;
	}

	public IHighViewDistance ViewDistanceAsIHighViewDistance()
	{
		return this.ViewDistance<IHighViewDistance>().Value;
	}

	public ILowViewDistance ViewDistanceAsILowViewDistance()
	{
		return this.ViewDistance<ILowViewDistance>().Value;
	}

	public IMidViewDistance ViewDistanceAsIMidViewDistance()
	{
		return this.ViewDistance<IMidViewDistance>().Value;
	}

	public IActorRef? ForceRenderActors(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IActorRef).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IRenderFlag? SetRenderFlags(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IRenderFlag).__assign(__p.__vector(num) + j * 2, __p.bb);
	}

	public static Offset<IPortalRenderConfig> CreateIPortalRenderConfig(FlatBufferBuilder builder, TPortalViewDistanceConfig ViewDistance_type = TPortalViewDistanceConfig.NONE, int ViewDistanceOffset = 0, VectorOffset ForceRenderActorsOffset = default(VectorOffset), VectorOffset SetRenderFlagsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddSetRenderFlags(builder, SetRenderFlagsOffset);
		AddForceRenderActors(builder, ForceRenderActorsOffset);
		AddViewDistance(builder, ViewDistanceOffset);
		AddNullMask(builder, NullMask);
		AddViewDistanceType(builder, ViewDistance_type);
		return EndIPortalRenderConfig(builder);
	}

	public static void StartIPortalRenderConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddViewDistanceType(FlatBufferBuilder builder, TPortalViewDistanceConfig viewDistanceType)
	{
		builder.AddByte(0, (byte)viewDistanceType, (byte)0);
	}

	public static void AddViewDistance(FlatBufferBuilder builder, int viewDistanceOffset)
	{
		builder.AddOffset(1, viewDistanceOffset, 0);
	}

	public static void AddForceRenderActors(FlatBufferBuilder builder, VectorOffset forceRenderActorsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, forceRenderActorsOffset.Value, 0);
	}

	public static VectorOffset CreateForceRenderActorsVector(FlatBufferBuilder builder, Offset<IActorRef>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateForceRenderActorsVectorBlock(FlatBufferBuilder builder, Offset<IActorRef>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActorRef>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateForceRenderActorsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActorRef>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActorRef>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateForceRenderActorsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActorRef>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartForceRenderActorsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddSetRenderFlags(FlatBufferBuilder builder, VectorOffset setRenderFlagsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, setRenderFlagsOffset.Value, 0);
	}

	public static void StartSetRenderFlagsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(2, numElems, 1);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IPortalRenderConfig> EndIPortalRenderConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPortalRenderConfig>(builder.EndTable());
	}

	public IPortalRenderConfigT UnPack()
	{
		IPortalRenderConfigT portalRenderConfigT = new IPortalRenderConfigT();
		UnPackTo(portalRenderConfigT);
		return portalRenderConfigT;
	}

	public void UnPackTo(IPortalRenderConfigT _o)
	{
		_o.ViewDistance = new TPortalViewDistanceConfigUnion();
		_o.ViewDistance.Type = ViewDistanceType;
		switch (ViewDistanceType)
		{
		case TPortalViewDistanceConfig.ICustomViewDistance:
			_o.ViewDistance.Value = (this.ViewDistance<ICustomViewDistance>().HasValue ? this.ViewDistance<ICustomViewDistance>().Value.UnPack() : null);
			break;
		case TPortalViewDistanceConfig.IHighViewDistance:
			_o.ViewDistance.Value = (this.ViewDistance<IHighViewDistance>().HasValue ? this.ViewDistance<IHighViewDistance>().Value.UnPack() : null);
			break;
		case TPortalViewDistanceConfig.ILowViewDistance:
			_o.ViewDistance.Value = (this.ViewDistance<ILowViewDistance>().HasValue ? this.ViewDistance<ILowViewDistance>().Value.UnPack() : null);
			break;
		case TPortalViewDistanceConfig.IMidViewDistance:
			_o.ViewDistance.Value = (this.ViewDistance<IMidViewDistance>().HasValue ? this.ViewDistance<IMidViewDistance>().Value.UnPack() : null);
			break;
		}
		_o.ForceRenderActors = new List<IActorRefT>();
		for (int i = 0; i < ForceRenderActorsLength; i++)
		{
			_o.ForceRenderActors.Add(ForceRenderActors(i).HasValue ? ForceRenderActors(i).Value.UnPack() : null);
		}
		_o.SetRenderFlags = new List<IRenderFlagT>();
		for (int j = 0; j < SetRenderFlagsLength; j++)
		{
			_o.SetRenderFlags.Add(SetRenderFlags(j).HasValue ? SetRenderFlags(j).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IPortalRenderConfig> Pack(FlatBufferBuilder builder, IPortalRenderConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TPortalViewDistanceConfig viewDistance_type = ((_o.ViewDistance != null) ? _o.ViewDistance.Type : TPortalViewDistanceConfig.NONE);
		int viewDistanceOffset = ((_o.ViewDistance != null) ? TPortalViewDistanceConfigUnion.Pack(builder, _o.ViewDistance) : 0);
		VectorOffset forceRenderActorsOffset = default;
		if (_o.ForceRenderActors != null)
		{
			Offset<IActorRef>[] array = new Offset<IActorRef>[_o.ForceRenderActors.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IActorRef.Pack(builder, _o.ForceRenderActors[i]);
			}
			forceRenderActorsOffset = CreateForceRenderActorsVector(builder, array);
		}
		VectorOffset setRenderFlagsOffset = default;
		if (_o.SetRenderFlags != null)
		{
			StartSetRenderFlagsVector(builder, _o.SetRenderFlags.Count);
			for (int num = _o.SetRenderFlags.Count - 1; num >= 0; num--)
			{
				IRenderFlag.Pack(builder, _o.SetRenderFlags[num]);
			}
			setRenderFlagsOffset = builder.EndVector();
		}
		return CreateIPortalRenderConfig(builder, viewDistance_type, viewDistanceOffset, forceRenderActorsOffset, setRenderFlagsOffset, _o.NullMask);
	}
}
