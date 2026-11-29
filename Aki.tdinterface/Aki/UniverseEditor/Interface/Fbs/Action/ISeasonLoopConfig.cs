using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISeasonLoopConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float HoldTime
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float SwitchTime
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISeasonLoopConfig GetRootAsISeasonLoopConfig(ByteBuffer _bb)
	{
		return GetRootAsISeasonLoopConfig(_bb, default);
	}

	public static ISeasonLoopConfig GetRootAsISeasonLoopConfig(ByteBuffer _bb, ISeasonLoopConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISeasonLoopConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISeasonLoopConfig> CreateISeasonLoopConfig(FlatBufferBuilder builder, float HoldTime = 0f, float SwitchTime = 0f)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSwitchTime(builder, SwitchTime);
		AddHoldTime(builder, HoldTime);
		return EndISeasonLoopConfig(builder);
	}

	public static void StartISeasonLoopConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddHoldTime(FlatBufferBuilder builder, float holdTime)
	{
		builder.AddFloat(0, holdTime, 0.0);
	}

	public static void AddSwitchTime(FlatBufferBuilder builder, float switchTime)
	{
		builder.AddFloat(1, switchTime, 0.0);
	}

	public static Offset<ISeasonLoopConfig> EndISeasonLoopConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISeasonLoopConfig>(builder.EndTable());
	}

	public ISeasonLoopConfigT UnPack()
	{
		ISeasonLoopConfigT seasonLoopConfigT = new ISeasonLoopConfigT();
		UnPackTo(seasonLoopConfigT);
		return seasonLoopConfigT;
	}

	public void UnPackTo(ISeasonLoopConfigT _o)
	{
		_o.HoldTime = HoldTime;
		_o.SwitchTime = SwitchTime;
	}

	public static Offset<ISeasonLoopConfig> Pack(FlatBufferBuilder builder, ISeasonLoopConfigT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISeasonLoopConfig(builder, _o.HoldTime, _o.SwitchTime);
	}
}
