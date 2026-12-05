using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Actor;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IModifyActorMaterial : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ActorRefsLength
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public TModifyActorMaterialType ConfigType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TModifyActorMaterialType.NONE;
			}
			return (TModifyActorMaterialType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IModifyActorMaterial GetRootAsIModifyActorMaterial(ByteBuffer _bb)
	{
		return GetRootAsIModifyActorMaterial(_bb, default);
	}

	public static IModifyActorMaterial GetRootAsIModifyActorMaterial(ByteBuffer _bb, IModifyActorMaterial obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IModifyActorMaterial __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IActorRef? ActorRefs(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IActorRef).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public TTable? Config<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IChangeActorMaterialData ConfigAsIChangeActorMaterialData()
	{
		return this.Config<IChangeActorMaterialData>().Value;
	}

	public IChangeActorMPC ConfigAsIChangeActorMPC()
	{
		return this.Config<IChangeActorMPC>().Value;
	}

	public static Offset<IModifyActorMaterial> CreateIModifyActorMaterial(FlatBufferBuilder builder, VectorOffset ActorRefsOffset = default(VectorOffset), TModifyActorMaterialType Config_type = TModifyActorMaterialType.NONE, int ConfigOffset = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddConfig(builder, ConfigOffset);
		AddActorRefs(builder, ActorRefsOffset);
		AddConfigType(builder, Config_type);
		return EndIModifyActorMaterial(builder);
	}

	public static void StartIModifyActorMaterial(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddActorRefs(FlatBufferBuilder builder, VectorOffset actorRefsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, actorRefsOffset.Value, 0);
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

	public static void AddConfigType(FlatBufferBuilder builder, TModifyActorMaterialType configType)
	{
		builder.AddByte(1, (byte)configType, (byte)0);
	}

	public static void AddConfig(FlatBufferBuilder builder, int configOffset)
	{
		builder.AddOffset(2, configOffset, 0);
	}

	public static Offset<IModifyActorMaterial> EndIModifyActorMaterial(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IModifyActorMaterial>(builder.EndTable());
	}

	public IModifyActorMaterialT UnPack()
	{
		IModifyActorMaterialT modifyActorMaterialT = new IModifyActorMaterialT();
		UnPackTo(modifyActorMaterialT);
		return modifyActorMaterialT;
	}

	public void UnPackTo(IModifyActorMaterialT _o)
	{
		_o.ActorRefs = new List<IActorRefT>();
		for (int i = 0; i < ActorRefsLength; i++)
		{
			_o.ActorRefs.Add(ActorRefs(i).HasValue ? ActorRefs(i).Value.UnPack() : null);
		}
		_o.Config = new TModifyActorMaterialTypeUnion();
		_o.Config.Type = ConfigType;
		switch (ConfigType)
		{
		case TModifyActorMaterialType.IChangeActorMaterialData:
			_o.Config.Value = (this.Config<IChangeActorMaterialData>().HasValue ? this.Config<IChangeActorMaterialData>().Value.UnPack() : null);
			break;
		case TModifyActorMaterialType.IChangeActorMPC:
			_o.Config.Value = (this.Config<IChangeActorMPC>().HasValue ? this.Config<IChangeActorMPC>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IModifyActorMaterial> Pack(FlatBufferBuilder builder, IModifyActorMaterialT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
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
		TModifyActorMaterialType config_type = ((_o.Config != null) ? _o.Config.Type : TModifyActorMaterialType.NONE);
		int configOffset = ((_o.Config != null) ? TModifyActorMaterialTypeUnion.Pack(builder, _o.Config) : 0);
		return CreateIModifyActorMaterial(builder, actorRefsOffset, config_type, configOffset);
	}
}
