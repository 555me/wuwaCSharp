using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Actor;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IStreamingRenderConfig : IFlatbufferObject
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

	public IStreamingRtEffectRef? RtEffectRef
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IStreamingRtEffectRef).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IRtSize? RtData
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IRtSize).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string FallbackCubeMapTexturePath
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

	public string FallbackCubeMapKey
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(20);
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

	public static IStreamingRenderConfig GetRootAsIStreamingRenderConfig(ByteBuffer _bb)
	{
		return GetRootAsIStreamingRenderConfig(_bb, default);
	}

	public static IStreamingRenderConfig GetRootAsIStreamingRenderConfig(ByteBuffer _bb, IStreamingRenderConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IStreamingRenderConfig __assign(int _i, ByteBuffer _bb)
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

	public Span<byte> GetFallbackCubeMapTexturePathBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetFallbackCubeMapTexturePathArray()
	{
		return __p.__vector_as_array<byte>(16);
	}

	public Span<byte> GetFallbackCubeMapKeyBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetFallbackCubeMapKeyArray()
	{
		return __p.__vector_as_array<byte>(18);
	}

	public static Offset<IStreamingRenderConfig> CreateIStreamingRenderConfig(FlatBufferBuilder builder, TPortalViewDistanceConfig ViewDistance_type = TPortalViewDistanceConfig.NONE, int ViewDistanceOffset = 0, VectorOffset ForceRenderActorsOffset = default(VectorOffset), VectorOffset SetRenderFlagsOffset = default(VectorOffset), Offset<IStreamingRtEffectRef> RtEffectRefOffset = default(Offset<IStreamingRtEffectRef>), Offset<IRtSize> RtDataOffset = default(Offset<IRtSize>), StringOffset FallbackCubeMapTexturePathOffset = default(StringOffset), StringOffset FallbackCubeMapKeyOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(9);
		AddFallbackCubeMapKey(builder, FallbackCubeMapKeyOffset);
		AddFallbackCubeMapTexturePath(builder, FallbackCubeMapTexturePathOffset);
		AddRtData(builder, RtDataOffset);
		AddRtEffectRef(builder, RtEffectRefOffset);
		AddSetRenderFlags(builder, SetRenderFlagsOffset);
		AddForceRenderActors(builder, ForceRenderActorsOffset);
		AddViewDistance(builder, ViewDistanceOffset);
		AddNullMask(builder, NullMask);
		AddViewDistanceType(builder, ViewDistance_type);
		return EndIStreamingRenderConfig(builder);
	}

	public static void StartIStreamingRenderConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(9);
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

	public static void AddRtEffectRef(FlatBufferBuilder builder, Offset<IStreamingRtEffectRef> rtEffectRefOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, rtEffectRefOffset.Value, 0);
	}

	public static void AddRtData(FlatBufferBuilder builder, Offset<IRtSize> rtDataOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, rtDataOffset.Value, 0);
	}

	public static void AddFallbackCubeMapTexturePath(FlatBufferBuilder builder, StringOffset fallbackCubeMapTexturePathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, fallbackCubeMapTexturePathOffset.Value, 0);
	}

	public static void AddFallbackCubeMapKey(FlatBufferBuilder builder, StringOffset fallbackCubeMapKeyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, fallbackCubeMapKeyOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(8, nullMask, (byte)0);
	}

	public static Offset<IStreamingRenderConfig> EndIStreamingRenderConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IStreamingRenderConfig>(builder.EndTable());
	}

	public IStreamingRenderConfigT UnPack()
	{
		IStreamingRenderConfigT streamingRenderConfigT = new IStreamingRenderConfigT();
		UnPackTo(streamingRenderConfigT);
		return streamingRenderConfigT;
	}

	public void UnPackTo(IStreamingRenderConfigT _o)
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
		_o.RtEffectRef = (RtEffectRef.HasValue ? RtEffectRef.Value.UnPack() : null);
		_o.RtData = (RtData.HasValue ? RtData.Value.UnPack() : null);
		_o.FallbackCubeMapTexturePath = FallbackCubeMapTexturePath;
		_o.FallbackCubeMapKey = FallbackCubeMapKey;
		_o.NullMask = NullMask;
	}

	public static Offset<IStreamingRenderConfig> Pack(FlatBufferBuilder builder, IStreamingRenderConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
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
		Offset<IStreamingRtEffectRef> rtEffectRefOffset = ((_o.RtEffectRef == null) ? default(Offset<IStreamingRtEffectRef>) : IStreamingRtEffectRef.Pack(builder, _o.RtEffectRef));
		Offset<IRtSize> rtDataOffset = ((_o.RtData == null) ? default(Offset<IRtSize>) : IRtSize.Pack(builder, _o.RtData));
		StringOffset fallbackCubeMapTexturePathOffset = ((_o.FallbackCubeMapTexturePath == null) ? default(StringOffset) : builder.CreateString(_o.FallbackCubeMapTexturePath));
		StringOffset fallbackCubeMapKeyOffset = ((_o.FallbackCubeMapKey == null) ? default(StringOffset) : builder.CreateString(_o.FallbackCubeMapKey));
		return CreateIStreamingRenderConfig(builder, viewDistance_type, viewDistanceOffset, forceRenderActorsOffset, setRenderFlagsOffset, rtEffectRefOffset, rtDataOffset, fallbackCubeMapTexturePathOffset, fallbackCubeMapKeyOffset, _o.NullMask);
	}
}
