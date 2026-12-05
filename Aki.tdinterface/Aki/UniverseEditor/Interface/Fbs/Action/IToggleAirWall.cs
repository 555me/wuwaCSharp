using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Actor;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IToggleAirWall : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TToggleAirWall OptionType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TToggleAirWall.NONE;
			}
			return (TToggleAirWall)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ActorRefsLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IToggleAirWall GetRootAsIToggleAirWall(ByteBuffer _bb)
	{
		return GetRootAsIToggleAirWall(_bb, default);
	}

	public static IToggleAirWall GetRootAsIToggleAirWall(ByteBuffer _bb, IToggleAirWall obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IToggleAirWall __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Option<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICloseAirWall OptionAsICloseAirWall()
	{
		return this.Option<ICloseAirWall>().Value;
	}

	public IOpenAirWall OptionAsIOpenAirWall()
	{
		return this.Option<IOpenAirWall>().Value;
	}

	public IActorRef? ActorRefs(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IActorRef).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IToggleAirWall> CreateIToggleAirWall(FlatBufferBuilder builder, TToggleAirWall Option_type = TToggleAirWall.NONE, int OptionOffset = 0, VectorOffset ActorRefsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddActorRefs(builder, ActorRefsOffset);
		AddOption(builder, OptionOffset);
		AddOptionType(builder, Option_type);
		return EndIToggleAirWall(builder);
	}

	public static void StartIToggleAirWall(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddOptionType(FlatBufferBuilder builder, TToggleAirWall optionType)
	{
		builder.AddByte(0, (byte)optionType, (byte)0);
	}

	public static void AddOption(FlatBufferBuilder builder, int optionOffset)
	{
		builder.AddOffset(1, optionOffset, 0);
	}

	public static void AddActorRefs(FlatBufferBuilder builder, VectorOffset actorRefsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, actorRefsOffset.Value, 0);
	}

	public static VectorOffset CreateActorRefsVector(FlatBufferBuilder builder, Offset<IActorRef>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateActorRefsVectorBlock(FlatBufferBuilder builder, Offset<IActorRef>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActorRef>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActorRefsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActorRef>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActorRef>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActorRefsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActorRef>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartActorRefsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IToggleAirWall> EndIToggleAirWall(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IToggleAirWall>(builder.EndTable());
	}

	public IToggleAirWallT UnPack()
	{
		IToggleAirWallT toggleAirWallT = new IToggleAirWallT();
		UnPackTo(toggleAirWallT);
		return toggleAirWallT;
	}

	public void UnPackTo(IToggleAirWallT _o)
	{
		_o.Option = new TToggleAirWallUnion();
		_o.Option.Type = OptionType;
		switch (OptionType)
		{
		case TToggleAirWall.ICloseAirWall:
			_o.Option.Value = (this.Option<ICloseAirWall>().HasValue ? this.Option<ICloseAirWall>().Value.UnPack() : null);
			break;
		case TToggleAirWall.IOpenAirWall:
			_o.Option.Value = (this.Option<IOpenAirWall>().HasValue ? this.Option<IOpenAirWall>().Value.UnPack() : null);
			break;
		}
		_o.ActorRefs = new List<IActorRefT>();
		for (int i = 0; i < ActorRefsLength; i++)
		{
			_o.ActorRefs.Add(ActorRefs(i).HasValue ? ActorRefs(i).Value.UnPack() : null);
		}
	}

	public static Offset<IToggleAirWall> Pack(FlatBufferBuilder builder, IToggleAirWallT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TToggleAirWall option_type = ((_o.Option != null) ? _o.Option.Type : TToggleAirWall.NONE);
		int optionOffset = ((_o.Option != null) ? TToggleAirWallUnion.Pack(builder, _o.Option) : 0);
		VectorOffset actorRefsOffset = default;
		if (_o.ActorRefs != null)
		{
			Offset<IActorRef>[] array = new Offset<IActorRef>[_o.ActorRefs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IActorRef.Pack(builder, _o.ActorRefs[i]);
			}
			actorRefsOffset = CreateActorRefsVector(builder, array);
		}
		return CreateIToggleAirWall(builder, option_type, optionOffset, actorRefsOffset);
	}
}
