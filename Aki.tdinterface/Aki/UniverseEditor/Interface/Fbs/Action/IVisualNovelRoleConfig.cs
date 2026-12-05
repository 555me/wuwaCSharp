using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelRoleConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Expression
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

	public EAvgVisualEffect VisualEffect
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EAvgVisualEffect.Default;
			}
			return (EAvgVisualEffect)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool HideAvatar
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool HidePortrait
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int CustomLayer
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IVisualNovelRoleConfig GetRootAsIVisualNovelRoleConfig(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelRoleConfig(_bb, default);
	}

	public static IVisualNovelRoleConfig GetRootAsIVisualNovelRoleConfig(ByteBuffer _bb, IVisualNovelRoleConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelRoleConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVisualNovelRoleConfig> CreateIVisualNovelRoleConfig(FlatBufferBuilder builder, int Expression = 0, EAvgVisualEffect VisualEffect = EAvgVisualEffect.Default, bool HideAvatar = false, bool HidePortrait = false, int CustomLayer = 0, byte NullMask = 0)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddCustomLayer(builder, CustomLayer);
		AddExpression(builder, Expression);
		AddNullMask(builder, NullMask);
		AddHidePortrait(builder, HidePortrait);
		AddHideAvatar(builder, HideAvatar);
		AddVisualEffect(builder, VisualEffect);
		return EndIVisualNovelRoleConfig(builder);
	}

	public static void StartIVisualNovelRoleConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddExpression(FlatBufferBuilder builder, int expression)
	{
		builder.AddInt(0, expression, 0);
	}

	public static void AddVisualEffect(FlatBufferBuilder builder, EAvgVisualEffect visualEffect)
	{
		builder.AddByte(1, (byte)visualEffect, (byte)0);
	}

	public static void AddHideAvatar(FlatBufferBuilder builder, bool hideAvatar)
	{
		builder.AddBool(2, hideAvatar, false);
	}

	public static void AddHidePortrait(FlatBufferBuilder builder, bool hidePortrait)
	{
		builder.AddBool(3, hidePortrait, false);
	}

	public static void AddCustomLayer(FlatBufferBuilder builder, int customLayer)
	{
		builder.AddInt(4, customLayer, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IVisualNovelRoleConfig> EndIVisualNovelRoleConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisualNovelRoleConfig>(builder.EndTable());
	}

	public IVisualNovelRoleConfigT UnPack()
	{
		IVisualNovelRoleConfigT visualNovelRoleConfigT = new IVisualNovelRoleConfigT();
		UnPackTo(visualNovelRoleConfigT);
		return visualNovelRoleConfigT;
	}

	public void UnPackTo(IVisualNovelRoleConfigT _o)
	{
		_o.Expression = Expression;
		_o.VisualEffect = VisualEffect;
		_o.HideAvatar = HideAvatar;
		_o.HidePortrait = HidePortrait;
		_o.CustomLayer = CustomLayer;
		_o.NullMask = NullMask;
	}

	public static Offset<IVisualNovelRoleConfig> Pack(FlatBufferBuilder builder, IVisualNovelRoleConfigT _o)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVisualNovelRoleConfig(builder, _o.Expression, _o.VisualEffect, _o.HideAvatar, _o.HidePortrait, _o.CustomLayer, _o.NullMask);
	}
}
