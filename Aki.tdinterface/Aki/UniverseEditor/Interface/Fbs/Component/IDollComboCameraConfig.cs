using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDollComboCameraConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ComboId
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

	public IPosAndRot? PosAndRot
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPosAndRot).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDollComboCameraConfig GetRootAsIDollComboCameraConfig(ByteBuffer _bb)
	{
		return GetRootAsIDollComboCameraConfig(_bb, default);
	}

	public static IDollComboCameraConfig GetRootAsIDollComboCameraConfig(ByteBuffer _bb, IDollComboCameraConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDollComboCameraConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDollComboCameraConfig> CreateIDollComboCameraConfig(FlatBufferBuilder builder, int ComboId = 0, Offset<IPosAndRot> PosAndRotOffset = default(Offset<IPosAndRot>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPosAndRot(builder, PosAndRotOffset);
		AddComboId(builder, ComboId);
		return EndIDollComboCameraConfig(builder);
	}

	public static void StartIDollComboCameraConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddComboId(FlatBufferBuilder builder, int comboId)
	{
		builder.AddInt(0, comboId, 0);
	}

	public static void AddPosAndRot(FlatBufferBuilder builder, Offset<IPosAndRot> posAndRotOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, posAndRotOffset.Value, 0);
	}

	public static Offset<IDollComboCameraConfig> EndIDollComboCameraConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDollComboCameraConfig>(builder.EndTable());
	}

	public IDollComboCameraConfigT UnPack()
	{
		IDollComboCameraConfigT dollComboCameraConfigT = new IDollComboCameraConfigT();
		UnPackTo(dollComboCameraConfigT);
		return dollComboCameraConfigT;
	}

	public void UnPackTo(IDollComboCameraConfigT _o)
	{
		_o.ComboId = ComboId;
		_o.PosAndRot = (PosAndRot.HasValue ? PosAndRot.Value.UnPack() : null);
	}

	public static Offset<IDollComboCameraConfig> Pack(FlatBufferBuilder builder, IDollComboCameraConfigT _o)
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
		Offset<IPosAndRot> posAndRotOffset = ((_o.PosAndRot == null) ? default(Offset<IPosAndRot>) : IPosAndRot.Pack(builder, _o.PosAndRot));
		return CreateIDollComboCameraConfig(builder, _o.ComboId, posAndRotOffset);
	}
}
