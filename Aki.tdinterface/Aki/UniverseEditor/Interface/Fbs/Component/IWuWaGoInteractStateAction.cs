using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWuWaGoInteractStateAction : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string EntityState
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int ActionListLength
	{
		get
		{
			int num = __p.__offset(6);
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

	public static IWuWaGoInteractStateAction GetRootAsIWuWaGoInteractStateAction(ByteBuffer _bb)
	{
		return GetRootAsIWuWaGoInteractStateAction(_bb, default);
	}

	public static IWuWaGoInteractStateAction GetRootAsIWuWaGoInteractStateAction(ByteBuffer _bb, IWuWaGoInteractStateAction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWuWaGoInteractStateAction __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetEntityStateBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetEntityStateArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public IActionInfo? ActionList(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IWuWaGoInteractStateAction> CreateIWuWaGoInteractStateAction(FlatBufferBuilder builder, StringOffset EntityStateOffset = default(StringOffset), VectorOffset ActionListOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddActionList(builder, ActionListOffset);
		AddEntityState(builder, EntityStateOffset);
		return EndIWuWaGoInteractStateAction(builder);
	}

	public static void StartIWuWaGoInteractStateAction(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddEntityState(FlatBufferBuilder builder, StringOffset entityStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, entityStateOffset.Value, 0);
	}

	public static void AddActionList(FlatBufferBuilder builder, VectorOffset actionListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, actionListOffset.Value, 0);
	}

	public static VectorOffset CreateActionListVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateActionListVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActionListVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActionListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartActionListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IWuWaGoInteractStateAction> EndIWuWaGoInteractStateAction(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWuWaGoInteractStateAction>(builder.EndTable());
	}

	public IWuWaGoInteractStateActionT UnPack()
	{
		IWuWaGoInteractStateActionT wuWaGoInteractStateActionT = new IWuWaGoInteractStateActionT();
		UnPackTo(wuWaGoInteractStateActionT);
		return wuWaGoInteractStateActionT;
	}

	public void UnPackTo(IWuWaGoInteractStateActionT _o)
	{
		_o.EntityState = EntityState;
		_o.ActionList = new List<IActionInfoT>();
		for (int i = 0; i < ActionListLength; i++)
		{
			_o.ActionList.Add(ActionList(i).HasValue ? ActionList(i).Value.UnPack() : null);
		}
	}

	public static Offset<IWuWaGoInteractStateAction> Pack(FlatBufferBuilder builder, IWuWaGoInteractStateActionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset entityStateOffset = ((_o.EntityState == null) ? default(StringOffset) : builder.CreateString(_o.EntityState));
		VectorOffset actionListOffset = default;
		if (_o.ActionList != null)
		{
			Offset<IActionInfo>[] array = new Offset<IActionInfo>[_o.ActionList.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IActionInfo.Pack(builder, _o.ActionList[i]);
			}
			actionListOffset = CreateActionListVector(builder, array);
		}
		return CreateIWuWaGoInteractStateAction(builder, entityStateOffset, actionListOffset);
	}
}
