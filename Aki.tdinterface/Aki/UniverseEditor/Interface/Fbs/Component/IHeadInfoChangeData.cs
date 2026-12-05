using System;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IHeadInfoChangeData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IConditionGroup? Conditions
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string TidName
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

	public string Icon
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string TidSecondaryName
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IHeadInfoChangeData GetRootAsIHeadInfoChangeData(ByteBuffer _bb)
	{
		return GetRootAsIHeadInfoChangeData(_bb, default);
	}

	public static IHeadInfoChangeData GetRootAsIHeadInfoChangeData(ByteBuffer _bb, IHeadInfoChangeData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHeadInfoChangeData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTidNameArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public Span<byte> GetTidSecondaryNameBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetTidSecondaryNameArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<IHeadInfoChangeData> CreateIHeadInfoChangeData(FlatBufferBuilder builder, Offset<IConditionGroup> ConditionsOffset = default(Offset<IConditionGroup>), StringOffset TidNameOffset = default(StringOffset), StringOffset IconOffset = default(StringOffset), StringOffset TidSecondaryNameOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddTidSecondaryName(builder, TidSecondaryNameOffset);
		AddIcon(builder, IconOffset);
		AddTidName(builder, TidNameOffset);
		AddConditions(builder, ConditionsOffset);
		return EndIHeadInfoChangeData(builder);
	}

	public static void StartIHeadInfoChangeData(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddConditions(FlatBufferBuilder builder, Offset<IConditionGroup> conditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, conditionsOffset.Value, 0);
	}

	public static void AddTidName(FlatBufferBuilder builder, StringOffset tidNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, tidNameOffset.Value, 0);
	}

	public static void AddIcon(FlatBufferBuilder builder, StringOffset iconOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, iconOffset.Value, 0);
	}

	public static void AddTidSecondaryName(FlatBufferBuilder builder, StringOffset tidSecondaryNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, tidSecondaryNameOffset.Value, 0);
	}

	public static Offset<IHeadInfoChangeData> EndIHeadInfoChangeData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHeadInfoChangeData>(builder.EndTable());
	}

	public IHeadInfoChangeDataT UnPack()
	{
		IHeadInfoChangeDataT headInfoChangeDataT = new IHeadInfoChangeDataT();
		UnPackTo(headInfoChangeDataT);
		return headInfoChangeDataT;
	}

	public void UnPackTo(IHeadInfoChangeDataT _o)
	{
		_o.Conditions = (Conditions.HasValue ? Conditions.Value.UnPack() : null);
		_o.TidName = TidName;
		_o.Icon = Icon;
		_o.TidSecondaryName = TidSecondaryName;
	}

	public static Offset<IHeadInfoChangeData> Pack(FlatBufferBuilder builder, IHeadInfoChangeDataT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> conditionsOffset = ((_o.Conditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.Conditions));
		StringOffset tidNameOffset = ((_o.TidName == null) ? default(StringOffset) : builder.CreateString(_o.TidName));
		StringOffset iconOffset = ((_o.Icon == null) ? default(StringOffset) : builder.CreateString(_o.Icon));
		StringOffset tidSecondaryNameOffset = ((_o.TidSecondaryName == null) ? default(StringOffset) : builder.CreateString(_o.TidSecondaryName));
		return CreateIHeadInfoChangeData(builder, conditionsOffset, tidNameOffset, iconOffset, tidSecondaryNameOffset);
	}
}
