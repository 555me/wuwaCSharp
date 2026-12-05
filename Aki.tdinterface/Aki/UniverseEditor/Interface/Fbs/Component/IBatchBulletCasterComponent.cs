using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IBatchBulletCasterComponent : IFlatbufferObject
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

	public string WarningEffect
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public EBatchBulletMovementType MovementType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EBatchBulletMovementType.Sprint;
			}
			return (EBatchBulletMovementType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int BulletListLength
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

	public int BatchListLength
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

	public static IBatchBulletCasterComponent GetRootAsIBatchBulletCasterComponent(ByteBuffer _bb)
	{
		return GetRootAsIBatchBulletCasterComponent(_bb, default);
	}

	public static IBatchBulletCasterComponent GetRootAsIBatchBulletCasterComponent(ByteBuffer _bb, IBatchBulletCasterComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBatchBulletCasterComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetWarningEffectBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetWarningEffectArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public IPosRot? BulletList(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IPosRot).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IBatchBulletItem? BatchList(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IBatchBulletItem).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IBatchBulletCasterComponent> CreateIBatchBulletCasterComponent(FlatBufferBuilder builder, bool Disabled = false, StringOffset WarningEffectOffset = default(StringOffset), EBatchBulletMovementType MovementType = EBatchBulletMovementType.Sprint, VectorOffset BulletListOffset = default(VectorOffset), VectorOffset BatchListOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddBatchList(builder, BatchListOffset);
		AddBulletList(builder, BulletListOffset);
		AddWarningEffect(builder, WarningEffectOffset);
		AddNullMask(builder, NullMask);
		AddMovementType(builder, MovementType);
		AddDisabled(builder, Disabled);
		return EndIBatchBulletCasterComponent(builder);
	}

	public static void StartIBatchBulletCasterComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddWarningEffect(FlatBufferBuilder builder, StringOffset warningEffectOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, warningEffectOffset.Value, 0);
	}

	public static void AddMovementType(FlatBufferBuilder builder, EBatchBulletMovementType movementType)
	{
		builder.AddByte(2, (byte)movementType, (byte)0);
	}

	public static void AddBulletList(FlatBufferBuilder builder, VectorOffset bulletListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, bulletListOffset.Value, 0);
	}

	public static VectorOffset CreateBulletListVector(FlatBufferBuilder builder, Offset<IPosRot>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateBulletListVectorBlock(FlatBufferBuilder builder, Offset<IPosRot>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IPosRot>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBulletListVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IPosRot>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IPosRot>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBulletListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IPosRot>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartBulletListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddBatchList(FlatBufferBuilder builder, VectorOffset batchListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, batchListOffset.Value, 0);
	}

	public static VectorOffset CreateBatchListVector(FlatBufferBuilder builder, Offset<IBatchBulletItem>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateBatchListVectorBlock(FlatBufferBuilder builder, Offset<IBatchBulletItem>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IBatchBulletItem>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBatchListVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IBatchBulletItem>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IBatchBulletItem>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBatchListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IBatchBulletItem>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartBatchListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IBatchBulletCasterComponent> EndIBatchBulletCasterComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBatchBulletCasterComponent>(builder.EndTable());
	}

	public IBatchBulletCasterComponentT UnPack()
	{
		IBatchBulletCasterComponentT batchBulletCasterComponentT = new IBatchBulletCasterComponentT();
		UnPackTo(batchBulletCasterComponentT);
		return batchBulletCasterComponentT;
	}

	public void UnPackTo(IBatchBulletCasterComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.WarningEffect = WarningEffect;
		_o.MovementType = MovementType;
		_o.BulletList = new List<IPosRotT>();
		for (int i = 0; i < BulletListLength; i++)
		{
			_o.BulletList.Add(BulletList(i).HasValue ? BulletList(i).Value.UnPack() : null);
		}
		_o.BatchList = new List<IBatchBulletItemT>();
		for (int j = 0; j < BatchListLength; j++)
		{
			_o.BatchList.Add(BatchList(j).HasValue ? BatchList(j).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IBatchBulletCasterComponent> Pack(FlatBufferBuilder builder, IBatchBulletCasterComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset warningEffectOffset = ((_o.WarningEffect == null) ? default(StringOffset) : builder.CreateString(_o.WarningEffect));
		VectorOffset bulletListOffset = default;
		if (_o.BulletList != null)
		{
			Offset<IPosRot>[] array = new Offset<IPosRot>[_o.BulletList.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IPosRot.Pack(builder, _o.BulletList[i]);
			}
			bulletListOffset = CreateBulletListVector(builder, array);
		}
		VectorOffset batchListOffset = default;
		if (_o.BatchList != null)
		{
			Offset<IBatchBulletItem>[] array2 = new Offset<IBatchBulletItem>[_o.BatchList.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IBatchBulletItem.Pack(builder, _o.BatchList[j]);
			}
			batchListOffset = CreateBatchListVector(builder, array2);
		}
		return CreateIBatchBulletCasterComponent(builder, _o.Disabled, warningEffectOffset, _o.MovementType, bulletListOffset, batchListOffset, _o.NullMask);
	}
}
