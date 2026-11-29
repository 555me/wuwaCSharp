using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAiAlertNotifyComponent : IFlatbufferObject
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

	public IExtraAiAlert? ExtraAiAlert
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IExtraAiAlert).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int ExcludeEntitiesLength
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

	public string AlertSound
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

	public static IAiAlertNotifyComponent GetRootAsIAiAlertNotifyComponent(ByteBuffer _bb)
	{
		return GetRootAsIAiAlertNotifyComponent(_bb, default);
	}

	public static IAiAlertNotifyComponent GetRootAsIAiAlertNotifyComponent(ByteBuffer _bb, IAiAlertNotifyComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAiAlertNotifyComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int ExcludeEntities(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetExcludeEntitiesBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetExcludeEntitiesArray()
	{
		return __p.__vector_as_array<int>(8);
	}

	public Span<byte> GetAlertSoundBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetAlertSoundArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<IAiAlertNotifyComponent> CreateIAiAlertNotifyComponent(FlatBufferBuilder builder, bool Disabled = false, Offset<IExtraAiAlert> ExtraAiAlertOffset = default(Offset<IExtraAiAlert>), VectorOffset ExcludeEntitiesOffset = default(VectorOffset), StringOffset AlertSoundOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddAlertSound(builder, AlertSoundOffset);
		AddExcludeEntities(builder, ExcludeEntitiesOffset);
		AddExtraAiAlert(builder, ExtraAiAlertOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIAiAlertNotifyComponent(builder);
	}

	public static void StartIAiAlertNotifyComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddExtraAiAlert(FlatBufferBuilder builder, Offset<IExtraAiAlert> extraAiAlertOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, extraAiAlertOffset.Value, 0);
	}

	public static void AddExcludeEntities(FlatBufferBuilder builder, VectorOffset excludeEntitiesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, excludeEntitiesOffset.Value, 0);
	}

	public static VectorOffset CreateExcludeEntitiesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateExcludeEntitiesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateExcludeEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateExcludeEntitiesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartExcludeEntitiesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddAlertSound(FlatBufferBuilder builder, StringOffset alertSoundOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, alertSoundOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IAiAlertNotifyComponent> EndIAiAlertNotifyComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAiAlertNotifyComponent>(builder.EndTable());
	}

	public IAiAlertNotifyComponentT UnPack()
	{
		IAiAlertNotifyComponentT aiAlertNotifyComponentT = new IAiAlertNotifyComponentT();
		UnPackTo(aiAlertNotifyComponentT);
		return aiAlertNotifyComponentT;
	}

	public void UnPackTo(IAiAlertNotifyComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.ExtraAiAlert = (ExtraAiAlert.HasValue ? ExtraAiAlert.Value.UnPack() : null);
		_o.ExcludeEntities = new List<int>();
		for (int i = 0; i < ExcludeEntitiesLength; i++)
		{
			_o.ExcludeEntities.Add(ExcludeEntities(i));
		}
		_o.AlertSound = AlertSound;
		_o.NullMask = NullMask;
	}

	public static Offset<IAiAlertNotifyComponent> Pack(FlatBufferBuilder builder, IAiAlertNotifyComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IExtraAiAlert> extraAiAlertOffset = ((_o.ExtraAiAlert == null) ? default(Offset<IExtraAiAlert>) : IExtraAiAlert.Pack(builder, _o.ExtraAiAlert));
		VectorOffset excludeEntitiesOffset = default;
		if (_o.ExcludeEntities != null)
		{
			int[] data = _o.ExcludeEntities.ToArray();
			excludeEntitiesOffset = CreateExcludeEntitiesVector(builder, data);
		}
		StringOffset alertSoundOffset = ((_o.AlertSound == null) ? default(StringOffset) : builder.CreateString(_o.AlertSound));
		return CreateIAiAlertNotifyComponent(builder, _o.Disabled, extraAiAlertOffset, excludeEntitiesOffset, alertSoundOffset, _o.NullMask);
	}
}
