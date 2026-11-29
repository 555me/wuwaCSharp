using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetupMoraleSystem : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int MoralePlayId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsOn
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetupMoraleSystem GetRootAsISetupMoraleSystem(ByteBuffer _bb)
	{
		return GetRootAsISetupMoraleSystem(_bb, default);
	}

	public static ISetupMoraleSystem GetRootAsISetupMoraleSystem(ByteBuffer _bb, ISetupMoraleSystem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetupMoraleSystem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISetupMoraleSystem> CreateISetupMoraleSystem(FlatBufferBuilder builder, int MoralePlayId = 0, bool IsOn = false)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMoralePlayId(builder, MoralePlayId);
		AddIsOn(builder, IsOn);
		return EndISetupMoraleSystem(builder);
	}

	public static void StartISetupMoraleSystem(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddMoralePlayId(FlatBufferBuilder builder, int moralePlayId)
	{
		builder.AddInt(0, moralePlayId, 0);
	}

	public static void AddIsOn(FlatBufferBuilder builder, bool isOn)
	{
		builder.AddBool(1, isOn, false);
	}

	public static Offset<ISetupMoraleSystem> EndISetupMoraleSystem(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetupMoraleSystem>(builder.EndTable());
	}

	public ISetupMoraleSystemT UnPack()
	{
		ISetupMoraleSystemT setupMoraleSystemT = new ISetupMoraleSystemT();
		UnPackTo(setupMoraleSystemT);
		return setupMoraleSystemT;
	}

	public void UnPackTo(ISetupMoraleSystemT _o)
	{
		_o.MoralePlayId = MoralePlayId;
		_o.IsOn = IsOn;
	}

	public static Offset<ISetupMoraleSystem> Pack(FlatBufferBuilder builder, ISetupMoraleSystemT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISetupMoraleSystem(builder, _o.MoralePlayId, _o.IsOn);
	}
}
