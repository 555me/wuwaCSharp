using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IElementalBoxFoundationComponent : IFlatbufferObject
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

	public EElementalType ElementalType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EElementalType.Fire;
			}
			return (EElementalType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int MaxCarryRange
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int InitialActiveElementalBoxId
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

	public int LoopTeleportMappingFoundationId
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int OnObtainNucleusActionsLength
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

	public int OnReturnNucleusActionsLength
	{
		get
		{
			int num = __p.__offset(16);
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

	public static IElementalBoxFoundationComponent GetRootAsIElementalBoxFoundationComponent(ByteBuffer _bb)
	{
		return GetRootAsIElementalBoxFoundationComponent(_bb, default);
	}

	public static IElementalBoxFoundationComponent GetRootAsIElementalBoxFoundationComponent(ByteBuffer _bb, IElementalBoxFoundationComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IElementalBoxFoundationComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IActionInfo? OnObtainNucleusActions(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActionInfo? OnReturnNucleusActions(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IElementalBoxFoundationComponent> CreateIElementalBoxFoundationComponent(FlatBufferBuilder builder, bool Disabled = false, EElementalType ElementalType = EElementalType.Fire, int MaxCarryRange = 0, int InitialActiveElementalBoxId = 0, int LoopTeleportMappingFoundationId = 0, VectorOffset OnObtainNucleusActionsOffset = default(VectorOffset), VectorOffset OnReturnNucleusActionsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddOnReturnNucleusActions(builder, OnReturnNucleusActionsOffset);
		AddOnObtainNucleusActions(builder, OnObtainNucleusActionsOffset);
		AddLoopTeleportMappingFoundationId(builder, LoopTeleportMappingFoundationId);
		AddInitialActiveElementalBoxId(builder, InitialActiveElementalBoxId);
		AddMaxCarryRange(builder, MaxCarryRange);
		AddNullMask(builder, NullMask);
		AddElementalType(builder, ElementalType);
		AddDisabled(builder, Disabled);
		return EndIElementalBoxFoundationComponent(builder);
	}

	public static void StartIElementalBoxFoundationComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddElementalType(FlatBufferBuilder builder, EElementalType elementalType)
	{
		builder.AddByte(1, (byte)elementalType, (byte)0);
	}

	public static void AddMaxCarryRange(FlatBufferBuilder builder, int maxCarryRange)
	{
		builder.AddInt(2, maxCarryRange, 0);
	}

	public static void AddInitialActiveElementalBoxId(FlatBufferBuilder builder, int initialActiveElementalBoxId)
	{
		builder.AddInt(3, initialActiveElementalBoxId, 0);
	}

	public static void AddLoopTeleportMappingFoundationId(FlatBufferBuilder builder, int loopTeleportMappingFoundationId)
	{
		builder.AddInt(4, loopTeleportMappingFoundationId, 0);
	}

	public static void AddOnObtainNucleusActions(FlatBufferBuilder builder, VectorOffset onObtainNucleusActionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, onObtainNucleusActionsOffset.Value, 0);
	}

	public static VectorOffset CreateOnObtainNucleusActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateOnObtainNucleusActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOnObtainNucleusActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOnObtainNucleusActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartOnObtainNucleusActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddOnReturnNucleusActions(FlatBufferBuilder builder, VectorOffset onReturnNucleusActionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, onReturnNucleusActionsOffset.Value, 0);
	}

	public static VectorOffset CreateOnReturnNucleusActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateOnReturnNucleusActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOnReturnNucleusActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOnReturnNucleusActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartOnReturnNucleusActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<IElementalBoxFoundationComponent> EndIElementalBoxFoundationComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IElementalBoxFoundationComponent>(builder.EndTable());
	}

	public IElementalBoxFoundationComponentT UnPack()
	{
		IElementalBoxFoundationComponentT elementalBoxFoundationComponentT = new IElementalBoxFoundationComponentT();
		UnPackTo(elementalBoxFoundationComponentT);
		return elementalBoxFoundationComponentT;
	}

	public void UnPackTo(IElementalBoxFoundationComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.ElementalType = ElementalType;
		_o.MaxCarryRange = MaxCarryRange;
		_o.InitialActiveElementalBoxId = InitialActiveElementalBoxId;
		_o.LoopTeleportMappingFoundationId = LoopTeleportMappingFoundationId;
		_o.OnObtainNucleusActions = new List<IActionInfoT>();
		for (int i = 0; i < OnObtainNucleusActionsLength; i++)
		{
			_o.OnObtainNucleusActions.Add(OnObtainNucleusActions(i).HasValue ? OnObtainNucleusActions(i).Value.UnPack() : null);
		}
		_o.OnReturnNucleusActions = new List<IActionInfoT>();
		for (int j = 0; j < OnReturnNucleusActionsLength; j++)
		{
			_o.OnReturnNucleusActions.Add(OnReturnNucleusActions(j).HasValue ? OnReturnNucleusActions(j).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IElementalBoxFoundationComponent> Pack(FlatBufferBuilder builder, IElementalBoxFoundationComponentT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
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
		VectorOffset onObtainNucleusActionsOffset = default;
		if (_o.OnObtainNucleusActions != null)
		{
			Offset<IActionInfo>[] array = new Offset<IActionInfo>[_o.OnObtainNucleusActions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IActionInfo.Pack(builder, _o.OnObtainNucleusActions[i]);
			}
			onObtainNucleusActionsOffset = CreateOnObtainNucleusActionsVector(builder, array);
		}
		VectorOffset onReturnNucleusActionsOffset = default;
		if (_o.OnReturnNucleusActions != null)
		{
			Offset<IActionInfo>[] array2 = new Offset<IActionInfo>[_o.OnReturnNucleusActions.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IActionInfo.Pack(builder, _o.OnReturnNucleusActions[j]);
			}
			onReturnNucleusActionsOffset = CreateOnReturnNucleusActionsVector(builder, array2);
		}
		return CreateIElementalBoxFoundationComponent(builder, _o.Disabled, _o.ElementalType, _o.MaxCarryRange, _o.InitialActiveElementalBoxId, _o.LoopTeleportMappingFoundationId, onObtainNucleusActionsOffset, onReturnNucleusActionsOffset, _o.NullMask);
	}
}
