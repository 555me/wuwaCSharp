using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRoleTowerStrongEnemyWarning : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECommonTipType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECommonTipType.ChallengeCondition;
			}
			return (ECommonTipType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string TidMainText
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

	public static IRoleTowerStrongEnemyWarning GetRootAsIRoleTowerStrongEnemyWarning(ByteBuffer _bb)
	{
		return GetRootAsIRoleTowerStrongEnemyWarning(_bb, default);
	}

	public static IRoleTowerStrongEnemyWarning GetRootAsIRoleTowerStrongEnemyWarning(ByteBuffer _bb, IRoleTowerStrongEnemyWarning obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRoleTowerStrongEnemyWarning __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidMainTextBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTidMainTextArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IRoleTowerStrongEnemyWarning> CreateIRoleTowerStrongEnemyWarning(FlatBufferBuilder builder, ECommonTipType Type = ECommonTipType.ChallengeCondition, StringOffset TidMainTextOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTidMainText(builder, TidMainTextOffset);
		AddType(builder, Type);
		return EndIRoleTowerStrongEnemyWarning(builder);
	}

	public static void StartIRoleTowerStrongEnemyWarning(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECommonTipType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTidMainText(FlatBufferBuilder builder, StringOffset tidMainTextOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, tidMainTextOffset.Value, 0);
	}

	public static Offset<IRoleTowerStrongEnemyWarning> EndIRoleTowerStrongEnemyWarning(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRoleTowerStrongEnemyWarning>(builder.EndTable());
	}

	public IRoleTowerStrongEnemyWarningT UnPack()
	{
		IRoleTowerStrongEnemyWarningT roleTowerStrongEnemyWarningT = new IRoleTowerStrongEnemyWarningT();
		UnPackTo(roleTowerStrongEnemyWarningT);
		return roleTowerStrongEnemyWarningT;
	}

	public void UnPackTo(IRoleTowerStrongEnemyWarningT _o)
	{
		_o.Type = Type;
		_o.TidMainText = TidMainText;
	}

	public static Offset<IRoleTowerStrongEnemyWarning> Pack(FlatBufferBuilder builder, IRoleTowerStrongEnemyWarningT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset tidMainTextOffset = ((_o.TidMainText == null) ? default(StringOffset) : builder.CreateString(_o.TidMainText));
		return CreateIRoleTowerStrongEnemyWarning(builder, _o.Type, tidMainTextOffset);
	}
}
