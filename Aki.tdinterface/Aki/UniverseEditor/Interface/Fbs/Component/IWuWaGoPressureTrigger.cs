using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWuWaGoPressureTrigger : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EWuWaGoEntityType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EWuWaGoEntityType.LevelCenter;
			}
			return (EWuWaGoEntityType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IWuWaGoGridLinkData? LinkData
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IWuWaGoGridLinkData).__assign(num + __p.bb_pos, __p.bb);
		}
	}

	public int EnterActionListLength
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

	public int ExitActionListLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IWuWaGoPressureTrigger GetRootAsIWuWaGoPressureTrigger(ByteBuffer _bb)
	{
		return GetRootAsIWuWaGoPressureTrigger(_bb, default);
	}

	public static IWuWaGoPressureTrigger GetRootAsIWuWaGoPressureTrigger(ByteBuffer _bb, IWuWaGoPressureTrigger obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWuWaGoPressureTrigger __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IActionInfo? EnterActionList(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActionInfo? ExitActionList(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IWuWaGoPressureTrigger> CreateIWuWaGoPressureTrigger(FlatBufferBuilder builder, EWuWaGoEntityType Type = EWuWaGoEntityType.LevelCenter, IWuWaGoGridLinkDataT LinkData = null, VectorOffset EnterActionListOffset = default(VectorOffset), VectorOffset ExitActionListOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddExitActionList(builder, ExitActionListOffset);
		AddEnterActionList(builder, EnterActionListOffset);
		AddLinkData(builder, IWuWaGoGridLinkData.Pack(builder, LinkData));
		AddType(builder, Type);
		return EndIWuWaGoPressureTrigger(builder);
	}

	public static void StartIWuWaGoPressureTrigger(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EWuWaGoEntityType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLinkData(FlatBufferBuilder builder, Offset<IWuWaGoGridLinkData> linkDataOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddStruct(1, linkDataOffset.Value, 0);
	}

	public static void AddEnterActionList(FlatBufferBuilder builder, VectorOffset enterActionListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, enterActionListOffset.Value, 0);
	}

	public static VectorOffset CreateEnterActionListVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEnterActionListVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEnterActionListVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEnterActionListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEnterActionListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddExitActionList(FlatBufferBuilder builder, VectorOffset exitActionListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, exitActionListOffset.Value, 0);
	}

	public static VectorOffset CreateExitActionListVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateExitActionListVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateExitActionListVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateExitActionListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartExitActionListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IWuWaGoPressureTrigger> EndIWuWaGoPressureTrigger(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWuWaGoPressureTrigger>(builder.EndTable());
	}

	public IWuWaGoPressureTriggerT UnPack()
	{
		IWuWaGoPressureTriggerT wuWaGoPressureTriggerT = new IWuWaGoPressureTriggerT();
		UnPackTo(wuWaGoPressureTriggerT);
		return wuWaGoPressureTriggerT;
	}

	public void UnPackTo(IWuWaGoPressureTriggerT _o)
	{
		_o.Type = Type;
		_o.LinkData = (LinkData.HasValue ? LinkData.Value.UnPack() : null);
		_o.EnterActionList = new List<IActionInfoT>();
		for (int i = 0; i < EnterActionListLength; i++)
		{
			_o.EnterActionList.Add(EnterActionList(i).HasValue ? EnterActionList(i).Value.UnPack() : null);
		}
		_o.ExitActionList = new List<IActionInfoT>();
		for (int j = 0; j < ExitActionListLength; j++)
		{
			_o.ExitActionList.Add(ExitActionList(j).HasValue ? ExitActionList(j).Value.UnPack() : null);
		}
	}

	public static Offset<IWuWaGoPressureTrigger> Pack(FlatBufferBuilder builder, IWuWaGoPressureTriggerT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset enterActionListOffset = default;
		if (_o.EnterActionList != null)
		{
			Offset<IActionInfo>[] array = new Offset<IActionInfo>[_o.EnterActionList.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IActionInfo.Pack(builder, _o.EnterActionList[i]);
			}
			enterActionListOffset = CreateEnterActionListVector(builder, array);
		}
		VectorOffset exitActionListOffset = default;
		if (_o.ExitActionList != null)
		{
			Offset<IActionInfo>[] array2 = new Offset<IActionInfo>[_o.ExitActionList.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IActionInfo.Pack(builder, _o.ExitActionList[j]);
			}
			exitActionListOffset = CreateExitActionListVector(builder, array2);
		}
		return CreateIWuWaGoPressureTrigger(builder, _o.Type, _o.LinkData, enterActionListOffset, exitActionListOffset);
	}
}
