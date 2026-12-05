using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public struct IShowTipsView : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGmCommand Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGmCommand.SkipToLevelPlayNode;
			}
			return (EGmCommand)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsShield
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

	public static IShowTipsView GetRootAsIShowTipsView(ByteBuffer _bb)
	{
		return GetRootAsIShowTipsView(_bb, default);
	}

	public static IShowTipsView GetRootAsIShowTipsView(ByteBuffer _bb, IShowTipsView obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IShowTipsView __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IShowTipsView> CreateIShowTipsView(FlatBufferBuilder builder, EGmCommand Type = EGmCommand.SkipToLevelPlayNode, bool IsShield = false)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddIsShield(builder, IsShield);
		AddType(builder, Type);
		return EndIShowTipsView(builder);
	}

	public static void StartIShowTipsView(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EGmCommand type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddIsShield(FlatBufferBuilder builder, bool isShield)
	{
		builder.AddBool(1, isShield, false);
	}

	public static Offset<IShowTipsView> EndIShowTipsView(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IShowTipsView>(builder.EndTable());
	}

	public IShowTipsViewT UnPack()
	{
		IShowTipsViewT showTipsViewT = new IShowTipsViewT();
		UnPackTo(showTipsViewT);
		return showTipsViewT;
	}

	public void UnPackTo(IShowTipsViewT _o)
	{
		_o.Type = Type;
		_o.IsShield = IsShield;
	}

	public static Offset<IShowTipsView> Pack(FlatBufferBuilder builder, IShowTipsViewT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIShowTipsView(builder, _o.Type, _o.IsShield);
	}
}
