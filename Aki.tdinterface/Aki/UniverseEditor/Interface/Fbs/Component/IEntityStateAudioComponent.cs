using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IEntityStateAudioComponent : IFlatbufferObject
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

	public TAkEventType AkEventTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TAkEventType.NONE;
			}
			return (TAkEventType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EAudioRangeType AudioRangeType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EAudioRangeType.SceneActorRefComp;
			}
			return (EAudioRangeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ConfigLength
	{
		get
		{
			int num = __p.__offset(12);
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
			int num = __p.__offset(14);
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

	public static IEntityStateAudioComponent GetRootAsIEntityStateAudioComponent(ByteBuffer _bb)
	{
		return GetRootAsIEntityStateAudioComponent(_bb, default);
	}

	public static IEntityStateAudioComponent GetRootAsIEntityStateAudioComponent(ByteBuffer _bb, IEntityStateAudioComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityStateAudioComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? AkEventType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IBoxAkEvent AkEventTypeAsIBoxAkEvent()
	{
		return this.AkEventType<IBoxAkEvent>().Value;
	}

	public IDefaultAkEvent AkEventTypeAsIDefaultAkEvent()
	{
		return this.AkEventType<IDefaultAkEvent>().Value;
	}

	public IPointAkEvent AkEventTypeAsIPointAkEvent()
	{
		return this.AkEventType<IPointAkEvent>().Value;
	}

	public IEntityStateAudioConfig? Config(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IEntityStateAudioConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IEntityStateAudioComponent> CreateIEntityStateAudioComponent(FlatBufferBuilder builder, bool Disabled = false, TAkEventType AkEventType_type = TAkEventType.NONE, int AkEventTypeOffset = 0, EAudioRangeType AudioRangeType = EAudioRangeType.SceneActorRefComp, VectorOffset ConfigOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddConfig(builder, ConfigOffset);
		AddAkEventType(builder, AkEventTypeOffset);
		AddNullMask(builder, NullMask);
		AddAudioRangeType(builder, AudioRangeType);
		AddAkEventTypeType(builder, AkEventType_type);
		AddDisabled(builder, Disabled);
		return EndIEntityStateAudioComponent(builder);
	}

	public static void StartIEntityStateAudioComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddAkEventTypeType(FlatBufferBuilder builder, TAkEventType akEventTypeType)
	{
		builder.AddByte(1, (byte)akEventTypeType, (byte)0);
	}

	public static void AddAkEventType(FlatBufferBuilder builder, int akEventTypeOffset)
	{
		builder.AddOffset(2, akEventTypeOffset, 0);
	}

	public static void AddAudioRangeType(FlatBufferBuilder builder, EAudioRangeType audioRangeType)
	{
		builder.AddByte(3, (byte)audioRangeType, (byte)0);
	}

	public static void AddConfig(FlatBufferBuilder builder, VectorOffset configOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, configOffset.Value, 0);
	}

	public static VectorOffset CreateConfigVector(FlatBufferBuilder builder, Offset<IEntityStateAudioConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateConfigVectorBlock(FlatBufferBuilder builder, Offset<IEntityStateAudioConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IEntityStateAudioConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConfigVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IEntityStateAudioConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IEntityStateAudioConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConfigVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IEntityStateAudioConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartConfigVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IEntityStateAudioComponent> EndIEntityStateAudioComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityStateAudioComponent>(builder.EndTable());
	}

	public IEntityStateAudioComponentT UnPack()
	{
		IEntityStateAudioComponentT entityStateAudioComponentT = new IEntityStateAudioComponentT();
		UnPackTo(entityStateAudioComponentT);
		return entityStateAudioComponentT;
	}

	public void UnPackTo(IEntityStateAudioComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.AkEventType = new TAkEventTypeUnion();
		_o.AkEventType.Type = AkEventTypeType;
		switch (AkEventTypeType)
		{
		case TAkEventType.IBoxAkEvent:
			_o.AkEventType.Value = (this.AkEventType<IBoxAkEvent>().HasValue ? this.AkEventType<IBoxAkEvent>().Value.UnPack() : null);
			break;
		case TAkEventType.IDefaultAkEvent:
			_o.AkEventType.Value = (this.AkEventType<IDefaultAkEvent>().HasValue ? this.AkEventType<IDefaultAkEvent>().Value.UnPack() : null);
			break;
		case TAkEventType.IPointAkEvent:
			_o.AkEventType.Value = (this.AkEventType<IPointAkEvent>().HasValue ? this.AkEventType<IPointAkEvent>().Value.UnPack() : null);
			break;
		}
		_o.AudioRangeType = AudioRangeType;
		_o.Config = new List<IEntityStateAudioConfigT>();
		for (int i = 0; i < ConfigLength; i++)
		{
			_o.Config.Add(Config(i).HasValue ? Config(i).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IEntityStateAudioComponent> Pack(FlatBufferBuilder builder, IEntityStateAudioComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TAkEventType akEventType_type = ((_o.AkEventType != null) ? _o.AkEventType.Type : TAkEventType.NONE);
		int akEventTypeOffset = ((_o.AkEventType != null) ? TAkEventTypeUnion.Pack(builder, _o.AkEventType) : 0);
		VectorOffset configOffset = default;
		if (_o.Config != null)
		{
			Offset<IEntityStateAudioConfig>[] array = new Offset<IEntityStateAudioConfig>[_o.Config.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IEntityStateAudioConfig.Pack(builder, _o.Config[i]);
			}
			configOffset = CreateConfigVector(builder, array);
		}
		return CreateIEntityStateAudioComponent(builder, _o.Disabled, akEventType_type, akEventTypeOffset, _o.AudioRangeType, configOffset, _o.NullMask);
	}
}
