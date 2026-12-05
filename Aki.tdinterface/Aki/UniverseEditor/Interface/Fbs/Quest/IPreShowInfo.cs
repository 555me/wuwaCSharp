using System;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IPreShowInfo : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IAccessQuestCondition? PreShowCondition
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IAccessQuestCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string TidPreShowDesc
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

	public static IPreShowInfo GetRootAsIPreShowInfo(ByteBuffer _bb)
	{
		return GetRootAsIPreShowInfo(_bb, default);
	}

	public static IPreShowInfo GetRootAsIPreShowInfo(ByteBuffer _bb, IPreShowInfo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPreShowInfo __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidPreShowDescBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTidPreShowDescArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IPreShowInfo> CreateIPreShowInfo(FlatBufferBuilder builder, Offset<IAccessQuestCondition> PreShowConditionOffset = default(Offset<IAccessQuestCondition>), StringOffset TidPreShowDescOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTidPreShowDesc(builder, TidPreShowDescOffset);
		AddPreShowCondition(builder, PreShowConditionOffset);
		return EndIPreShowInfo(builder);
	}

	public static void StartIPreShowInfo(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddPreShowCondition(FlatBufferBuilder builder, Offset<IAccessQuestCondition> preShowConditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, preShowConditionOffset.Value, 0);
	}

	public static void AddTidPreShowDesc(FlatBufferBuilder builder, StringOffset tidPreShowDescOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, tidPreShowDescOffset.Value, 0);
	}

	public static Offset<IPreShowInfo> EndIPreShowInfo(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPreShowInfo>(builder.EndTable());
	}

	public IPreShowInfoT UnPack()
	{
		IPreShowInfoT preShowInfoT = new IPreShowInfoT();
		UnPackTo(preShowInfoT);
		return preShowInfoT;
	}

	public void UnPackTo(IPreShowInfoT _o)
	{
		_o.PreShowCondition = (PreShowCondition.HasValue ? PreShowCondition.Value.UnPack() : null);
		_o.TidPreShowDesc = TidPreShowDesc;
	}

	public static Offset<IPreShowInfo> Pack(FlatBufferBuilder builder, IPreShowInfoT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IAccessQuestCondition> preShowConditionOffset = ((_o.PreShowCondition == null) ? default(Offset<IAccessQuestCondition>) : IAccessQuestCondition.Pack(builder, _o.PreShowCondition));
		StringOffset tidPreShowDescOffset = ((_o.TidPreShowDesc == null) ? default(StringOffset) : builder.CreateString(_o.TidPreShowDesc));
		return CreateIPreShowInfo(builder, preShowConditionOffset, tidPreShowDescOffset);
	}
}
