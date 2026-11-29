using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IComponentConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int BaseActionsLength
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

	public string ActionsByComponent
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IComponentConfig GetRootAsIComponentConfig(ByteBuffer _bb)
	{
		return GetRootAsIComponentConfig(_bb, default);
	}

	public static IComponentConfig GetRootAsIComponentConfig(ByteBuffer _bb, IComponentConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IComponentConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public EAction BaseActions(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return EAction.Undefined;
		}
		return (EAction)__p.bb.GetUshort(__p.__vector(num) + j * 2);
	}

	public Span<EAction> GetBaseActionsBytes()
	{
		return __p.__vector_as_span<EAction>(4, 2);
	}

	public EAction[] GetBaseActionsArray()
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		EAction[] array = new EAction[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (EAction)__p.bb.GetUshort(num2 + i * 2);
		}
		return array;
	}

	public Span<byte> GetActionsByComponentBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetActionsByComponentArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IComponentConfig> CreateIComponentConfig(FlatBufferBuilder builder, VectorOffset BaseActionsOffset = default(VectorOffset), StringOffset ActionsByComponentOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddActionsByComponent(builder, ActionsByComponentOffset);
		AddBaseActions(builder, BaseActionsOffset);
		return EndIComponentConfig(builder);
	}

	public static void StartIComponentConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddBaseActions(FlatBufferBuilder builder, VectorOffset baseActionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, baseActionsOffset.Value, 0);
	}

	public static VectorOffset CreateBaseActionsVector(FlatBufferBuilder builder, EAction[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(2, data.Length, 2);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddUshort((ushort)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateBaseActionsVectorBlock(FlatBufferBuilder builder, EAction[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(2, data.Length, 2);
		builder.Add<EAction>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBaseActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<EAction> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(2, data.Count, 2);
		builder.Add<EAction>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBaseActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<EAction>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartBaseActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(2, numElems, 2);
	}

	public static void AddActionsByComponent(FlatBufferBuilder builder, StringOffset actionsByComponentOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, actionsByComponentOffset.Value, 0);
	}

	public static Offset<IComponentConfig> EndIComponentConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IComponentConfig>(builder.EndTable());
	}

	public IComponentConfigT UnPack()
	{
		IComponentConfigT componentConfigT = new IComponentConfigT();
		UnPackTo(componentConfigT);
		return componentConfigT;
	}

	public void UnPackTo(IComponentConfigT _o)
	{
		_o.BaseActions = new List<EAction>();
		for (int i = 0; i < BaseActionsLength; i++)
		{
			_o.BaseActions.Add(BaseActions(i));
		}
		_o.ActionsByComponent = ActionsByComponent;
	}

	public static Offset<IComponentConfig> Pack(FlatBufferBuilder builder, IComponentConfigT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset baseActionsOffset = default;
		if (_o.BaseActions != null)
		{
			EAction[] data = _o.BaseActions.ToArray();
			baseActionsOffset = CreateBaseActionsVector(builder, data);
		}
		StringOffset actionsByComponentOffset = ((_o.ActionsByComponent == null) ? default(StringOffset) : builder.CreateString(_o.ActionsByComponent));
		return CreateIComponentConfig(builder, baseActionsOffset, actionsByComponentOffset);
	}
}
