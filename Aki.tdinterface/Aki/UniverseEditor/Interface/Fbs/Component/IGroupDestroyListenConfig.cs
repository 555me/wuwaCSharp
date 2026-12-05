using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IGroupDestroyListenConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETemplateEntityGroupType GroupType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETemplateEntityGroupType.None;
			}
			return (ETemplateEntityGroupType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int OnTriggerActionsLength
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

	public IChangeTemplateInstanceStateConfig? ChangeInstanceStateConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IChangeTemplateInstanceStateConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGroupDestroyListenConfig GetRootAsIGroupDestroyListenConfig(ByteBuffer _bb)
	{
		return GetRootAsIGroupDestroyListenConfig(_bb, default);
	}

	public static IGroupDestroyListenConfig GetRootAsIGroupDestroyListenConfig(ByteBuffer _bb, IGroupDestroyListenConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGroupDestroyListenConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IActionInfo? OnTriggerActions(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IGroupDestroyListenConfig> CreateIGroupDestroyListenConfig(FlatBufferBuilder builder, ETemplateEntityGroupType GroupType = ETemplateEntityGroupType.None, VectorOffset OnTriggerActionsOffset = default(VectorOffset), Offset<IChangeTemplateInstanceStateConfig> ChangeInstanceStateConfigOffset = default(Offset<IChangeTemplateInstanceStateConfig>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddChangeInstanceStateConfig(builder, ChangeInstanceStateConfigOffset);
		AddOnTriggerActions(builder, OnTriggerActionsOffset);
		AddGroupType(builder, GroupType);
		return EndIGroupDestroyListenConfig(builder);
	}

	public static void StartIGroupDestroyListenConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddGroupType(FlatBufferBuilder builder, ETemplateEntityGroupType groupType)
	{
		builder.AddByte(0, (byte)groupType, (byte)0);
	}

	public static void AddOnTriggerActions(FlatBufferBuilder builder, VectorOffset onTriggerActionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, onTriggerActionsOffset.Value, 0);
	}

	public static VectorOffset CreateOnTriggerActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateOnTriggerActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOnTriggerActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOnTriggerActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartOnTriggerActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddChangeInstanceStateConfig(FlatBufferBuilder builder, Offset<IChangeTemplateInstanceStateConfig> changeInstanceStateConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, changeInstanceStateConfigOffset.Value, 0);
	}

	public static Offset<IGroupDestroyListenConfig> EndIGroupDestroyListenConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGroupDestroyListenConfig>(builder.EndTable());
	}

	public IGroupDestroyListenConfigT UnPack()
	{
		IGroupDestroyListenConfigT groupDestroyListenConfigT = new IGroupDestroyListenConfigT();
		UnPackTo(groupDestroyListenConfigT);
		return groupDestroyListenConfigT;
	}

	public void UnPackTo(IGroupDestroyListenConfigT _o)
	{
		_o.GroupType = GroupType;
		_o.OnTriggerActions = new List<IActionInfoT>();
		for (int i = 0; i < OnTriggerActionsLength; i++)
		{
			_o.OnTriggerActions.Add(OnTriggerActions(i).HasValue ? OnTriggerActions(i).Value.UnPack() : null);
		}
		_o.ChangeInstanceStateConfig = (ChangeInstanceStateConfig.HasValue ? ChangeInstanceStateConfig.Value.UnPack() : null);
	}

	public static Offset<IGroupDestroyListenConfig> Pack(FlatBufferBuilder builder, IGroupDestroyListenConfigT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset onTriggerActionsOffset = default;
		if (_o.OnTriggerActions != null)
		{
			Offset<IActionInfo>[] array = new Offset<IActionInfo>[_o.OnTriggerActions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IActionInfo.Pack(builder, _o.OnTriggerActions[i]);
			}
			onTriggerActionsOffset = CreateOnTriggerActionsVector(builder, array);
		}
		Offset<IChangeTemplateInstanceStateConfig> changeInstanceStateConfigOffset = ((_o.ChangeInstanceStateConfig == null) ? default(Offset<IChangeTemplateInstanceStateConfig>) : IChangeTemplateInstanceStateConfig.Pack(builder, _o.ChangeInstanceStateConfig));
		return CreateIGroupDestroyListenConfig(builder, _o.GroupType, onTriggerActionsOffset, changeInstanceStateConfigOffset);
	}
}
